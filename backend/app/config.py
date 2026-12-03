from __future__ import annotations

import os
from dataclasses import dataclass, field
from pathlib import Path
from typing import List

from dotenv import load_dotenv

BACKEND_DIR = Path(__file__).resolve().parent.parent
REPO_ROOT = BACKEND_DIR.parent

# Load backend/.env if present (never committed)
load_dotenv(BACKEND_DIR / ".env", override=False)


def _parse_origins(raw: str) -> List[str]:
    return [o.strip() for o in raw.split(",") if o.strip()]


@dataclass(frozen=True)
class Settings:
    ai_provider: str = field(
        default_factory=lambda: os.getenv("CAREERQUEST_AI_PROVIDER", "auto").strip().lower()
    )
    gemini_api_key: str = field(
        default_factory=lambda: os.getenv("GEMINI_API_KEY", "").strip()
    )
    gemini_model: str = field(
        default_factory=lambda: os.getenv("GEMINI_MODEL", "gemini-2.5-flash").strip()
    )
    ai_timeout_seconds: float = field(
        default_factory=lambda: float(os.getenv("AI_REQUEST_TIMEOUT_SECONDS", "12"))
    )
    ai_max_retries: int = field(
        default_factory=lambda: max(0, min(3, int(os.getenv("AI_MAX_RETRIES", "1"))))
    )
    cors_allowed_origins: List[str] = field(
        default_factory=lambda: _parse_origins(
            os.getenv(
                "CORS_ALLOWED_ORIGINS",
                "http://localhost:8080,http://127.0.0.1:8080,http://localhost:8000,http://127.0.0.1:8000",
            )
        )
    )
    rate_limit_per_minute: int = field(
        default_factory=lambda: max(5, int(os.getenv("RATE_LIMIT_PER_MINUTE", "60")))
    )
    content_dir: Path = field(
        default_factory=lambda: Path(
            os.getenv(
                "CONTENT_DIR",
                str(REPO_ROOT / "Assets" / "CareerQuest" / "Resources" / "Content"),
            )
        )
    )
    max_answer_length: int = 1500
    min_answer_length: int = 2
    max_follow_ups_per_question: int = 1
    max_follow_ups_per_interview: int = 2


def get_settings() -> Settings:
    return Settings()
