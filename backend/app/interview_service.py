from __future__ import annotations

import logging
import re
import time
import uuid
from dataclasses import dataclass, field
from typing import Any, Callable, Dict, List, Optional, Tuple

from fastapi import HTTPException

from app.assessment import AssessmentService, RecordedAnswer
from app.config import Settings
from app.content_loader import ContentRepository
from providers.base import FollowUpTurnInput
from providers.fallback_service import InterviewFallbackService
from schemas.models import (
    CancelInterviewResponse,
    InterviewAssessmentResult,
    InterviewStatus,
    InterviewStepResponse,
    LifecycleActionRequest,
    ProviderMode,
    QuestionPayload,
    SkipQuestionRequest,
    StartInterviewRequest,
    StartInterviewResponse,
    SubmitAnswerRequest,
)

logger = logging.getLogger("careerquest.interview")


def _clean_user_text(raw: str) -> str:
    # Strip control characters except newlines/tabs; preserve plain text safely
    cleaned = re.sub(r"[\x00-\x08\x0b\x0c\x0e-\x1f\x7f]", "", raw)
    return cleaned.strip()


@dataclass
class InterviewState:
    interview_id: str
    session_id: str
    original_role_id: str
    career_name: str
    npc_name: str
    npc_company: str
    opening_dialogue: str
    questions: List[Dict[str, Any]]
    status: InterviewStatus = "in_progress"
    main_index: int = 0  # 0-based index into questions
    pending_follow_up_prompt: Optional[str] = None
    follow_up_used_for_current: bool = False
    follow_ups_used_total: int = 0
    max_follow_ups: int = 2
    force_demo: bool = False
    locked_to_fallback: bool = False
    provider_mode: ProviderMode = "demo"
    provider_notice: Optional[str] = None
    last_activity_monotonic: float = 0.0
    responses: List[RecordedAnswer] = field(default_factory=list)
    result: Optional[InterviewAssessmentResult] = None
    request_cache: Dict[str, Any] = field(default_factory=dict)

    def current_question_payload(self) -> Optional[QuestionPayload]:
        if self.status != "in_progress" or self.main_index >= len(self.questions):
            return None
        q = self.questions[self.main_index]
        if self.pending_follow_up_prompt is not None:
            return QuestionPayload(
                questionId=f"{q['id']}_fu",
                mainQuestionIndex=q["index"],
                totalMainQuestions=len(self.questions),
                isFollowUp=True,
                prompt=self.pending_follow_up_prompt,
                followUpCountUsed=self.follow_ups_used_total,
                maxFollowUps=self.max_follow_ups,
            )
        return QuestionPayload(
            questionId=q["id"],
            mainQuestionIndex=q["index"],
            totalMainQuestions=len(self.questions),
            isFollowUp=False,
            prompt=q["prompt"],
            followUpCountUsed=self.follow_ups_used_total,
            maxFollowUps=self.max_follow_ups,
        )


class InterviewService:
    """Manages isolated guest-session practice interviews with idempotency and state guards."""

    def __init__(
        self,
        settings: Settings,
        content: ContentRepository,
        fallback_service: InterviewFallbackService,
        assessment_service: AssessmentService,
        clock: Optional[Callable[[], float]] = None,
        session_ttl_seconds: float = 1800.0,
    ) -> None:
        self._settings = settings
        self._content = content
        self._ai = fallback_service
        self._assessment = assessment_service
        self._clock = clock or time.monotonic
        self._session_ttl_seconds = session_ttl_seconds
        self._interviews: Dict[str, InterviewState] = {}
        self._start_request_cache: Dict[str, Tuple[float, StartInterviewResponse]] = {}

    def purge_expired_sessions(self) -> int:
        now = self._clock()
        expired_ids = [
            iid
            for iid, st in self._interviews.items()
            if (now - st.last_activity_monotonic) >= self._session_ttl_seconds
        ]
        for iid in expired_ids:
            del self._interviews[iid]

        expired_start_keys = [
            k
            for k, (ts, resp) in self._start_request_cache.items()
            if (now - ts) >= self._session_ttl_seconds or resp.interviewId in expired_ids
        ]
        for k in expired_start_keys:
            del self._start_request_cache[k]
        return len(expired_ids)

    def _get_owned_interview(self, interview_id: str, session_id: str) -> InterviewState:
        self.purge_expired_sessions()
        state = self._interviews.get(interview_id)
        if state is None:
            raise HTTPException(status_code=404, detail="Interview session not found or expired.")
        if state.session_id != session_id:
            raise HTTPException(
                status_code=403,
                detail="Access denied: this interview belongs to a different guest session.",
            )
        state.last_activity_monotonic = self._clock()
        return state

    def start_interview(self, req: StartInterviewRequest) -> StartInterviewResponse:
        self.purge_expired_sessions()
        cache_key = f"{req.sessionId}:{req.requestId}"
        if cache_key in self._start_request_cache:
            return self._start_request_cache[cache_key][1]

        career = self._content.get_career(req.careerId)
        bank = self._content.get_interview_bank(req.careerId)
        if career is None or bank is None:
            raise HTTPException(
                status_code=400,
                detail=f"Unsupported careerId '{req.careerId}'. Choose one of the five approved booths.",
            )

        questions = bank["questions"]
        if not (6 <= len(questions) <= 8):
            raise HTTPException(
                status_code=500,
                detail="Career question bank configuration out of approved 6-8 range.",
            )

        interview_id = f"int_{uuid.uuid4().hex[:12]}"
        force_demo = req.preferredMode == "demo" or self._ai.primary_mode == "demo"
        initial_mode: ProviderMode = "demo" if force_demo else "gemini"
        notice = (
            "Demonstration Mode active: using deterministic local practice responses. "
            "No answers are sent to an external AI service."
            if force_demo
            else "Live AI Mode (Gemini): answers are processed server-side to generate practice follow-ups."
        )

        state = InterviewState(
            interview_id=interview_id,
            session_id=req.sessionId,
            original_role_id=career["id"],
            career_name=career["name"],
            npc_name=career["npc"]["name"],
            npc_company=career["npc"]["company"],
            opening_dialogue=bank["openingDialogue"],
            questions=questions,
            max_follow_ups=self._settings.max_follow_ups_per_interview,
            force_demo=force_demo,
            provider_mode=initial_mode,
            provider_notice=notice,
            last_activity_monotonic=self._clock(),
        )
        self._interviews[interview_id] = state
        logger.info(
            "Interview started: interview_id=%s career=%s mode=%s",
            interview_id,
            career["id"],
            initial_mode,
        )

        payload = state.current_question_payload()
        assert payload is not None
        response = StartInterviewResponse(
            interviewId=interview_id,
            sessionId=req.sessionId,
            originalRoleId=career["id"],
            careerName=career["name"],
            npcName=career["npc"]["name"],
            npcCompany=career["npc"]["company"],
            openingDialogue=bank["openingDialogue"],
            disclaimer=self._content.interviews_data["disclaimer"],
            status=state.status,
            providerMode=state.provider_mode,
            providerNotice=state.provider_notice,
            currentQuestion=payload,
        )
        self._start_request_cache[cache_key] = (self._clock(), response)
        return response

    async def submit_answer(
        self, interview_id: str, req: SubmitAnswerRequest
    ) -> InterviewStepResponse:
        state = self._get_owned_interview(interview_id, req.sessionId)

        if req.requestId in state.request_cache:
            cached: InterviewStepResponse = state.request_cache[req.requestId]
            return cached.model_copy(update={"idempotentReplay": True})

        if state.status != "in_progress":
            raise HTTPException(
                status_code=409,
                detail=f"Cannot submit answer because interview is already '{state.status}'.",
            )

        current_q = state.current_question_payload()
        if current_q is None:
            raise HTTPException(status_code=409, detail="Interview has no remaining questions.")

        if req.questionId != current_q.questionId:
            raise HTTPException(
                status_code=409,
                detail=(
                    f"Question mismatch: expected '{current_q.questionId}', received '{req.questionId}'."
                ),
            )

        cleaned_answer = _clean_user_text(req.answerText)
        if len(cleaned_answer) < self._settings.min_answer_length:
            raise HTTPException(
                status_code=422,
                detail="Please enter a short answer or use Skip Question.",
            )

        response_id = f"resp_{len(state.responses) + 1:02d}_{uuid.uuid4().hex[:6]}"
        state.responses.append(
            RecordedAnswer(
                response_id=response_id,
                question_id=current_q.questionId,
                main_question_index=current_q.mainQuestionIndex,
                is_follow_up=current_q.isFollowUp,
                answer_text=cleaned_answer,
                is_skipped=False,
                answer_source=req.answerSource,
            )
        )

        # Follow-up decision only applies after a MAIN question
        base_q = state.questions[state.main_index]
        can_follow = (
            not current_q.isFollowUp
            and not state.follow_up_used_for_current
            and state.follow_ups_used_total < state.max_follow_ups
        )

        turn_output = await self._ai.process_turn(
            FollowUpTurnInput(
                career_id=state.original_role_id,
                career_name=state.career_name,
                npc_name=state.npc_name,
                npc_company=state.npc_company,
                question_id=current_q.questionId,
                question_prompt=current_q.prompt,
                predefined_follow_up=base_q["followUpPrompt"],
                student_answer=cleaned_answer,
                can_ask_follow_up=can_follow,
            ),
            force_demo=state.force_demo,
            force_fallback=state.locked_to_fallback,
        )

        # OI-03 / FR-08: Once fallback triggers, lock subsequent turns to fallback so
        # displayed mode always matches actual provider behavior.
        if turn_output.provider_mode == "fallback":
            state.locked_to_fallback = True
            state.provider_mode = "fallback"
            state.provider_notice = "Live AI is unavailable. Continue in practice mode."
        elif not state.locked_to_fallback:
            state.provider_mode = turn_output.provider_mode
            state.provider_notice = turn_output.provider_notice

        if not current_q.isFollowUp and can_follow and turn_output.should_follow_up and turn_output.follow_up_question:
            state.pending_follow_up_prompt = turn_output.follow_up_question
            state.follow_up_used_for_current = True
            state.follow_ups_used_total += 1
        else:
            state.pending_follow_up_prompt = None
            state.follow_up_used_for_current = False
            state.main_index += 1

        step_response = self._finalize_step(
            state=state,
            ack=turn_output.acknowledgement,
            recorded_response_id=response_id,
        )
        state.request_cache[req.requestId] = step_response
        return step_response

    def skip_question(
        self, interview_id: str, req: SkipQuestionRequest
    ) -> InterviewStepResponse:
        state = self._get_owned_interview(interview_id, req.sessionId)

        if req.requestId in state.request_cache:
            cached: InterviewStepResponse = state.request_cache[req.requestId]
            return cached.model_copy(update={"idempotentReplay": True})

        if state.status != "in_progress":
            raise HTTPException(
                status_code=409,
                detail=f"Cannot skip question because interview is already '{state.status}'.",
            )

        current_q = state.current_question_payload()
        if current_q is None:
            raise HTTPException(status_code=409, detail="Interview has no remaining questions.")

        if req.questionId != current_q.questionId:
            raise HTTPException(
                status_code=409,
                detail=(
                    f"Question mismatch: expected '{current_q.questionId}', received '{req.questionId}'."
                ),
            )

        response_id = f"skip_{len(state.responses) + 1:02d}_{uuid.uuid4().hex[:6]}"
        state.responses.append(
            RecordedAnswer(
                response_id=response_id,
                question_id=current_q.questionId,
                main_question_index=current_q.mainQuestionIndex,
                is_follow_up=current_q.isFollowUp,
                answer_text="",
                is_skipped=True,
            )
        )

        # Skipping either a main question or a follow-up advances to the next main question
        state.pending_follow_up_prompt = None
        state.follow_up_used_for_current = False
        state.main_index += 1

        ack = "No problem at all — let's move on to the next question."
        step_response = self._finalize_step(
            state=state, ack=ack, recorded_response_id=response_id
        )
        state.request_cache[req.requestId] = step_response
        return step_response

    def complete_interview(
        self, interview_id: str, req: LifecycleActionRequest
    ) -> InterviewAssessmentResult:
        state = self._get_owned_interview(interview_id, req.sessionId)
        if state.status == "cancelled":
            raise HTTPException(
                status_code=409, detail="Cannot complete a cancelled interview."
            )
        # OI-01 / FR-14: Reject premature completion before the final required turn
        if state.status == "in_progress":
            raise HTTPException(
                status_code=409,
                detail="Interview cannot be completed before all required questions are answered or skipped.",
            )
        if state.result is None:
            raise HTTPException(status_code=409, detail="Interview result is unavailable.")
        return state.result

    def cancel_interview(
        self, interview_id: str, req: LifecycleActionRequest
    ) -> CancelInterviewResponse:
        state = self._get_owned_interview(interview_id, req.sessionId)
        if state.status == "completed":
            raise HTTPException(
                status_code=409, detail="Interview is already completed and cannot be cancelled."
            )
        state.status = "cancelled"
        # OI-02 / NFR-04: Purge active request caches & unsubmitted answer data on explicit termination
        state.request_cache.clear()
        state.responses.clear()
        stale_keys = [
            k for k, (_, resp) in self._start_request_cache.items() if resp.interviewId == interview_id
        ]
        for k in stale_keys:
            del self._start_request_cache[k]
        logger.info("Interview cancelled and caches purged: interview_id=%s", state.interview_id)
        return CancelInterviewResponse(
            interviewId=state.interview_id,
            sessionId=state.session_id,
            status="cancelled",
            message="Practice interview cancelled safely. You can return to the lobby anytime.",
        )

    def get_result(
        self, interview_id: str, session_id: str
    ) -> InterviewAssessmentResult:
        state = self._get_owned_interview(interview_id, session_id)
        if state.status != "completed" or state.result is None:
            raise HTTPException(
                status_code=409,
                detail="Interview result is not available until the interview is completed.",
            )
        return state.result

    def _finalize_step(
        self,
        state: InterviewState,
        ack: str,
        recorded_response_id: str,
    ) -> InterviewStepResponse:
        next_q = state.current_question_payload()
        if next_q is None:
            state.status = "completed"
            state.result = self._assessment.evaluate(
                interview_id=state.interview_id,
                session_id=state.session_id,
                original_role_id=state.original_role_id,
                provider_mode=state.provider_mode,
                responses=state.responses,
            )
            logger.info(
                "Interview auto-completed: interview_id=%s career=%s mode=%s recs=%d",
                state.interview_id,
                state.original_role_id,
                state.provider_mode,
                len(state.result.recommendations),
            )
            return InterviewStepResponse(
                interviewId=state.interview_id,
                sessionId=state.session_id,
                status="completed",
                providerMode=state.provider_mode,
                providerNotice=state.provider_notice,
                interviewerAck=ack,
                recordedResponseId=recorded_response_id,
                isCompleted=True,
                nextQuestion=None,
                result=state.result,
            )

        return InterviewStepResponse(
            interviewId=state.interview_id,
            sessionId=state.session_id,
            status="in_progress",
            providerMode=state.provider_mode,
            providerNotice=state.provider_notice,
            interviewerAck=ack,
            recordedResponseId=recorded_response_id,
            isCompleted=False,
            nextQuestion=next_q,
            result=None,
        )
