from __future__ import annotations

import logging
import re

from providers.base import AIProvider, AIProviderError, FollowUpTurnInput, FollowUpTurnOutput

logger = logging.getLogger("careerquest.ai")


class InterviewFallbackService:
    """Executes the active provider and gracefully falls back to predefined questions on failure."""

    def __init__(self, primary: AIProvider, demo: AIProvider) -> None:
        self._primary = primary
        self._demo = demo

    @property
    def primary_mode(self):
        return self._primary.mode

    async def process_turn(
        self,
        turn: FollowUpTurnInput,
        force_demo: bool = False,
        force_fallback: bool = False,
    ) -> FollowUpTurnOutput:
        if force_fallback:
            return self._build_fallback(turn, "FALLBACK_ACTIVE")
        if force_demo or self._primary.mode == "demo":
            return await self._demo.process_answer(turn)

        try:
            return await self._primary.process_answer(turn)
        except AIProviderError as exc:
            # Safe log: code only, never log student answer text or API keys
            logger.warning("AI provider fallback triggered: code=%s", exc.code)
            return self._build_fallback(turn, exc.code)
        except Exception:
            logger.warning("AI provider unexpected error triggered fallback")
            return self._build_fallback(turn, "SERVICE_UNAVAILABLE")

    def _build_fallback(self, turn: FollowUpTurnInput, reason_code: str) -> FollowUpTurnOutput:
        words = re.findall(r"[A-Za-z0-9']+", turn.student_answer)
        should_follow = turn.can_ask_follow_up and len(words) >= 5
        ack = (
            "Thanks for your answer! Let's continue with a quick practice follow-up."
            if should_follow
            else "Thank you for sharing your approach. Let's continue to the next question."
        )
        notice = (
            f"Live AI is unavailable ({reason_code}). Switched to Fallback Mode using "
            "predefined practice questions — your progress has been preserved."
        )
        return FollowUpTurnOutput(
            acknowledgement=ack,
            should_follow_up=should_follow,
            follow_up_question=turn.predefined_follow_up if should_follow else None,
            provider_mode="fallback",
            provider_notice=notice,
        )
