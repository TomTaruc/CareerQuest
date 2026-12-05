# CareerQuest V1.1 — Technical, Visual & SRS Improvement Plan

**Baseline Branch:** `dev/careerquest-v1` (`56acc2c`)  
**Working Branch:** `dev/careerquest-v1.1`  
**Baseline Tests:** `25/25` backend `pytest` PASS; `10/10` Unity EditMode PASS; `4/4` Unity PlayMode PASS.  
**Baseline Screenshots Archived:** `docs/screenshots_v1_0_baseline/` (17 PNGs).  
**Final SRS Audited:** `docs/references/CareerQuest_SRS_Final.pdf` (Version 1.0, Dec 5, 2026 — FR-01..FR-25, NFR-01..NFR-09, AC-01..AC-34, OI-01..OI-06).

## Part 1 — SRS Defect & Safeguard Fixes (Separately Tested, Backward-Compatible)
1. **OI-01 (FR-14):** Reject `POST /api/v1/interviews/{id}/complete` with `409 Conflict` when interview is still `in_progress` (premature completion); retain automatic completion on final turn and idempotent return on already-completed interviews.
2. **OI-02 (NFR-04):** Enforce 30-minute (`1800s`) inactivity expiration for server interview states and request caches, plus immediate cache purge on explicit cancellation/termination.
3. **OI-03 (FR-08, NFR-05):** Lock an interview into `fallback` mode for all subsequent turns once live AI fails so displayed mode always matches actual provider behavior, and enforce the 26-second total wait ceiling.
4. **OI-04 (NFR-06):** Add negation-aware keyword matching in both Python `AssessmentService` and C# `LocalAssessmentEngine` so negated statements ("I do not plan", "never work in a team") are not miscounted as positive evidence.
5. **OI-05 (NFR-08):** Strengthen strict type validation in `GeminiProvider._parse_response` (reject non-string acknowledgement, non-boolean `shouldFollowUp`, oversized text, and adversarial injections cleanly into fallback).

## Part 2 — V1.1 UI/UX & Presentation Enhancements
1. **Unified Design System (`CareerQuestDesignSystem` + `PixelUITheme`):** Consolidated spacing scale (4/8/12/16/24/32), readable desktop & mobile typography targets, consistent button/toggle/card/pill/expandable-section primitives, clear keyboard focus & hover/selected states, and consistent concise player-facing copy (`Start Interview`, `Keep My Original Role`, `Your Skills`, `Your Career Roadmap`, `Back to Lobby`, `Save Progress on This Device`).
2. **New Pixel-Art Assets (`scripts/generate_assets.py`):** Interactive career office doors (closed & glowing-open states), 5 crisp role icons, 5 core skill icons, status badge icons, larger 96×96 expressive opposing interview portraits (player facing right, 5 employer NPCs facing left), and enriched office interiors (bug-tracking board, alert dashboard, data charts, server racks, Kanban planning desk) + warm interior entrance glow for HQ doors.
3. **Main Menu & Side-View Entrance:** Brighter unobstructed HQ backdrop, subtle ambient cloud motion (respecting reduced motion), concise single-line tagline description, tighter camera framing on HQ entrance, and prominent `[E] Enter Office` desktop & mobile button.
4. **Career Fair Lobby Redesign:** Five distinct, recognizable pixel-art mini-offices with interactive entrance doors, role icons, readable signs, visible employer NPCs, wide collision-safe walkways, and streamlined 3-section Welcome Desk onboarding (`Explore`, `Interview`, `Discover`, `Start Exploring`).
5. **Career Information Screen:** Compact character-led layout with prominent portrait, short summary, 3–4 bullets, skill tags, and `Start Interview`, `View Roadmap`, `Back to Lobby`.
6. **Interview Room Redesign (Highest Priority) + A/B/C/Other Assisted Answers:**
   - Opposing large characters/portraits (Player left, Interviewer right) across an office desk with speaker highlight & unobscured office background.
   - Concise progress `Question X of 7`, honest mode pill (`Live AI`, `Demonstration`, `Fallback`), expandable Conversation History drawer.
   - Authored 3 realistic, non-leading workplace response choices (A, B, C) + `D. Write my own answer` for all 35 main questions and predefined follow-ups (free-text only for dynamic live AI follow-ups).
   - Keyboard shortcuts (`1`/`A`, `2`/`B`, `3`/`C`, `4`/`D` when input not focused), editable response preview before deliberate `Submit Answer`, backward-compatible `answerSource` provenance (`preset` / `preset_edited` / `custom`).
7. **Results Screen (Skills, Career Recommendations & Insufficient Evidence):** Three-section structure (`Your Skills`, `Careers to Explore`, `Next Steps`), 5 core skill cards with icons & expandable `View Evidence`, supporting skills shown separately, clean recommendation cards (`Why explore this role?`, `Try This Career`, `Keep My Original Role`), and constructive `More Practice Needed` screen.
8. **Trial Mission & Previews:** Visual status pills with icons + labels (`On Track`, `Delayed`, `Blocked`), large A/B/C action cards, concise post-choice trade-off panel, and clean `Mission Preview` ("This scenario is not yet playable.") for the other 4 roles.
9. **Technical Personalized Career Roadmaps:** Reusable 4-stage vertical progression timeline (Foundation -> Tools/Core -> Applied Practice -> Engineering/Operations Practice) with specific beginner-explained technologies, learning objectives, exercises, portfolio projects, entry-level roles, collapsible milestone details, and clear separation between demonstrated behavioral approaches and technical skills to learn.
10. **Career Journal & Settings:** Achievement cards with progress bars (`Careers Explored: X / 5`, `Career Explorer: X / 3`), grouped standard toggles (`Audio`, `Accessibility`, `Interview Mode`, `Progress`), expandable privacy explanation, and desktop (`1920×1080`, `1366×768`) + mobile (`390×844`, `360×800`) responsive verification.
