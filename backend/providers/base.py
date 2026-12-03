from __future__ import annotations

from abc import ABC, abstractmethod
from dataclasses import dataclass
from typing import Optional

from schemas.models import ProviderMode


class AIProviderError(Exception):
    """Base error for runtime AI provider failures."""

    def __init__(self, code: str, message: str, retryable: bool = False) -> None:
        super().__init__(message)
        self.code = code
        self.message = message
        self.retryable = retryable


@dataclass
class FollowUpTurnInput:
    career_id: str
    career_name: str
    npc_name: str
    npc_company: str
    question_id: str
    question_prompt: str
    predefined_follow_up: str
    student_answer: str
    can_ask_follow_up: bool


@dataclass
class FollowUpTurnOutput:
    acknowledgement: str
    should_follow_up: bool
    follow_up_question: Optional[str]
    provider_mode: ProviderMode
    provider_notice: Optional[str] = None


class AIProvider(ABC):
    """Provider-independent runtime interview assistant contract."""

    @property
    @abstractmethod
    def mode(self) -> ProviderMode:
        ...

    @abstractmethod
    async def process_answer(self, turn: FollowUpTurnInput) -> FollowUpTurnOutput:
        ...
