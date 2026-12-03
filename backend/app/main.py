from __future__ import annotations

import logging
from typing import Optional

from fastapi import Depends, FastAPI, Query, Request
from fastapi.middleware.cors import CORSMiddleware
from fastapi.responses import JSONResponse

from app.assessment import AssessmentService
from app.config import Settings, get_settings
from app.content_loader import ContentRepository
from app.interview_service import InterviewService
from app.rate_limit import SlidingWindowRateLimiter
from providers.base import AIProvider
from providers.demo_provider import DemoProvider
from providers.fallback_service import InterviewFallbackService
from providers.gemini_provider import GeminiProvider
from schemas.models import (
    CancelInterviewResponse,
    CareersListResponse,
    CareerSummary,
    HealthResponse,
    InterviewAssessmentResult,
    InterviewStepResponse,
    LifecycleActionRequest,
    SkipQuestionRequest,
    StartInterviewRequest,
    StartInterviewResponse,
    SubmitAnswerRequest,
)

logging.basicConfig(
    level=logging.INFO,
    format="%(asctime)s [%(levelname)s] %(name)s: %(message)s",
)


def create_app(
    settings: Optional[Settings] = None,
    primary_provider: Optional[AIProvider] = None,
) -> FastAPI:
    cfg = settings or get_settings()
    content = ContentRepository(cfg.content_dir)
    demo_provider = DemoProvider()

    if primary_provider is not None:
        active_primary = primary_provider
    elif cfg.ai_provider == "demo":
        active_primary = demo_provider
    elif cfg.ai_provider == "gemini":
        active_primary = GeminiProvider(cfg)
    else:  # "auto"
        active_primary = GeminiProvider(cfg) if cfg.gemini_api_key else demo_provider

    fallback_service = InterviewFallbackService(primary=active_primary, demo=demo_provider)
    assessment_service = AssessmentService(content)
    interview_service = InterviewService(cfg, content, fallback_service, assessment_service)
    rate_limiter = SlidingWindowRateLimiter(cfg.rate_limit_per_minute)

    app = FastAPI(
        title="CareerQuest AI Interview Backend",
        version="1.0.0",
        description="Provider-independent practice interview & deterministic skills rubric API for CareerQuest.",
    )

    app.add_middleware(
        CORSMiddleware,
        allow_origins=cfg.cors_allowed_origins,
        allow_credentials=False,
        allow_methods=["GET", "POST", "OPTIONS"],
        allow_headers=["Content-Type", "X-Session-Id", "X-Request-Id"],
    )

    # Expose services on app.state for tests
    app.state.settings = cfg
    app.state.content = content
    app.state.interview_service = interview_service
    app.state.rate_limiter = rate_limiter

    @app.middleware("http")
    async def add_security_headers(request: Request, call_next):
        response = await call_next(request)
        response.headers["X-Content-Type-Options"] = "nosniff"
        response.headers["X-Frame-Options"] = "DENY"
        response.headers["Referrer-Policy"] = "no-referrer"
        return response

    @app.exception_handler(Exception)
    async def safe_unhandled_exception_handler(request: Request, exc: Exception):
        # Never leak stack traces, secrets, or environment details to the client
        return JSONResponse(
            status_code=500,
            content={"detail": "An unexpected server error occurred. Please try again."},
        )

    def enforce_rate_limit(request: Request) -> None:
        rate_limiter.check(request)

    @app.get("/api/v1/health", response_model=HealthResponse)
    def health() -> HealthResponse:
        return HealthResponse(
            status="ok",
            configuredProvider=cfg.ai_provider,
            activeProvider=fallback_service.primary_mode,
            geminiConfigured=bool(cfg.gemini_api_key),
            geminiModel=cfg.gemini_model,
            careersLoaded=len(content.list_careers()),
        )

    @app.get(
        "/api/v1/careers",
        response_model=CareersListResponse,
        dependencies=[Depends(enforce_rate_limit)],
    )
    def list_careers() -> CareersListResponse:
        summaries = [
            CareerSummary(
                id=c["id"],
                name=c["name"],
                signLabel=c["signLabel"],
                order=c["order"],
                accentHex=c["accentHex"],
                summary=c["summary"],
                npcName=c["npc"]["name"],
                npcTitle=c["npc"]["title"],
                npcCompany=c["npc"]["company"],
                missionId=c["missionId"],
            )
            for c in content.list_careers()
        ]
        return CareersListResponse(
            schemaVersion=content.careers_data["schemaVersion"],
            notice=content.careers_data["notice"],
            careers=summaries,
        )

    @app.post(
        "/api/v1/interviews/start",
        response_model=StartInterviewResponse,
        dependencies=[Depends(enforce_rate_limit)],
    )
    def start_interview(req: StartInterviewRequest) -> StartInterviewResponse:
        return interview_service.start_interview(req)

    @app.post(
        "/api/v1/interviews/{interview_id}/answer",
        response_model=InterviewStepResponse,
        dependencies=[Depends(enforce_rate_limit)],
    )
    async def submit_answer(
        interview_id: str, req: SubmitAnswerRequest
    ) -> InterviewStepResponse:
        return await interview_service.submit_answer(interview_id, req)

    @app.post(
        "/api/v1/interviews/{interview_id}/skip",
        response_model=InterviewStepResponse,
        dependencies=[Depends(enforce_rate_limit)],
    )
    def skip_question(
        interview_id: str, req: SkipQuestionRequest
    ) -> InterviewStepResponse:
        return interview_service.skip_question(interview_id, req)

    @app.post(
        "/api/v1/interviews/{interview_id}/complete",
        response_model=InterviewAssessmentResult,
        dependencies=[Depends(enforce_rate_limit)],
    )
    def complete_interview(
        interview_id: str, req: LifecycleActionRequest
    ) -> InterviewAssessmentResult:
        return interview_service.complete_interview(interview_id, req)

    @app.post(
        "/api/v1/interviews/{interview_id}/cancel",
        response_model=CancelInterviewResponse,
        dependencies=[Depends(enforce_rate_limit)],
    )
    def cancel_interview(
        interview_id: str, req: LifecycleActionRequest
    ) -> CancelInterviewResponse:
        return interview_service.cancel_interview(interview_id, req)

    @app.get(
        "/api/v1/interviews/{interview_id}/result",
        response_model=InterviewAssessmentResult,
        dependencies=[Depends(enforce_rate_limit)],
    )
    def get_result(
        interview_id: str,
        sessionId: str = Query(..., min_length=4, max_length=64, pattern=r"^[A-Za-z0-9_\-]+$"),
    ) -> InterviewAssessmentResult:
        return interview_service.get_result(interview_id, sessionId)

    return app


app = create_app()
