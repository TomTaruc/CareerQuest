# CareerQuest V1.1 — Requirements Traceability Matrix

> **Formal SRS Reconciliation (V1.1):** Reconciled directly against Group 2's official final **Software Requirements Specification** (`docs/references/CareerQuest_SRS_Final.pdf`, 30 pages, `FR-01`..`FR-25`, `NFR-01`..`NFR-09`, `AC-01`..`AC-34`, and Open Issues `OI-01`..`OI-06`). Approved V1.1 UI/UX extensions (`V1.1-EXT-01`..`03`) are documented explicitly at the bottom without breaking V1.0 SRS contracts.

---

## 1. Functional Requirements (`FR-01` .. `FR-25`)

| SRS ID | Summary | Implementing Component(s) | Automated Test / Evidence | Status |
|---|---|---|---|---|
| **FR-01** | Start immediately in Guest Mode without registration or PII | `GuestSessionManager`, `MainMenuController` | `LocalSaveService_*`, `01_main_menu.png`, `18_mobile_main_menu_360x800.png` | **Implemented and verified** |
| **FR-02** | Side-view CareerQuest HQ entrance with movement & Enter Office transition | `SideViewPlayerController`, `OfficeDoorTrigger`, `OfficeEntranceController` | `OfficeEntrance_PlayerMovesHorizontally_AndDoorInteractTriggersLobby`, `02_office_entrance.png`, `03_enter_office_interaction.png` | **Implemented and verified** |
| **FR-03** | Top-down Career Lobby with 5 approved IT careers + Welcome Desk | `LobbySceneController`, `TopDownPlayerController`, `CareerBooth`, `WelcomeDeskInteractable`, `ResponsiveLobbyCamera` | `CareerLobby_HasAllFiveBooths_*`, `V1_1_AllFiveLobbyOffices_*`, `04_topdown_career_lobby.png`, `04b_lobby_office_door_focused.png` | **Implemented and verified** |
| **FR-04** | Dismissible & re-openable Welcome Desk guide with controls & fictional disclaimer | `CareerQuestModals.ShowWelcomeDeskModal` | `05_welcome_desk_modal.png` | **Implemented and verified** |
| **FR-05** | Career Information screen for all 5 roles with responsibilities, skills & clear actions | `CareerQuestModals.ShowRoleInfoModal`, `careers.json` | `Content_HasExactlyFiveApprovedBooths_*`, `test_careers_endpoint_*`, `06_role_info_software_developer.png` | **Implemented and verified** |
| **FR-06** | 7-question practice interview with free-text input, Skip Question, and Cancel/Leave | `InterviewRoomController`, `InterviewStateMachine`, `backend/app/interview_service.py` | `InterviewStateMachine_*`, `test_all_five_career_interviews_*`, `test_skipping_*`, `test_cancel_*`, `07_interview_room.png` | **Implemented and verified** |
| **FR-07** | Bounded follow-ups (max 1 per main question, max 2 per interview) | `InterviewStateMachine`, `backend/app/interview_service.py` | `InterviewStateMachine_EnforcesFollowUpLimitsAndSevenMainQuestions`, `test_all_five_career_interviews_*` | **Implemented and verified** |
| **FR-08** | Provider-independent AI modes (`Live AI`, `Demonstration`, `Fallback`) with transparent labels & lock-to-fallback (OI-03) | `GeminiProvider`, `DemoProvider`, `InterviewFallbackService`, `InterviewStateMachine` | `test_fallback_mode_*` (9 cases), `test_oi03_fallback_locks_*` | **Implemented and verified** *(Live Gemini key smoke test unverified)* |
| **FR-09** | Input validation (empty, whitespace, min length, max 1500 chars) & safe text rendering | `InterviewStateMachine.ValidateAnswer`, `backend/schemas/models.py`, TMP `richText=false` | `InterviewStateMachine_ValidatesEmpty*`, `test_empty_whitespace_and_oversized_answers_rejected` | **Implemented and verified** |
| **FR-10** | Evidence-based assessment across 5 core skills + supporting career tags tied to `responseId` | `AssessmentService`, `LocalAssessmentEngine`, `rubric.json` | `Assessment_Scenario1_*`, `test_scenario_1_*`, `08_results_assessment_and_matching.png` | **Implemented and verified** |
| **FR-11** | No employability percentages, hiring claims, or ungrounded AI scores | `AssessmentService`, `LocalAssessmentEngine`, `ResultsViewController` | `08_results_assessment_and_matching.png`, `15_results_insufficient_evidence.png` | **Implemented and verified** |
| **FR-12** | Insufficient-evidence handling without inventing matches | `AssessmentService`, `LocalAssessmentEngine`, `ResultsViewController` | `Assessment_InsufficientEvidence_*`, `test_insufficient_evidence_*`, `15_results_insufficient_evidence.png` | **Implemented and verified** |
| **FR-13** | Up to 3 deterministic career recommendations with explainable skill links & tie-breaking | `AssessmentService`, `LocalAssessmentEngine` | `test_deterministic_tie_breaking_is_repeatable`, `Assessment_Scenario1_*` | **Implemented and verified** |
| **FR-14** | Separate `originalRoleId` vs `selectedRoleId`, ability to retain original role, reject premature `/complete` (OI-01) | `GuestSessionManager`, `ResultsViewController`, `interview_service.py` | `EndToEnd_ResultsToMissionToRoadmap_*`, `test_oi01_premature_complete_*` | **Implemented and verified** |
| **FR-15** | Playable IT Project Coordinator pilot trial mission (`Sprint Rescue`) with choices, trade-offs & replay | `MissionService`, `TrialMissionController`, `missions.json` | `Missions_PlayableAwardsOnce_*`, `09_trial_mission_project_coordinator.png` | **Implemented and verified** |
| **FR-16** | Accurately labeled Mission Previews for the other 4 roles without false XP | `MissionService`, `TrialMissionController`, `missions.json` | `Missions_PlayableAwardsOnce_PreviewsCannotAwardXp`, `10_mission_preview_software_dev.png` | **Implemented and verified** |
| **FR-17** | Reusable Personalized Career Roadmap updated for `selectedRoleId` & validated strengths (distinct from starter pre-interview view) | `RoadmapBuilder`, `RoadmapViewController`, `roadmaps.json` | `RoadmapBuilder_UpdatesForAllFiveRolesAndPersonalizesStrengths`, `11_personalized_roadmap.png`, `17_mobile_roadmap_390x844.png` | **Implemented and verified** |
| **FR-18** | Exploration XP (+10/+30/+25/+10) with strict deduplication (no farming) | `ProgressionService`, `PersistentHudController` | `Progression_DeduplicatesXpAndUnlocksCareerExplorerAtThreeBooths` | **Implemented and verified** |
| **FR-19** | Three milestone badges (`First Interview`, `Career Explorer`, `Problem Solver`) with toast notification | `ProgressionService`, `PersistentHudController` | `Progression_DeduplicatesXp*`, `Missions_PlayableAwardsOnce*`, `13_career_journal.png` | **Implemented and verified** |
| **FR-20** | Career Journal displaying XP, badges, visited offices, interviews, missions, and roadmaps | `CareerQuestModals.ShowCareerJournalModal` | `13_career_journal.png` | **Implemented and verified** |
| **FR-21** | Opt-in local device save, Continue button visibility, corruption recovery, confirmed Reset | `LocalSaveService`, `MainMenuController`, `CareerQuestModals.ShowSettingsModal` | `LocalSaveService_HandlesOptInCorruptSaveAndResetSafely`, `14_settings_privacy.png` | **Implemented and verified** |
| **FR-22** | Audio controls (mute/sound toggle) & Reduced Motion accessibility toggle | `AudioManager`, `MainMenuController`, `OfficeEntranceController`, `CareerQuestModals.ShowSettingsModal` | `14_settings_privacy.png` | **Implemented and verified** |
| **FR-23** | Desktop & mobile controls (`WASD`/Arrows, `E`, Touch D-Pad, tap-to-enter, quick Offices menu) | `PlayerInputRouter`, `PersistentHudController`, `LobbySceneController` | `OfficeEntrance_*`, `CareerLobby_*`, `12_mobile_lobby_390x844.png` | **Implemented and verified** *(physical mobile hardware unverified)* |
| **FR-24** | Session isolation & idempotent turn submission (`requestId` + `questionId` validation) | `backend/app/interview_service.py`, `InterviewStateMachine` | `test_session_isolation_*`, `test_idempotency_and_question_mismatch_guards`, `InterviewStateMachine_DuplicateRequestId*` | **Implemented and verified** |
| **FR-25** | Fictional employer & educational practice disclaimers preserved across onboarding, interviews, results & settings | `ModalControllers`, `InterviewRoomController`, `ResultsViewController`, `RoadmapViewController` | Screenshots `01`, `05`, `06`, `07`, `08`, `11`, `14` | **Implemented and verified** |

---

## 2. Non-Functional Requirements (`NFR-01` .. `NFR-09`) & SRS Open Issues (`OI-01` .. `OI-06`)

| ID | Requirement / Issue | Resolution & Verification Evidence | Status |
|---|---|---|---|
| **NFR-01** | Readable, cohesive 2D pixel-art presentation across desktop (`1920×1080`, `1366×768`, `1280×720`) and mobile (`390×844`, `360×800`) | Unified V1.1 `PixelUITheme` spacing/typography scale + 23 visually inspected screenshots | **Implemented and verified** |
| **NFR-02** | Server-side AI credentials only (`x-goog-api-key` header), no client exposure, no `.env` committed | `GeminiProvider`, `.gitignore`, `test_health_endpoint_hides_credentials` | **Implemented and verified** |
| **NFR-03** | Prompt-injection defense, rate limiting (`429`), security headers, CORS allow-list | `backend/app/main.py`, `GeminiProvider`, `test_api_and_security.py` (9/9 PASS) | **Implemented and verified** |
| **NFR-04 / OI-02** | In-memory interview session expiry (30-min inactivity TTL) + cache cleanup on cancel, zero transcript logging | `interview_service.py` (`purge_expired_sessions` 1800s TTL + cancel cache wipe), `test_oi02_*`, `test_safe_logging_*` | **Implemented and verified** |
| **NFR-05 / OI-03** | Consistent fallback locking once Live AI fails + student-friendly notice without internal codes | `interview_service.py` (`locked_to_fallback`), `InterviewStateMachine.ActivateOfflineFallback`, `test_oi03_*` | **Implemented and verified** |
| **NFR-06 / OI-04** | Clause-level negation-aware rubric scoring (preventing false positives on negated keywords) | `backend/app/assessment.py` & `LocalAssessmentEngine.cs`, `test_oi04_*`, `V1_1_Assessment_OI04_*` | **Implemented and verified** |
| **NFR-07** | WebGL deployment readiness & static HTTP serving with `application/wasm` MIME type | `Builds/WebGL` exit 0 + `scripts/serve_webgl.py` live check | **Implemented; partially verified** *(live Chrome DevTools & physical mobile unverified)* |
| **NFR-08 / OI-05** | Strict JSON type validation on Gemini responses (`acknowledgement`, `shouldFollowUp`, `followUpQuestion`) | `GeminiProvider._parse_structured_output`, `test_oi05_*` | **Implemented and verified** |
| **NFR-09 / OI-01** | Reject premature `/complete` (`409 Conflict`) while keeping completed `/complete` idempotent | `interview_service.py`, `test_oi01_*` | **Implemented and verified** |
| **OI-06** | Live Gemini API key end-to-end verification in a deployed environment | Documented in `DEPLOYMENT.md` & `QA_REPORT.md`; requires user-supplied `GEMINI_API_KEY` | **Pending user API key** |

---

## 3. Documented V1.1 UI/UX Extensions (Backward-Compatible Beyond V1.0 SRS)

| Extension ID | Description | Components | Verification | Status |
|---|---|---|---|---|
| **V1.1-EXT-01** | **Assisted A/B/C/Other Interview Answer Selection:** 3 authored role-specific approaches per main question (35×3) and predefined follow-up (35×3), plus Option D (`Other — Write my own answer`). Clicking A/B/C populates the editable box without auto-submitting; dynamic Live AI follow-ups default directly to free-text; `answerSource` (`preset`/`preset_edited`/`custom`) tracked end-to-end. | `interviews.json` (v1.1.0), `InterviewRoomController`, `InterviewStateMachine`, `BackendApiClient`, `backend/schemas/models.py` | `V1_1_Content_*`, `V1_1_InterviewStateMachine_*`, `V1_1_InterviewRoom_SelectAssistedOption_*`, `test_v1_1_shared_content_*`, screenshots `07`, `07b`, `16` | **Implemented and verified** |
| **V1.1-EXT-02** | **Themed Career Mini-Offices with Interactive Doors:** All 5 lobby areas upgraded into recognizable mini-offices with role icons, decorative wall equipment displays, workstation desks, employer NPCs, and animated open/closed entrance doors. | `CareerQuestProjectBuilder`, `CareerBooth`, `scripts/generate_assets_v1_1.py` | `V1_1_AllFiveLobbyOffices_AreIndividuallyAccessible_AndDoorsOpenOnApproach`, screenshots `04`, `04b`, `19` | **Implemented and verified** |
| **V1.1-EXT-03** | **Structured 4-Stage Technical Career Roadmaps:** Vertical collapsible milestone timeline separating demonstrated interview behaviors from 4 concrete technical learning stages (`stageNumber`, `title`, `explanation`, `objective`, `tools`, `exercise`) for every career. | `roadmaps.json` (v1.1.0), `RoadmapBuilder`, `RoadmapViewController` | `V1_1_Content_*`, `test_v1_1_shared_content_*`, screenshots `11`, `17` | **Implemented and verified** |
