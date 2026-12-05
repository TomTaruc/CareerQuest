from __future__ import annotations

import json
from pathlib import Path
from typing import Any, Dict, List, Optional


class ContentRepository:
    """Loads shared versioned JSON content used by both Unity and FastAPI."""

    def __init__(self, content_dir: Path) -> None:
        self.content_dir = content_dir
        self.careers_data = self._load_json("careers.json")
        self.interviews_data = self._load_json("interviews.json")
        self.rubric_data = self._load_json("rubric.json")
        self.missions_data = self._load_json("missions.json")
        self.roadmaps_data = self._load_json("roadmaps.json")

        self.careers_by_id: Dict[str, Dict[str, Any]] = {
            c["id"]: c for c in self.careers_data["careers"]
        }
        self.banks_by_career_id: Dict[str, Dict[str, Any]] = {
            b["careerId"]: b for b in self.interviews_data["banks"]
        }
        self.skills_by_id: Dict[str, Dict[str, Any]] = {
            s["id"]: s for s in self.rubric_data["skills"]
        }

    def _load_json(self, filename: str) -> Dict[str, Any]:
        path = self.content_dir / filename
        if not path.exists():
            raise FileNotFoundError(f"Required content file missing: {path}")
        with path.open("r", encoding="utf-8") as fh:
            return json.load(fh)

    def list_careers(self) -> List[Dict[str, Any]]:
        return sorted(self.careers_data["careers"], key=lambda c: c["order"])

    def get_career(self, career_id: str) -> Optional[Dict[str, Any]]:
        return self.careers_by_id.get(career_id)

    def get_interview_bank(self, career_id: str) -> Optional[Dict[str, Any]]:
        return self.banks_by_career_id.get(career_id)

    def get_roadmap(self, career_id: str) -> Optional[Dict[str, Any]]:
        for rm in self.roadmaps_data.get("roadmaps", []):
            if rm.get("careerId") == career_id:
                return rm
        return None
