from __future__ import annotations

import re

from providers.base import AIProvider, FollowUpTurnInput, FollowUpTurnOutput
from schemas.models import ProviderMode

DEMO_NOTICE = (
    "Demonstration Mode active: using deterministic local practice responses. "
    "No answers are sent to an external AI service."
)


class DemoProvider(AIProvider):
    """Clearly labeled deterministic demonstration provider."""

    @property
    def mode(self) -> ProviderMode:
        return "demo"

    async def process_answer(self, turn: FollowUpTurnInput) -> FollowUpTurnOutput:
        words = re.findall(r"[A-Za-z0-9']+", turn.student_answer)
        word_count = len(words)

        # Deterministic, supportive follow-up trigger when student gives a substantive
        # answer and follow-up slots remain.
        should_follow = turn.can_ask_follow_up and word_count >= 5

        if word_count < 5:
            ack = "Thanks for sharing a quick thought! Let's move to the next practice question."
        elif should_follow:
            ack = "Thanks for explaining your approach — let me ask one quick follow-up to hear a bit more."
        else:
            ack = "Thank you for walking me through how you would handle that situation."

        return FollowUpTurnOutput(
            acknowledgement=ack,
            should_follow_up=should_follow,
            follow_up_question=turn.predefined_follow_up if should_follow else None,
            provider_mode="demo",
            provider_notice=DEMO_NOTICE,
        )
