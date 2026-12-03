# Changelog — CareerQuest

## [1.0.0-dev] — 2026-12-03
### Added
- **Baseline & Content:** Audited all Group 2 reference documents; created shared versioned JSON content (`careers.json`, `interviews.json`, `rubric.json`, `missions.json`, `roadmaps.json`) covering all 5 approved IT career booths and 7 questions per role.
- **FastAPI Backend (`backend/`):** Provider-independent AI architecture (`GeminiProvider`, `DemoProvider`, `InterviewFallbackService`), deterministic evidence-based `AssessmentService`, session isolation, idempotency, rate limiting, prompt-injection defense, safe logging, and 25 passing `pytest` tests.
- **Pixel-Art Visuals & Audio:** Generated 45 original 32×32-grid retro pixel-art PNG assets (side-view HQ, top-down lobby tileset, 5 role desks, cozy office props, 4-direction animated player, 6 animated NPCs + portraits, interview room, 9-slice UI panels/buttons, badges) and 9 original retro WAV audio clips.
- **Unity 6 LTS Client (`Assets/CareerQuest/`):** Complete modular C# runtime covering `GuestSessionManager`, `LocalSaveService`, `ProgressionService`, `LocalAssessmentEngine`, `InterviewStateMachine`, `BackendApiClient`, `MissionService`, `RoadmapBuilder`, `PlayerInputRouter`, side-view & top-down controllers, `InteractionController`, pixel-art UI theme & modals, all 7 scene controllers, automated Editor project/scene/WebGL builder, custom responsive WebGL template, and Edit Mode + Play Mode test suites.
