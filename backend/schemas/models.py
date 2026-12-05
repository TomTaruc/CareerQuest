from __future__ import annotations

from typing import Dict, List, Literal, Optional
from pydantic import BaseModel, Field, field_validator

ProviderMode = Literal["gemini", "demo", "fallback"]
InterviewStatus = Literal["in_progress", "completed", "cancelled"]
EvidenceLevel = Literal["insufficient", "emerging", "demonstrated", "strongly_demonstrated"]
AnswerSource = Literal["preset", "preset_edited", "custom"]


class HealthResponse(BaseModel):
    status: Literal["ok"]
    service: str = "careerquest-backend"
    version: str = "1.0.0"
    configuredProvider: str
    activeProvider: ProviderMode
    geminiConfigured: bool
    geminiModel: str
    careersLoaded: int


class CareerSummary(BaseModel):
    id: str
    name: str
    signLabel: str
    order: int
    accentHex: str
    summary: str
    npcName: str
    npcTitle: str
    npcCompany: str
    missionId: str


class CareersListResponse(BaseModel):
    schemaVersion: int
    notice: str
    careers: List[CareerSummary]


class StartInterviewRequest(BaseModel):
    sessionId: str = Field(..., min_length=4, max_length=64, pattern=r"^[A-Za-z0-9_\-]+$")
    careerId: str = Field(..., min_length=2, max_length=64)
    requestId: str = Field(..., min_length=4, max_length=64, pattern=r"^[A-Za-z0-9_\-]+$")
    preferredMode: Optional[Literal["auto", "demo"]] = "auto"


class QuestionPayload(BaseModel):
    questionId: str
    mainQuestionIndex: int
    totalMainQuestions: int
    isFollowUp: bool
    prompt: str
    followUpCountUsed: int
    maxFollowUps: int


class StartInterviewResponse(BaseModel):
    interviewId: str
    sessionId: str
    originalRoleId: str
    careerName: str
    npcName: str
    npcCompany: str
    openingDialogue: str
    disclaimer: str
    status: InterviewStatus
    providerMode: ProviderMode
    providerNotice: Optional[str] = None
    currentQuestion: QuestionPayload


class SubmitAnswerRequest(BaseModel):
    sessionId: str = Field(..., min_length=4, max_length=64, pattern=r"^[A-Za-z0-9_\-]+$")
    questionId: str = Field(..., min_length=2, max_length=64)
    answerText: str = Field(..., max_length=2000)
    requestId: str = Field(..., min_length=4, max_length=64, pattern=r"^[A-Za-z0-9_\-]+$")
    answerSource: AnswerSource = "custom"

    @field_validator("answerText")
    @classmethod
    def check_not_blank(cls, value: str) -> str:
        stripped = value.strip()
        if not stripped:
            raise ValueError("Please enter an answer or use Skip Question.")
        if len(stripped) < 2:
            raise ValueError("Please write a brief response (at least 2 characters) or use Skip Question.")
        if len(stripped) > 1500:
            raise ValueError("Response is too long. Please keep your answer under 1,500 characters.")
        return stripped


class SkipQuestionRequest(BaseModel):
    sessionId: str = Field(..., min_length=4, max_length=64, pattern=r"^[A-Za-z0-9_\-]+$")
    questionId: str = Field(..., min_length=2, max_length=64)
    requestId: str = Field(..., min_length=4, max_length=64, pattern=r"^[A-Za-z0-9_\-]+$")


class LifecycleActionRequest(BaseModel):
    sessionId: str = Field(..., min_length=4, max_length=64, pattern=r"^[A-Za-z0-9_\-]+$")
    requestId: str = Field(..., min_length=4, max_length=64, pattern=r"^[A-Za-z0-9_\-]+$")


class SkillEvidenceItem(BaseModel):
    responseId: str
    questionId: str
    questionIndex: int
    matchedIndicators: List[str]
    answerExcerpt: str
    answerSource: AnswerSource = "custom"


class SkillAssessmentItem(BaseModel):
    skillId: str
    skillName: str
    category: Literal["core", "supporting"]
    level: EvidenceLevel
    levelLabel: str
    explanation: str
    evidence: List[SkillEvidenceItem]


class CareerRecommendationItem(BaseModel):
    careerId: str
    careerName: str
    shortDescription: str
    reason: str
    demonstratedSkills: List[str]
    supportingResponseIds: List[str]
    isOriginalRole: bool


class InterviewAssessmentResult(BaseModel):
    interviewId: str
    sessionId: str
    originalRoleId: str
    status: InterviewStatus
    assessmentSource: ProviderMode
    assessmentSourceLabel: str
    disclaimer: str
    closingDialogue: str
    answeredMainQuestions: int
    skippedMainQuestions: int
    followUpsAnswered: int
    insufficientEvidence: bool
    insufficientEvidenceMessage: Optional[str] = None
    skills: List[SkillAssessmentItem]
    recommendations: List[CareerRecommendationItem]


class InterviewStepResponse(BaseModel):
    interviewId: str
    sessionId: str
    status: InterviewStatus
    providerMode: ProviderMode
    providerNotice: Optional[str] = None
    interviewerAck: str
    recordedResponseId: Optional[str] = None
    isCompleted: bool
    nextQuestion: Optional[QuestionPayload] = None
    result: Optional[InterviewAssessmentResult] = None
    idempotentReplay: bool = False


class CancelInterviewResponse(BaseModel):
    interviewId: str
    sessionId: str
    status: InterviewStatus
    message: str
