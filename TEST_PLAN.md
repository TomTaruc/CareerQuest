# CareerQuest — Test Plan

## 1. Automated Test Suites

### A. Backend & Security Tests (`backend/tests/`, `pytest`)
- `test_api_and_security.py` (9 tests): Health endpoint credential redaction, 5-role catalog, invalid role rejection, empty/whitespace/oversized input validation, guest session isolation (403), `requestId` idempotency replay, stale `questionId` guard (409), cancel lock, rate limit (429), safe non-transcript logging.
- `test_interview_and_ai.py` (13 tests): Full 7-question interviews for all 5 roles, follow-up limits (`<=1/q`, `<=2/interview`, total stays 7), clean skip progression, 9 mocked AI failure fallback modes (`MISSING_API_KEY`, `TIMEOUT`, `RATE_LIMITED`, `QUOTA_EXHAUSTED`, `UNSUPPORTED_MODEL`, `MALFORMED_JSON`, `SAFETY_FILTERED`, `SERVICE_UNAVAILABLE`, `NETWORK_ERROR`), Gemini header-only key & prompt-injection defense, malformed JSON & safety filter handling.
- `test_assessment_and_matching.py` (3 tests): Scenario 1 (`software_developer` -> recommends `it_project_coordinator` with real `responseId` evidence and no `%`), insufficient evidence returns 0 recommendations, deterministic repeatable tie-breaking.

### B. Unity Edit Mode Tests (`Assets/CareerQuest/Tests/EditMode/CareerQuestEditModeTests.cs`)
- 5 approved booths & 7 questions per role; interview input validation; follow-up limits; duplicate `requestId` protection; Scenario 1 evidence-linked recommendation; insufficient evidence; playable mission XP once vs preview mission 0 XP; roadmap availability & personalization across all 5 roles; XP anti-farming & badge unlocks; opt-in local save, corrupt JSON recovery, and reset.

### C. Unity Play Mode Tests (`Assets/CareerQuest/Tests/PlayMode/CareerQuestPlayModeTests.cs`)
- `OfficeEntrance` horizontal movement + door transition to `CareerLobby`.
- `CareerLobby` 5 booths + Welcome Desk registration, 4-direction movement, approach booth anchor, Role Info modal opens & locks player movement.
- End-to-end `ResultsView` -> `TrialMission` -> `CareerRoadmap` preserving `originalRoleId` while switching `selectedRoleId`.

## 2. End-to-End Playthrough Scenarios (Section 28)

1. **Recommended-career journey:** Guest -> Entrance -> Lobby -> Software Developer interview (teamwork/planning answers) -> IT Project Coordinator recommendation -> Try pilot mission -> Open IT Project Coordinator roadmap -> Verify Journal/XP/Badges -> Return to Lobby.
2. **Keep original career:** Finish interview -> Keep Exploring Original Role -> Verify roadmap matches original role.
3. **Explore all five booths:** Visit all 5 booths, verify distinct NPCs, role details, and question banks.
4. **AI unavailable:** Run without backend or with invalid key -> verify Fallback Mode banner, preserved progress, valid results.
5. **Insufficient evidence:** Skip questions -> verify honest insufficient-evidence screen with zero invented matches.
6. **Repeated interactions:** Reopen modals, retry mission, revisit booths -> verify no duplicate XP and no stuck input.
7. **Mobile viewport playthrough:** Test `360×800`, `390×844`, `844×390` touch D-pad, Quick Booths drawer, scrolling, and text input.
8. **Persistence & privacy:** Verify fresh guest session isolation, opt-in save/continue, and confirmed reset.
