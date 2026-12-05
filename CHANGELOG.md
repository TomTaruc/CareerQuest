# Changelog — CareerQuest

## [1.1.0] — 2026-12-05
### Added
- **Unified V1.1 Design System (`PixelUITheme.cs`):** Consolidated spacing scale (`Space4`..`Space32`), typography hierarchy (`TypeHero`..`TypeCaption`), touch-friendly minimum heights (`MinTouchHeight = 46f`), viewport-adaptive modal sizing (`FitModalSize`), and reusable UI primitives (`CreateStatusPill`, `CreateIcon`, `CreateProgressBar`, `CreateToggleRow`, `CreateCollapsibleSection`).
- **21 New Original V1.1 Pixel-Art Assets (`scripts/generate_assets_v1_1.py`):** Interactive closed/open office doors (`office_door_closed`, `office_door_open`), 5 decorative role wall displays (`wall_bug_board`, `wall_alert_panel`, `wall_chart_screen`, `wall_server_rack`, `wall_kanban_board`), 5 role icons (`icon_role_*`), 6 skill icons (`icon_skill_*`), and 6 large 96×96 opposing conversation portraits (`interview_player_right` + 5 `interview_npc_*`).
- **Assisted Interview Answer Selection (A/B/C/Other):** Upgraded `interviews.json` (`schemaVersion: 2`, `1.1.0`) with 3 realistic, non-leading workplace approaches for all 35 main questions and 35 predefined follow-ups, keyboard shortcuts (`1/A..4/D` when input is unfocused), editable pre-fill without auto-submitting, automatic free-text fallback on dynamic Live AI follow-ups, and backward-compatible `answerSource` (`preset` / `preset_edited` / `custom`) provenance across client and FastAPI backend.
- **Structured 4-Stage Technical Roadmaps:** Upgraded `roadmaps.json` (`schemaVersion: 2`, `1.1.0`) with 4 collapsible technical learning milestones (objective, tools/technologies, hands-on practice exercise) per career, clearly separating behavioral interview strengths from technical skills to learn.
- **SRS Open-Issue Safeguards (`OI-01`..`OI-05`):**
  - `OI-01`: `POST /api/v1/interviews/{id}/complete` rejects premature in-progress completion with `409 Conflict`.
  - `OI-02`: 30-minute inactivity session TTL (`1800s`) and response/idempotency cache cleanup on cancel.
  - `OI-03`: Lock interview to fallback mode once Live AI fails so displayed mode matches active behavior, with student-friendly notice (`"Live AI is unavailable. Continue in practice mode."`).
  - `OI-04`: Clause-level negation-aware rubric scoring in both Python (`assessment.py`) and C# (`LocalAssessmentEngine.cs`) preventing false positives on negated keywords.
  - `OI-05`: Strict JSON type validation in `GeminiProvider`.
- **Expanded Automated Testing & Multi-Resolution Visual Verification:** Grew suite from `39/39` to **`50/50`** passing automated tests (`31` backend `pytest`, `13` Unity EditMode, `6` Unity PlayMode) and 23 visually audited Unity screenshots across `1920×1080`, `1366×768`, `1280×720`, `390×844`, and `360×800`.

### Changed
- **Main Menu (`MainMenuController`):** Bright unobscured HQ backdrop with drifting clouds (respecting Reduced Motion), concise 1-line tagline description, enlarged balanced menu card, and unstretched 16:9 aspect-ratio framing on portrait mobile screens.
- **Side-View Office Entrance (`CareerQuestProjectBuilder`):** Reframed camera (`orthoSize = 4.25f`, `y = 0.25f`) so the full `CAREERQUEST HQ` roof sign, windows, glass doors, bushes, sidewalk, and student sit cleanly below the HUD.
- **Career Lobby (`CareerQuestProjectBuilder`, `CareerBooth`):** Redesigned all 5 career booths into recognizable mini-offices with role icons, wall equipment, visible NPCs, and interactive entrance doors that highlight and swing open on approach.
- **Welcome Desk & Career Info (`ModalControllers`):** Replaced dense text blocks with a 3-step visual onboarding guide (`1. Explore`, `2. Interview`, `3. Discover`) and a character-led Role Information screen (`Back to Lobby`, `View Roadmap`, `Start Interview`).
- **Complete Interview Room Redesign (`InterviewRoomController`):** Face-to-face opposing student (left) & employer NPC (right) portraits with active-speaker frame switching, compact question panel keeping all 4 A/B/C/D options visible above the fold, expandable `History (N)` drawer, consistent `Live AI` / `Demonstration` / `Fallback` pills, and `"Interviewer is thinking..."` submission lock.
- **Results, Trial Mission, Journal & Settings (`ResultsViewController`, `TrialMissionController`, `ModalControllers`):** Added skill icons & collapsible `[+] View Evidence` drawers, top-placed encouraging `More Practice Needed` card when evidence is insufficient, color+icon task status pills (`[!] Delayed`, `[X] Blocked`), concise `Mission Preview` copy (`"This scenario is not yet playable."`), graphical achievement progress bars in Career Journal, and grouped ON/OFF toggles with collapsible Privacy details in Settings.
- **Documentation:** Reconciled `REQUIREMENTS_TRACEABILITY.md` against the official final 30-page SRS (`docs/references/CareerQuest_SRS_Final.pdf`), archived V1.0 baseline screenshots in `docs/screenshots_v1_0_baseline/`, and regenerated the 21-page V1.1 `CareerQuest_Screenshots_Showcase.pdf`.

---

## [1.0.0-dev] — 2026-12-03
### Added
- **Baseline & Content:** Audited all Group 2 reference documents; created shared versioned JSON content (`careers.json`, `interviews.json`, `rubric.json`, `missions.json`, `roadmaps.json`) covering all 5 approved IT career booths and 7 questions per role.
- **FastAPI Backend (`backend/`):** Provider-independent AI architecture (`GeminiProvider`, `DemoProvider`, `InterviewFallbackService`), deterministic evidence-based `AssessmentService`, session isolation, idempotency, rate limiting, prompt-injection defense, safe logging, and 25 passing `pytest` tests.
- **Pixel-Art Visuals & Audio:** Generated 45 original 32×32-grid retro pixel-art PNG assets (side-view HQ, top-down lobby tileset, 5 role desks, cozy office props, 4-direction animated player, 6 animated NPCs + portraits, interview room, 9-slice UI panels/buttons, badges) and 9 original retro WAV audio clips.
- **Unity 6 LTS Client (`Assets/CareerQuest/`):** Complete modular C# runtime covering `GuestSessionManager`, `LocalSaveService`, `ProgressionService`, `LocalAssessmentEngine`, `InterviewStateMachine`, `BackendApiClient`, `MissionService`, `RoadmapBuilder`, `PlayerInputRouter`, side-view & top-down controllers, `InteractionController`, pixel-art UI theme & modals, all 7 scene controllers, automated Editor project/scene/WebGL builder, custom responsive WebGL template, and Edit Mode + Play Mode test suites.
