from __future__ import annotations

import json
import httpx
import pytest
from fastapi.testclient import TestClient

from app.assessment import AssessmentService, RecordedAnswer
from app.config import Settings, get_settings
from app.content_loader import ContentRepository
from app.interview_service import InterviewService
from app.main import create_app
from providers.base import AIProvider, AIProviderError, FollowUpTurnInput, FollowUpTurnOutput
from providers.demo_provider import DemoProvider
from providers.fallback_service import InterviewFallbackService
from providers.gemini_provider import GeminiProvider
from schemas.models import StartInterviewRequest, SubmitAnswerRequest, LifecycleActionRequest


class _CountingFailOnceProvider(AIProvider):
    def __init__(self) -> None:
        self.calls = 0

    @property
    def mode(self):
        return "gemini"

    async def process_answer(self, turn: FollowUpTurnInput) -> FollowUpTurnOutput:
        self.calls += 1
        raise AIProviderError("TIMEOUT", "Simulated timeout")


def test_oi01_premature_complete_is_rejected_and_completed_complete_is_idempotent():
    app = create_app(settings=Settings(ai_provider="demo"))
    client = TestClient(app)

    start = client.post(
        "/api/v1/interviews/start",
        json={"sessionId": "guest_oi01", "careerId": "software_developer", "requestId": "oi01_start"},
    ).json()
    iid = start["interviewId"]

    # Premature /complete before final required turn -> 409 Conflict
    premature = client.post(
        f"/api/v1/interviews/{iid}/complete",
        json={"sessionId": "guest_oi01", "requestId": "oi01_early"},
    )
    assert premature.status_code == 409

    # Finish all 7 questions by skipping -> auto-completes
    cur = start["currentQuestion"]
    for i in range(7):
        step = client.post(
            f"/api/v1/interviews/{iid}/skip",
            json={"sessionId": "guest_oi01", "questionId": cur["questionId"], "requestId": f"oi01_s_{i}"},
        ).json()
        cur = step["nextQuestion"]
    assert step["isCompleted"] is True

    # Calling /complete AFTER completion returns the exact same stored result
    after = client.post(
        f"/api/v1/interviews/{iid}/complete",
        json={"sessionId": "guest_oi01", "requestId": "oi01_done"},
    )
    assert after.status_code == 200
    assert after.json()["interviewId"] == iid


def test_oi02_session_and_caches_expire_after_30_minutes_inactivity():
    now = [1000.0]
    cfg = Settings(ai_provider="demo")
    content = ContentRepository(cfg.content_dir)
    demo = DemoProvider()
    svc = InterviewService(
        cfg,
        content,
        InterviewFallbackService(demo, demo),
        AssessmentService(content),
        clock=lambda: now[0],
        session_ttl_seconds=1800.0,
    )

    started = svc.start_interview(
        StartInterviewRequest(sessionId="guest_ttl", careerId="data_analyst", requestId="ttl_req_1")
    )
    # At 29 minutes (1740s): still active
    now[0] += 1740.0
    assert svc.purge_expired_sessions() == 0

    # At 30 minutes (1800s): purged completely
    now[0] += 60.0
    assert svc.purge_expired_sessions() == 1
    with pytest.raises(Exception) as exc:
        svc.get_result(started.interviewId, "guest_ttl")
    assert getattr(exc.value, "status_code", None) == 404


@pytest.mark.asyncio
async def test_oi03_fallback_locks_subsequent_turns_so_provider_matches_displayed_mode():
    provider = _CountingFailOnceProvider()
    app = create_app(
        settings=Settings(ai_provider="gemini", gemini_api_key="fake"),
        primary_provider=provider,
    )
    client = TestClient(app)

    start = client.post(
        "/api/v1/interviews/start",
        json={"sessionId": "guest_oi03", "careerId": "software_developer", "requestId": "oi03_start"},
    ).json()
    iid = start["interviewId"]
    cur = start["currentQuestion"]

    # Turn 1 fails -> triggers fallback
    r1 = client.post(
        f"/api/v1/interviews/{iid}/answer",
        json={
            "sessionId": "guest_oi03",
            "questionId": cur["questionId"],
            "answerText": "I check the error logs and reproduce the bug step by step first.",
            "requestId": "oi03_t1",
            "answerSource": "preset",
        },
    ).json()
    assert r1["providerMode"] == "fallback"
    assert provider.calls == 1

    # Turn 2 must stay in fallback WITHOUT calling the failing live provider again
    cur = r1["nextQuestion"]
    r2 = client.post(
        f"/api/v1/interviews/{iid}/answer",
        json={
            "sessionId": "guest_oi03",
            "questionId": cur["questionId"],
            "answerText": "I compare recent code commits and isolate the failing module carefully.",
            "requestId": "oi03_t2",
            "answerSource": "preset_edited",
        },
    ).json()
    assert r2["providerMode"] == "fallback"
    assert provider.calls == 1  # Strictly locked to fallback!


def test_oi04_negated_keywords_do_not_produce_false_positive_skill_evidence():
    content = ContentRepository(get_settings().content_dir)
    svc = AssessmentService(content)

    negated_responses = [
        RecordedAnswer("r1", "sd_q1", 1, False, "I do not plan tasks and I never organize a schedule or priority list.", False),
        RecordedAnswer("r2", "sd_q2", 2, False, "I hate teamwork and I avoid collaborating with classmates or teammates.", False),
        RecordedAnswer("r3", "sd_q3", 3, False, "I refuse to lead or guide any group discussion or make decisions.", False),
    ]
    res = svc.evaluate("int_neg", "sess_neg", "software_developer", "demo", negated_responses)
    by_id = {s.skillId: s for s in res.skills}
    assert by_id["teamwork"].level == "insufficient"
    assert by_id["leadership"].level == "insufficient"
    assert res.insufficientEvidence is True
    assert res.recommendations == []


@pytest.mark.asyncio
async def test_oi05_gemini_strict_type_validation_rejects_bad_types():
    def bad_types_handler(request: httpx.Request) -> httpx.Response:
        return httpx.Response(
            200,
            json={
                "candidates": [
                    {
                        "finishReason": "STOP",
                        "content": {
                            "parts": [
                                {
                                    "text": json.dumps(
                                        {
                                            "acknowledgement": ["not", "a", "string"],
                                            "shouldFollowUp": "yes",
                                            "followUpQuestion": 12345,
                                        }
                                    )
                                }
                            ]
                        },
                    }
                ]
            },
        )

    async with httpx.AsyncClient(transport=httpx.MockTransport(bad_types_handler)) as client:
        provider = GeminiProvider(Settings(gemini_api_key="k", ai_max_retries=0), client=client)
        with pytest.raises(AIProviderError) as exc:
            await provider.process_answer(
                FollowUpTurnInput("sd", "SD", "Marco", "Labs", "q1", "p", "f", "valid answer text", True)
            )
        assert exc.value.code == "MALFORMED_OUTPUT"


def test_v1_1_shared_content_has_assisted_options_and_four_stage_roadmaps():
    content = ContentRepository(get_settings().content_dir)
    careers = content.list_careers()
    assert len(careers) == 5

    total_q = 0
    for c in careers:
        bank = content.get_interview_bank(c["id"])
        assert len(bank["questions"]) == 7
        for q in bank["questions"]:
            total_q += 1
            assert len(q.get("options", [])) == 3
            assert len(q.get("followUpOptions", [])) == 3
            for opt in q["options"]:
                assert len(opt.strip()) >= 15

        roadmap = content.get_roadmap(c["id"])
        stages = roadmap.get("stages", [])
        assert len(stages) == 4
        for idx, st in enumerate(stages, start=1):
            assert st["stageNumber"] == idx
            assert st["title"].strip()
            assert st["objective"].strip()
            assert len(st.get("tools", [])) >= 1
            assert st["exercise"].strip()

    assert total_q == 35
