# CareerQuest — Development Plan

**Project:** CareerQuest — *Try the role. Discover your path.*  
**Scope Authority:** `docs/references/CareerQuest_Gameplay_Plan.pdf` (5 booths, 5 core features, 1 fully playable pilot mission + 4 role previews, guest-first, web-first Unity 2D pixel-art game + FastAPI AI backend).

## Implementation Stages & Acceptance Criteria

### Stage A — Environment & Baseline
- **Deliverables:** Repository branch (`dev/careerquest-v1`), `.gitignore`, `.env.example`, reference document audit, `ENVIRONMENT_REPORT.md`, `DEVELOPMENT_PLAN.md`, `REQUIREMENTS_TRACEABILITY.md`, `PROGRESS.md`, Unity 6 LTS (`6000.3.30f1` + WebGL) install, shared versioned JSON content schemas.
- **Acceptance Criteria:** All reference PDFs inspected; Unity 6 LTS + WebGL module available (or blocker documented); versioned JSON content for all 5 careers, question banks (7 main questions each), skill rubric, missions (1 playable + 4 previews), and roadmaps validated.

### Stage B — Visual Foundation (Highest Priority)
- **Deliverables:** Cohesive retro pixel-art spritesheets and tilesets (32×32 grid, point-filtered, consistent warm office palette `#142430`, `#087F78`, `#A8D6C8`, `#EAE2CF`, `#A8B7B7`, `#B88B61`, `#577F9C`, `#648F80`, `#91758D`), pixel-art UI frames, animated player & 5 distinct employer NPCs, side-view CareerQuest HQ entrance scene, top-down Career Fair Lobby matching the mockup layout (Software Developer top-left, Cybersecurity Analyst top-right, Welcome Desk center, Data Analyst bottom-left, Cloud Support Associate bottom-center, IT Project Coordinator bottom-right, Player Entrance bottom).
- **Acceptance Criteria:** Crisp pixel-art rendering with Pixel Perfect Camera; accurate top-down booth arrangement; smooth collisions with no clipping or traps; Unity screenshots verified directly against pages 1–2 of the Gameplay Plan and page 1 of the Group 2 presentation.

### Stage C — Core Interaction Systems
- **Deliverables:** Polished pixel-art Main Menu (Play as Guest, Continue when valid save exists, How to Play, Settings, Credits), `GuestSessionManager`, 4-directional movement (WASD/Arrows + touch D-pad + tap-to-approach/direct booth selector), Welcome Desk onboarding modal, Role Info screen for all 5 booths, Scene transitions with fade & spawn points, movement locking during modals/typing.
- **Acceptance Criteria:** Zero stuck movement on blur/modal close; all 5 booths accessible via walking and accessibility direct-select; every button works as advertised.

### Stage D — Interview & AI Systems
- **Deliverables:** Python FastAPI backend (`backend/`) with provider abstraction (`AIProvider`, `GeminiProvider`, `DemoProvider`, `InterviewFallbackService`), REST endpoints (`/api/v1/health`, `/careers`, `/interviews/start`, `/answer`, `/skip`, `/complete`, `/cancel`, `/result`), Pydantic schemas, rate limiting, idempotency keys, prompt-injection hardening, safe logging, and pytest suite; Unity Interview Room scene matching presentation p.1/p.4 (seated student & NPC across desk, role decorations, progress indicator `1/7`, free-text answer box, Skip button, safe Cancel, honest AI mode / Fallback banner).
- **Acceptance Criteria:** 7 main questions per role, max 1 follow-up per main question, max 2 adaptive follow-ups per interview (never inflating displayed total); full offline/demo fallback works seamlessly; backend pytest passes 100%.

### Stage E — Skill Assessment & Career Matching
- **Deliverables:** Evidence-based deterministic rubric covering Communication, Teamwork, Leadership, Problem-Solving, Basic Technical Reasoning + supporting career tags (`planning`, `risk_awareness`, `data_interpretation`, `user_focus`); response-ID linked `SkillEvidence` (no fabricated quotes, no employability percentages); transparent career matching engine returning up to 3 explained recommendations; separate `originalRoleId` and `selectedRoleId`; insufficient-evidence handling when answers are skipped or uninformative.
- **Acceptance Criteria:** Every highlighted skill cites an actual `responseId`; recommendations are deterministic, explainable, capped at 3, and respect insufficient evidence; player can choose *Try This Career*, *Keep Exploring My Original Role*, or *Return to Lobby*.

### Stage F — Missions & Personalized Roadmaps
- **Deliverables:** Reusable `TrialMission` framework; fully playable IT Project Coordinator pilot mission (2 delayed tasks on a pixel-art task board with team members, priorities, deadlines, dependencies, NPC dialogue, 3 meaningful choices, educational trade-off feedback, completion, retry, roadmap link); 4 honest role-specific Mission Previews (Software Developer, Cybersecurity Analyst, Data Analyst, Cloud Support Associate — clearly labeled preview, no false XP, direct path to roadmap); single reusable Personalized Career Roadmap view personalized by `selectedRoleId` and validated skill tags.
- **Acceptance Criteria:** Pilot mission plays end-to-end with keyboard and touch; previews never award completion XP; roadmap adapts immediately when switching from original to recommended role; Return to Lobby preserves state.

### Stage G — Progression, Audio & Polish
- **Deliverables:** Configurable Exploration XP (first booth visit +10, first interview +30, first playable mission +25, first roadmap +10) with strict anti-farming deduplication; Milestones/Badges (`First Interview`, `Career Explorer`, `Problem Solver`) with toast notification; Career Journal modal; original chiptune/lo-fi ambient music & SFX with volume/mute settings; optional opt-in versioned local save with corruption recovery and confirmed reset; responsive desktop & mobile layouts.
- **Acceptance Criteria:** No duplicate XP awards; guest sessions isolated; audio optional and cleanly mixed; all UI readable on desktop (`1920x1080`, `1366x768`, `1280x720`) and mobile viewports (`360x800`, `390x844`, `844x390`).

### Stage H — QA Audits, Automated Tests, Web Build & Documentation
- **Deliverables:** Unity Edit Mode & Play Mode tests, backend pytest suite, WebGL build with custom responsive HTML5 template, local HTTP server & browser smoke tests, 24+ visual QA screenshots, 3 formal audit passes, `QA_REPORT.md`, `ARCHITECTURE.md`, `AI_INTEGRATION.md`, `GAME_DESIGN.md`, `ASSET_LICENSES.md`, `TEST_PLAN.md`, `DEPLOYMENT.md`, `CHANGELOG.md`, `README.md`.
- **Acceptance Criteria:** Zero critical/high defects; all automated tests executed with real logs; WebGL build verified in browser; all acceptance criteria honestly reported.
