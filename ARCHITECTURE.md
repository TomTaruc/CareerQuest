# CareerQuest — System Architecture

## 1. High-Level Overview

CareerQuest consists of two cleanly decoupled runtimes sharing one versioned JSON content source of truth (`Assets/CareerQuest/Resources/Content/*.json`):

1. **Unity 6 LTS 2D Pixel-Art Client (`Assets/CareerQuest/`)**
   - Built-in 2D Renderer + `PixelPerfectCamera` (32 PPU, point-filtered uncompressed sprites) for fast, lightweight WebGL builds.
   - Seven connected scenes: `MainMenu`, `OfficeEntrance`, `CareerLobby`, `InterviewRoom`, `ResultsView`, `TrialMission`, `CareerRoadmap`.
   - Persistent `GuestSessionManager` (`DontDestroyOnLoad`) maintaining isolated guest-session state, `originalRoleId` vs `selectedRoleId`, progression/XP/badges, audio, and optional opt-in local saves.
   - Deterministic client-side `LocalAssessmentEngine` mirroring the backend rubric so offline / Demonstration / Fallback Mode supports a complete, honest end-to-end journey even without a running server.
2. **Python FastAPI AI Backend (`backend/`)**
   - Server-side secret management (`GEMINI_API_KEY` read strictly from environment / `backend/.env`; never sent to Unity or browser).
   - Provider-independent AI service (`AIProvider` -> `GeminiProvider`, `DemoProvider`, wrapped by `InterviewFallbackService`).
   - Deterministic `AssessmentService` + `CareerMatchingService` producing `responseId`-linked skill evidence and up to 3 explained career suggestions.
   - Guest-session ownership enforcement (`403`), request idempotency (`requestId`), sliding-window rate limiting (`429`), strict Pydantic validation (`422`), and safe non-transcript logging.

## 2. Data & Control Flow

```
MainMenu (Play as Guest / Continue)
   │
   ▼
OfficeEntrance (Side-View HQ: A/D, Arrows, Touch D-Pad -> [E] Enter Office)
   │
   ▼
CareerLobby (Top-Down 5 Booths + Welcome Desk: WASD/Arrows, Tap Booth, Quick Booths)
   │  └─ RoleInfoModal -> Apply for Practice Interview
   ▼
InterviewRoom (7 Main Questions, <=1 Follow-Up/Q, <=2 Total, Skip, Cancel)
   │  ├─ Online: UnityWebRequest -> FastAPI /api/v1/interviews/* -> Gemini or Demo/Fallback
   │  └─ Offline/Network Drop: Seamless Fallback Mode preserving all submitted answers
   ▼
ResultsView (Evidence-Based Skill Assessment + <=3 Explained Career Matches)
   │  ├─ Try This Career (updates selectedRoleId; keeps originalRoleId)
   │  ├─ Keep Exploring Original Role
   │  └─ Insufficient Evidence -> Retry / Explore Original / Return to Lobby
   ▼
TrialMission (Playable IT Project Coordinator Pilot Task Board OR 4 Labeled Previews)
   │
   ▼
CareerRoadmap (Single Reusable Template Personalized by selectedRoleId + Validated Skills)
   │
   └─ Return to CareerLobby (XP, Badges, Career Journal preserved across session)
```

## 3. Stable Identifiers

All cross-layer references use stable string IDs:
- **Careers:** `software_developer`, `cybersecurity_analyst`, `data_analyst`, `cloud_support_associate`, `it_project_coordinator`
- **Core Skills:** `communication`, `teamwork`, `leadership`, `problem_solving`, `technical_reasoning`
- **Supporting Tags:** `planning`, `risk_awareness`, `data_interpretation`, `user_focus`
- **Missions:** `mission_pc_delayed_tasks` (playable), `mission_sd_feature_bug`, `mission_cs_suspicious_login`, `mission_da_survey`, `mission_cl_outage` (previews)
- **Badges:** `first_interview`, `career_explorer`, `problem_solver`
