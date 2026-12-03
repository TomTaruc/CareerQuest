from __future__ import annotations

import logging
from pathlib import Path

from fastapi.testclient import TestClient

from app.config import Settings
from app.main import create_app


def _make_client(rate_limit: int = 60, gemini_key: str = "") -> TestClient:
    settings = Settings(
        ai_provider="demo" if not gemini_key else "gemini",
        gemini_api_key=gemini_key,
        rate_limit_per_minute=rate_limit,
    )
    app = create_app(settings=settings)
    return TestClient(app)


def test_health_endpoint_hides_credentials():
    secret = "SUPER_SECRET_FAKE_KEY_99999"
    client = _make_client(gemini_key=secret)
    resp = client.get("/api/v1/health")
    assert resp.status_code == 200
    body = resp.json()
    assert body["status"] == "ok"
    assert body["careersLoaded"] == 5
    assert body["geminiConfigured"] is True
    assert secret not in resp.text
    assert resp.headers["X-Content-Type-Options"] == "nosniff"
    assert resp.headers["X-Frame-Options"] == "DENY"


def test_careers_endpoint_returns_five_approved_roles():
    client = _make_client()
    resp = client.get("/api/v1/careers")
    assert resp.status_code == 200
    careers = resp.json()["careers"]
    assert len(careers) == 5
    ids = [c["id"] for c in careers]
    assert ids == [
        "software_developer",
        "cybersecurity_analyst",
        "data_analyst",
        "cloud_support_associate",
        "it_project_coordinator",
    ]
    assert "network_support_specialist" not in ids


def test_invalid_career_id_rejected():
    client = _make_client()
    resp = client.post(
        "/api/v1/interviews/start",
        json={
            "sessionId": "guest_001",
            "careerId": "network_support_specialist",
            "requestId": "req_bad_career",
        },
    )
    assert resp.status_code == 400


def test_empty_whitespace_and_oversized_answers_rejected():
    client = _make_client()
    start = client.post(
        "/api/v1/interviews/start",
        json={
            "sessionId": "guest_val",
            "careerId": "software_developer",
            "requestId": "req_start_val",
        },
    ).json()
    iid = start["interviewId"]
    qid = start["currentQuestion"]["questionId"]

    for idx, bad_text in enumerate(["", "     \n\t  ", "a", "x" * 1501]):
        r = client.post(
            f"/api/v1/interviews/{iid}/answer",
            json={
                "sessionId": "guest_val",
                "questionId": qid,
                "answerText": bad_text,
                "requestId": f"req_bad_{idx}",
            },
        )
        assert r.status_code == 422, f"Expected 422 for payload index {idx}, got {r.status_code}"


def test_session_isolation_blocks_other_guest_sessions():
    client = _make_client()
    start = client.post(
        "/api/v1/interviews/start",
        json={
            "sessionId": "guest_alice",
            "careerId": "data_analyst",
            "requestId": "req_alice_start",
        },
    ).json()
    iid = start["interviewId"]
    qid = start["currentQuestion"]["questionId"]

    # Another session attempting to answer, skip, cancel, or read result must get 403
    for method, url, payload in [
        (
            "post",
            f"/api/v1/interviews/{iid}/answer",
            {
                "sessionId": "guest_bob",
                "questionId": qid,
                "answerText": "I would clean the spreadsheet first and check blanks.",
                "requestId": "req_bob_1",
            },
        ),
        (
            "post",
            f"/api/v1/interviews/{iid}/skip",
            {"sessionId": "guest_bob", "questionId": qid, "requestId": "req_bob_2"},
        ),
        (
            "post",
            f"/api/v1/interviews/{iid}/cancel",
            {"sessionId": "guest_bob", "requestId": "req_bob_3"},
        ),
        ("get", f"/api/v1/interviews/{iid}/result?sessionId=guest_bob", None),
    ]:
        resp = getattr(client, method)(url, json=payload) if payload else getattr(client, method)(url)
        assert resp.status_code == 403


def test_idempotency_and_question_mismatch_guards():
    client = _make_client()
    start = client.post(
        "/api/v1/interviews/start",
        json={
            "sessionId": "guest_idem",
            "careerId": "software_developer",
            "requestId": "req_idem_start",
        },
    ).json()
    iid = start["interviewId"]
    qid = start["currentQuestion"]["questionId"]

    first = client.post(
        f"/api/v1/interviews/{iid}/answer",
        json={
            "sessionId": "guest_idem",
            "questionId": qid,
            "answerText": "I check the error message, reproduce the bug, and isolate the failing module.",
            "requestId": "req_idem_a1",
        },
    )
    assert first.status_code == 200
    assert first.json()["idempotentReplay"] is False

    # Replay with identical requestId must NOT advance or double-record
    replay = client.post(
        f"/api/v1/interviews/{iid}/answer",
        json={
            "sessionId": "guest_idem",
            "questionId": qid,
            "answerText": "I check the error message, reproduce the bug, and isolate the failing module.",
            "requestId": "req_idem_a1",
        },
    )
    assert replay.status_code == 200
    assert replay.json()["idempotentReplay"] is True
    assert replay.json()["recordedResponseId"] == first.json()["recordedResponseId"]

    # Stale questionId with a NEW requestId must fail with 409
    stale = client.post(
        f"/api/v1/interviews/{iid}/answer",
        json={
            "sessionId": "guest_idem",
            "questionId": qid,
            "answerText": "Trying to overwrite old question.",
            "requestId": "req_idem_stale",
        },
    )
    assert stale.status_code == 409


def test_cancel_interview_blocks_further_actions():
    client = _make_client()
    start = client.post(
        "/api/v1/interviews/start",
        json={
            "sessionId": "guest_cancel",
            "careerId": "cloud_support_associate",
            "requestId": "req_cancel_start",
        },
    ).json()
    iid = start["interviewId"]
    qid = start["currentQuestion"]["questionId"]

    cancel_resp = client.post(
        f"/api/v1/interviews/{iid}/cancel",
        json={"sessionId": "guest_cancel", "requestId": "req_cancel_do"},
    )
    assert cancel_resp.status_code == 200
    assert cancel_resp.json()["status"] == "cancelled"

    ans_resp = client.post(
        f"/api/v1/interviews/{iid}/answer",
        json={
            "sessionId": "guest_cancel",
            "questionId": qid,
            "answerText": "Too late answer.",
            "requestId": "req_after_cancel",
        },
    )
    assert ans_resp.status_code == 409


def test_rate_limit_enforced():
    client = _make_client(rate_limit=5)
    codes = [client.get("/api/v1/careers").status_code for _ in range(7)]
    assert codes[:5] == [200, 200, 200, 200, 200]
    assert 429 in codes[5:]


def test_safe_logging_never_records_student_answers(caplog):
    caplog.set_level(logging.INFO)
    client = _make_client()
    secret_phrase = "UNIQUE_STUDENT_PRIVATE_TEXT_77412"
    start = client.post(
        "/api/v1/interviews/start",
        json={
            "sessionId": "guest_log",
            "careerId": "cybersecurity_analyst",
            "requestId": "req_log_start",
        },
    ).json()
    iid = start["interviewId"]
    qid = start["currentQuestion"]["questionId"]
    client.post(
        f"/api/v1/interviews/{iid}/answer",
        json={
            "sessionId": "guest_log",
            "questionId": qid,
            "answerText": f"I would verify the suspicious link first ({secret_phrase}).",
            "requestId": "req_log_ans",
        },
    )
    all_logs = "\n".join(r.getMessage() for r in caplog.records)
    assert secret_phrase not in all_logs
