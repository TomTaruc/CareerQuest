from __future__ import annotations

import re
from dataclasses import dataclass
from typing import Any, Dict, List, Set, Tuple

from app.content_loader import ContentRepository
from schemas.models import (
    CareerRecommendationItem,
    EvidenceLevel,
    InterviewAssessmentResult,
    ProviderMode,
    SkillAssessmentItem,
    SkillEvidenceItem,
)

SOURCE_LABELS: Dict[ProviderMode, str] = {
    "gemini": "Live AI Interview + Deterministic Evidence Rubric",
    "demo": "Demonstration Mode (Deterministic Local Rubric)",
    "fallback": "Fallback Mode (Predefined Questions + Deterministic Evidence Rubric)",
}


@dataclass
class RecordedAnswer:
    response_id: str
    question_id: str
    main_question_index: int
    is_follow_up: bool
    answer_text: str
    is_skipped: bool
    answer_source: str = "custom"


NEGATION_CUES: Set[str] = {
    "not", "never", "no", "dont", "don't", "didnt", "didn't",
    "wont", "won't", "wouldnt", "wouldn't", "cant", "can't",
    "cannot", "without", "avoid", "hate", "dislike", "refuse", "neither", "nor",
}


def _tokenize(text: str) -> Tuple[str, Set[str], int]:
    lowered = text.lower()
    words = re.findall(r"[a-z0-9']+", lowered)
    return lowered, set(words), len(words)


def _split_clauses(lowered: str) -> List[List[str]]:
    clauses: List[List[str]] = []
    for raw_clause in re.split(r"[.!?;,\n]+", lowered):
        tokens = re.findall(r"[a-z0-9']+", raw_clause)
        if tokens:
            clauses.append(tokens)
    return clauses


CONTRAST_RESETS: Set[str] = {"but", "however", "instead", "though", "although", "yet"}


def _is_negated_in_clause(tokens: List[str], match_idx: int) -> bool:
    negated = False
    for tok in tokens[:match_idx]:
        if tok in NEGATION_CUES:
            negated = True
        elif tok in CONTRAST_RESETS:
            negated = False
    return negated


def _match_keywords(lowered: str, word_set: Set[str], keywords: List[str]) -> List[str]:
    clauses = _split_clauses(lowered)
    matched: List[str] = []
    for kw in keywords:
        kw_l = kw.lower()
        kw_tokens = re.findall(r"[a-z0-9']+", kw_l)
        if not kw_tokens:
            continue
        found_positive = False
        for clause in clauses:
            n = len(kw_tokens)
            for idx in range(0, len(clause) - n + 1):
                if clause[idx : idx + n] == kw_tokens:
                    if not _is_negated_in_clause(clause, idx):
                        found_positive = True
                        break
            if found_positive:
                break
        if found_positive:
            matched.append(kw)
    return matched


def _make_excerpt(text: str, max_len: int = 110) -> str:
    clean = " ".join(text.strip().split())
    if len(clean) <= max_len:
        return clean
    return clean[: max_len - 3].rstrip() + "..."


def _classify_level(evidence_count: int, total_hits: int) -> EvidenceLevel:
    if evidence_count == 0 or total_hits == 0:
        return "insufficient"
    if evidence_count == 1 and total_hits <= 1:
        return "emerging"
    if evidence_count >= 3 or (evidence_count >= 2 and total_hits >= 5):
        return "strongly_demonstrated"
    return "demonstrated"


class AssessmentService:
    """Deterministic, evidence-based skill assessment and career matching service."""

    def __init__(self, content: ContentRepository) -> None:
        self._content = content

    def evaluate(
        self,
        interview_id: str,
        session_id: str,
        original_role_id: str,
        provider_mode: ProviderMode,
        responses: List[RecordedAnswer],
    ) -> InterviewAssessmentResult:
        rubric = self._content.rubric_data
        bank = self._content.get_interview_bank(original_role_id)
        min_substantive = int(rubric.get("minSubstantiveAnswersForMatch", 3))
        min_words = int(rubric.get("minWordsForSubstantiveAnswer", 5))
        levels_cfg = rubric["levels"]

        answered_main = sum(
            1 for r in responses if not r.is_follow_up and not r.is_skipped
        )
        skipped_main = sum(
            1 for r in responses if not r.is_follow_up and r.is_skipped
        )
        followups_answered = sum(
            1 for r in responses if r.is_follow_up and not r.is_skipped
        )

        # Only non-skipped answers are eligible for evidence
        non_skipped = [r for r in responses if not r.is_skipped]
        tokenized = [(r, *_tokenize(r.answer_text)) for r in non_skipped]
        substantive_count = sum(1 for _, _, _, wc in tokenized if wc >= min_words)

        skill_items: List[SkillAssessmentItem] = []
        skill_scores: Dict[str, int] = {}
        skill_response_ids: Dict[str, List[str]] = {}
        skill_names: Dict[str, str] = {}

        for skill_def in rubric["skills"]:
            skill_id = skill_def["id"]
            skill_name = skill_def["name"]
            category = skill_def["category"]
            keywords = skill_def["keywords"]
            skill_names[skill_id] = skill_name

            evidence_list: List[SkillEvidenceItem] = []
            total_hits = 0

            for rec, lowered, word_set, wc in tokenized:
                if wc < 2:
                    continue
                hits = _match_keywords(lowered, word_set, keywords)
                if hits:
                    # Deterministic cap of top 4 indicators per answer
                    top_hits = hits[:4]
                    total_hits += len(hits)
                    evidence_list.append(
                        SkillEvidenceItem(
                            responseId=rec.response_id,
                            questionId=rec.question_id,
                            questionIndex=rec.main_question_index,
                            matchedIndicators=top_hits,
                            answerExcerpt=_make_excerpt(rec.answer_text),
                            answerSource=rec.answer_source if rec.answer_source in ("preset", "preset_edited", "custom") else "custom",
                        )
                    )

            level = _classify_level(len(evidence_list), total_hits)
            level_score = int(levels_cfg[level]["score"])
            level_label = str(levels_cfg[level]["label"])
            skill_scores[skill_id] = level_score
            skill_response_ids[skill_id] = [e.responseId for e in evidence_list]

            if level == "insufficient":
                explanation = (
                    "There was not enough evidence in your submitted answers to evaluate this skill yet. "
                    "Missing evidence does not mean you lack this skill."
                )
            else:
                q_nums = sorted({e.questionIndex for e in evidence_list})
                q_text = ", ".join(f"Q{n}" for n in q_nums[:3])
                reason = f"referenced in {q_text}"
                explanation = skill_def["evidenceSummaryTemplate"].format(reason=reason)

            skill_items.append(
                SkillAssessmentItem(
                    skillId=skill_id,
                    skillName=skill_name,
                    category=category,
                    level=level,
                    levelLabel=level_label,
                    explanation=explanation,
                    evidence=evidence_list,
                )
            )

        # Insufficient evidence check: never invent recommendations when answers are sparse
        demonstrated_skills = [
            s for s in skill_items if s.level in ("emerging", "demonstrated", "strongly_demonstrated")
        ]
        insufficient = (
            substantive_count < min_substantive
            or len(demonstrated_skills) < 2
        )

        recommendations: List[CareerRecommendationItem] = []
        insufficient_msg = None

        if insufficient:
            insufficient_msg = (
                "More information is needed before suggesting career matches. "
                "Several questions were skipped or had very brief answers, so CareerQuest will not guess. "
                "You can retry this practice interview, continue exploring your original role, or return to the lobby."
            )
        else:
            recommendations = self._match_careers(
                original_role_id=original_role_id,
                skill_scores=skill_scores,
                skill_response_ids=skill_response_ids,
                skill_names=skill_names,
            )
            if not recommendations:
                insufficient = True
                insufficient_msg = (
                    "Your answers did not provide enough specific skill signals to support a reliable career match yet. "
                    "Try answering a few more scenarios in detail, or explore any booth directly from the lobby."
                )

        # Always show all 5 core skills + any supporting skills that have evidence
        visible_skills = [
            s for s in skill_items if s.category == "core" or len(s.evidence) > 0
        ]

        return InterviewAssessmentResult(
            interviewId=interview_id,
            sessionId=session_id,
            originalRoleId=original_role_id,
            status="completed",
            assessmentSource=provider_mode,
            assessmentSourceLabel=SOURCE_LABELS[provider_mode],
            disclaimer=self._content.interviews_data["disclaimer"],
            closingDialogue=bank["closingDialogue"] if bank else "Thank you for completing the practice interview!",
            answeredMainQuestions=answered_main,
            skippedMainQuestions=skipped_main,
            followUpsAnswered=followups_answered,
            insufficientEvidence=insufficient,
            insufficientEvidenceMessage=insufficient_msg,
            skills=visible_skills,
            recommendations=recommendations,
        )

    def _match_careers(
        self,
        original_role_id: str,
        skill_scores: Dict[str, int],
        skill_response_ids: Dict[str, List[str]],
        skill_names: Dict[str, str],
    ) -> List[CareerRecommendationItem]:
        explanations = self._content.rubric_data.get("careerMatchExplanations", {})
        scored_candidates: List[Tuple[int, int, int, Dict[str, Any], List[str], List[str]]] = []

        for career in self._content.list_careers():
            cid = career["id"]
            weighted_total = 0
            matched_skill_names: List[str] = []
            supporting_ids_ordered: List[str] = []
            seen_resp_ids: Set[str] = set()

            for sw in career.get("skillWeights", []):
                sid = sw["skill"]
                weight = int(sw["weight"])
                lvl_score = skill_scores.get(sid, 0)
                if lvl_score > 0:
                    weighted_total += lvl_score * weight
                    matched_skill_names.append(skill_names.get(sid, sid))
                    for rid in skill_response_ids.get(sid, []):
                        if rid not in seen_resp_ids:
                            seen_resp_ids.add(rid)
                            supporting_ids_ordered.append(rid)

            # Require meaningful evidence across at least 2 role skills and score >= 6
            if weighted_total >= 6 and len(matched_skill_names) >= 2 and supporting_ids_ordered:
                # Deterministic tie-break: higher score, more matched skills, lower canonical career.order
                scored_candidates.append(
                    (
                        -weighted_total,
                        -len(matched_skill_names),
                        int(career["order"]),
                        career,
                        matched_skill_names,
                        supporting_ids_ordered,
                    )
                )

        scored_candidates.sort(key=lambda item: (item[0], item[1], item[2]))

        results: List[CareerRecommendationItem] = []
        seen_careers: Set[str] = set()
        for _, _, _, career, matched_skills, resp_ids in scored_candidates[:3]:
            cid = career["id"]
            if cid in seen_careers:
                continue
            seen_careers.add(cid)

            base_reason = explanations.get(
                cid,
                "Your practice responses showed strengths aligned with this career path.",
            )
            skill_list = ", ".join(matched_skills[:3])
            reason = f"{base_reason} Supported by demonstrated signals in: {skill_list}."

            results.append(
                CareerRecommendationItem(
                    careerId=cid,
                    careerName=career["name"],
                    shortDescription=career["summary"],
                    reason=reason,
                    demonstratedSkills=matched_skills,
                    supportingResponseIds=resp_ids[:6],
                    isOriginalRole=(cid == original_role_id),
                )
            )

        return results
