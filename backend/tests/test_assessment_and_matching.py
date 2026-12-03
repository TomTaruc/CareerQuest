from __future__ import annotations

from app.assessment import AssessmentService, RecordedAnswer
from app.config import get_settings
from app.content_loader import ContentRepository


def _service() -> AssessmentService:
    content = ContentRepository(get_settings().content_dir)
    return AssessmentService(content)


def test_scenario_1_software_dev_interview_recommends_project_coordinator_with_evidence():
    svc = _service()
    responses = [
        RecordedAnswer(
            "resp_01",
            "sd_q1",
            1,
            False,
            "I would organize a quick meeting with my team, list our tasks on a board, and check which deadline is highest priority.",
            False,
        ),
        RecordedAnswer(
            "resp_02",
            "sd_q2",
            2,
            False,
            "I would listen to every classmate, facilitate a fair discussion, and help the group agree on one clear plan together.",
            False,
        ),
        RecordedAnswer(
            "resp_03",
            "sd_q3",
            3,
            False,
            "I would divide the learning checklist with teammates and schedule short updates so everyone shares what they learned.",
            False,
        ),
        RecordedAnswer(
            "resp_04",
            "sd_q4",
            4,
            False,
            "I would review priorities and dependencies, reassign tasks fairly, and communicate progress updates to keep the team aligned.",
            False,
        ),
        RecordedAnswer(
            "resp_05",
            "sd_q5",
            5,
            False,
            "I would explain it clearly in plain words with a simple everyday example so my friend can follow easily.",
            False,
        ),
    ]

    result = svc.evaluate("int_s1", "sess_s1", "software_developer", "demo", responses)
    assert result.originalRoleId == "software_developer"
    assert result.insufficientEvidence is False
    assert 1 <= len(result.recommendations) <= 3

    rec_ids = [r.careerId for r in result.recommendations]
    assert len(rec_ids) == len(set(rec_ids))  # No duplicate recommendations
    assert "it_project_coordinator" in rec_ids
    assert rec_ids[0] == "it_project_coordinator"

    # Every cited responseId must be a real submitted responseId (no invented evidence)
    valid_ids = {r.response_id for r in responses}
    for skill in result.skills:
        for ev in skill.evidence:
            assert ev.responseId in valid_ids
    for rec in result.recommendations:
        assert len(rec.supportingResponseIds) > 0
        for rid in rec.supportingResponseIds:
            assert rid in valid_ids
        assert "%" not in rec.reason  # No arbitrary employability percentages


def test_insufficient_evidence_never_invents_matches():
    svc = _service()
    sparse = [
        RecordedAnswer("resp_01", "sd_q1", 1, False, "idk", False),
        RecordedAnswer("skip_02", "sd_q2", 2, False, "", True),
        RecordedAnswer("skip_03", "sd_q3", 3, False, "", True),
        RecordedAnswer("resp_04", "sd_q4", 4, False, "maybe ok", False),
        RecordedAnswer("skip_05", "sd_q5", 5, False, "", True),
        RecordedAnswer("skip_06", "sd_q6", 6, False, "", True),
        RecordedAnswer("skip_07", "sd_q7", 7, False, "", True),
    ]
    result = svc.evaluate("int_sparse", "sess_sparse", "software_developer", "demo", sparse)
    assert result.insufficientEvidence is True
    assert result.recommendations == []
    assert result.insufficientEvidenceMessage is not None


def test_deterministic_tie_breaking_is_repeatable():
    svc = _service()
    responses = [
        RecordedAnswer(
            "resp_01",
            "cs_q1",
            1,
            False,
            "I would verify the suspicious link safely, protect the password with two-factor authentication, and explain the risk calmly.",
            False,
        ),
        RecordedAnswer(
            "resp_02",
            "cs_q2",
            2,
            False,
            "I would check the login logs, lock the account to prevent a leak, and inform the team with clear details.",
            False,
        ),
        RecordedAnswer(
            "resp_03",
            "cs_q3",
            3,
            False,
            "I would prioritize the urgent security alert first, investigate the root cause step by step, and test our fix.",
            False,
        ),
        RecordedAnswer(
            "resp_04",
            "cs_q4",
            4,
            False,
            "I would communicate plainly with users and share an easy habit to stay safe online.",
            False,
        ),
    ]
    r1 = svc.evaluate("int_det", "sess_det", "cybersecurity_analyst", "demo", responses)
    r2 = svc.evaluate("int_det", "sess_det", "cybersecurity_analyst", "demo", responses)
    assert [x.careerId for x in r1.recommendations] == [x.careerId for x in r2.recommendations]
    assert r1.recommendations[0].careerId == "cybersecurity_analyst"
