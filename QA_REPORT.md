# CareerQuest — Software Quality Assurance & Audit Report

**Audit Date:** 2026-12-03  
**Project Version:** `1.0.0-dev` (Branch `dev/careerquest-v1`)  
**Unity Editor Version:** `6000.3.30f1` (Unity 6.3 LTS, x86_64, WebGL Build Support installed)  
**Backend Runtime:** Python `3.11.9` + FastAPI + Uvicorn + Pydantic + HTTPX + pytest `8.4.2`

---

## 1. Executive Summary & Audit Passes

Three formal QA audit passes were conducted across the implemented Unity 6 LTS client, FastAPI backend, visual pixel-art assets, scenes, automated test suites, and WebGL release output:

- **Audit 1 — Implementation Completeness & Build Integrity:** Verified all 5 approved career booths (Software Developer, Cybersecurity Analyst, Data Analyst, Cloud Support Associate, IT Project Coordinator), 7 scenes, 5 core features, shared versioned JSON content, pixel-art assets, audio, backend endpoints, and WebGL template. Found and fixed 3 build/asset defects (`D-001`..`D-003`) prior to scene verification.
- **Audit 2 — Functional, Integration & Visual Quality Assurance:** Executed backend `pytest` (25/25), Unity Edit Mode tests (10/10), Unity Play Mode tests (4/4), live FastAPI HTTP + CORS integration test, and inspected 17 actual rendered Unity screenshots across desktop (`1280×720`) and mobile portrait (`390×844`) viewports directly against the Group 2 concept mockups. Found and fixed 7 visual/layout/testability defects (`V-001`..`V-007`, `D-004`).
- **Audit 3 — Independent Release Review & Final Regression:** Reviewed from the perspectives of a first-time Filipino student, mobile player, professor evaluator, Unity maintainer, and QA tester. Verified zero critical or high-severity defects remain open, ran the complete regression test suite (`39 / 39` passed, 0 failed, 0 skipped), verified WebGL build generation (`Builds/WebGL`, exit code 0) and HTTP/WASM MIME serving (`200 OK`, `application/wasm`).

---

## 2. Automated Test Execution Summary

| Test Suite | Runner / Command | Total | Passed | Failed | Skipped | Duration | Result |
|---|---|---:|---:|---:|---:|---:|---|
| Backend API, AI, Rubric & Security | `backend\.venv\Scripts\pytest -v` | 25 | 25 | 0 | 0 | 3.10s | **PASSED** |
| Unity Edit Mode Unit Suite | `Unity.exe -batchmode -runTests -testPlatform EditMode` | 10 | 10 | 0 | 0 | 0.23s | **PASSED** |
| Unity Play Mode Gameplay & Visual Suite | `Unity.exe -batchmode -runTests -testPlatform PlayMode` | 4 | 4 | 0 | 0 | 5.75s | **PASSED** |
| **Total Automated Tests** | | **39** | **39** | **0** | **0** | **9.08s** | **100% PASS** |

### Live Integration Verification (Actual Execution Evidence)
- `GET http://127.0.0.1:8000/api/v1/health` -> `200 OK` (`status=ok`, `activeProvider=demo`, `geminiConfigured=False`, `careersLoaded=5`).
- `OPTIONS http://127.0.0.1:8000/api/v1/interviews/start` (`Origin: http://127.0.0.1:8080`) -> `200 OK`, `Access-Control-Allow-Origin: http://127.0.0.1:8080`.
- Live Scenario 1 full HTTP interview (`POST /start` + 9 turns covering 7 main questions + 2 follow-ups) -> `completed`, `insufficientEvidence=False`, recommendations `software_developer, it_project_coordinator, cloud_support_associate`.
- Local WebGL HTTP server (`python scripts/serve_webgl.py 8080`) -> verified `200 OK` for `index.html`, `TemplateData/style.css`, `Build/WebGL.loader.js`, `Build/WebGL.framework.js`, and `Build/WebGL.wasm` (`Content-Type: application/wasm`, 35,218,042 bytes).

---

## 3. Defect Register (All Resolved Defects)

| Defect ID | Affected Feature | Severity | Root Cause | Implemented Fix | Regression Test / Evidence | Final Status |
|---|---|---|---|---|---|---|
| D-001 | Lobby Tilemap persistence | High | In-memory `ScriptableObject.CreateInstance<Tile>()` instances would not persist across scene reloads | Persisted all 13 `LobbyTile_00..12.asset` tiles to disk under `Assets/CareerQuest/Art/Tilesets/Tiles/` | `BuildAll` + `CareerLobby` PlayMode test & screenshot `04_topdown_career_lobby.png` | **Verified Fixed** |
| D-002 | TMP Font Rendering | High | `AssetDatabase.ImportPackage` ran asynchronously during batchmode, and unquoted spaces split `-importPackage` path | Copied `TMP Essential Resources.unitypackage` to space-free temp path and ran synchronous `-importPackage` | `Assets/TextMesh Pro/Resources/TMP Settings.asset` exists; crisp TMP text in all 17 screenshots | **Verified Fixed** |
| D-003 | Sliced Sprite Tiling Warning | Medium | `white_pixel.png` and sliced UI panels lacked `SpriteMeshType.FullRect` | Applied `SpriteMeshType.FullRect` in `ConfigureAllArtImporters` and `GetWhitePixelSprite` | `build_all_4.log` exit 0 with zero Sprite Tiling warnings | **Verified Fixed** |
| D-004 | Batchmode PlayMode Screenshot Hang | Medium | `WaitForEndOfFrame()` never ticks in headless Unity `-batchmode` | Replaced with `Camera.Render()` into `RenderTexture` with temporary `ScreenSpaceCamera` canvas pass | `playmode_final.xml`: 4/4 passed in 5.75s, 17 PNGs written | **Verified Fixed** |
| V-001 | OfficeEntrance & CareerLobby Framing | High | `PixelPerfectCamera` with `upscaleRT = true` forced 2× integer letterboxing (`960×540` inside `1280×720`) | Switched `PixelPerfectCamera` to `upscaleRT = false, pixelSnapping = true` and tuned ortho framing | Visual QA Pass 2: `02_office_entrance.png` and `04_topdown_career_lobby.png` fill 16:9 cleanly | **Verified Fixed** |
| V-002 | Lobby Side Walls & Entrance Mat | High | Top-wall horizontal tile reused vertically created striped side walls; player spawn overlapped entrance label | Replaced outer border with solid dark-navy frame and adjusted entrance mat & spawn inside lobby `(0, -3.25)` | Visual QA Pass 2: `04_topdown_career_lobby.png` | **Verified Fixed** |
| V-003 | Oversized NPC Portraits in Headers | High | `LayoutElement` omitted `preferredWidth/Height` and `flexibleWidth/Height = 0` inside `HorizontalLayoutGroup` | Locked portraits to crisp `56×56` / `46×46` / `54×54` in `ModalControllers`, `InterviewRoomController`, `TrialMissionController` | Visual QA Pass 2: `06`, `07`, `09`, `10` | **Verified Fixed** |
| V-004 | Interview Room Character Dimming | Medium | `LowerTint` stretched to `72%` viewport height, darkening seated pixel-art student & NPC | Reduced `LowerTint` to `52%` height and increased `RoomVisualWindow` height | Visual QA Pass 2: `07_interview_room.png` | **Verified Fixed** |
| V-005 | Mobile Portrait Lobby Framing | Medium | Static desktop camera clipped side booths on `390×844` portrait screens | Added `ResponsiveLobbyCamera.cs` (static full view on desktop, bounded player-follow on narrow viewports) + Quick Booths drawer | Visual QA Pass 2: `12_mobile_lobby_390x844.png` | **Verified Fixed** |
| V-006 | Touch D-Pad Overlap on Bottom-Left Plant | Low | 168×168 D-Pad overlapped bottom-left potted plant | Compacted D-Pad to `138×138` cleanly tucked in bottom-left margin | Visual QA Pass 2: `04_topdown_career_lobby.png` | **Verified Fixed** |
| V-007 | Mobile Interview Header Wrapping | Low | Middle NPC/company text wrapped vertically out of 64px header on `390×844` width | Enabled `NoWrap` + `TextOverflowModes.Ellipsis` and reduced badge `minWidth` | Visual QA Pass 3: `16_mobile_interview_390x844.png` | **Verified Fixed** |

**Unresolved Critical / High Defects:** `0`

---

## 4. Quality Attribute Audit (Section 30)

- **A. Functional Suitability:** Implemented and verified across all 5 booths, 7 scenes, 5 core features, guest mode, XP/badges/journal, and opt-in local save.
- **B. Reliability:** Verified empty/whitespace/oversized validation, idempotent `requestId` replay, stale `questionId` rejection (`409`), rate limit (`429`), corrupt save recovery, and all 9 mocked AI failure fallback paths.
- **C. Usability:** First-time Welcome Desk guide, contextual HUD objectives, `[E]` prompts, tap-on-booth support, Quick Booths accessibility menu, clear disclaimers, and readable pixel-framed UI verified via rendered screenshots.
- **D. Performance & Build Footprint:**
  - WebGL build (`Builds/WebGL`, uncompressed for zero-config static HTTP hosting): **43.3 MB total** (`WebGL.wasm` 33.6 MB, `WebGL.data` 7.3 MB, `WebGL.framework.js` 427 KB, `WebGL.loader.js` 25 KB).
  - Unity Play Mode test memory reported in Unity log: ~105.4 MB steady Editor Play Mode footprint with clean scene transitions (`~19.6 ms` scene load).
  - Live browser FPS profiling in Chrome/physical mobile devices: **Not verified** (see Limitations below).
- **E. Compatibility:** Verified Unity `6000.3.30f1` (Windows x64) Editor, EditMode/PlayMode, WebGL build output, Python 3.11 FastAPI backend, and rendered `1280×720` + `390×844` Unity viewports. Physical mobile browser testing and live Chrome interactive DevTools execution remain unverified on this host.
- **F. Security & Privacy:** Verified `GEMINI_API_KEY` is server-only (`x-goog-api-key` header, never in URLs or client code), zero secrets committed (`.env` gitignored), guest session isolation (`403`), CORS restricted to configured origins, security response headers (`nosniff`, `DENY`, `no-referrer`), prompt-injection delimiters + HTML stripping, TMP `richText = false` on user text, and non-transcript server logging.
- **G. Maintainability:** Clean modular C# assemblies (`CareerQuest.Runtime`, `CareerQuest.Editor`, `CareerQuest.Tests.*`), shared versioned JSON content, thin decoupled FastAPI services, and reproducible build/test scripts.
- **H. Portability & Deployment:** Verified reproducible `scripts/run_unity_build_and_tests.ps1`, `scripts/run_backend.ps1`, `scripts/serve_webgl.py`, and custom responsive `Assets/WebGLTemplates/CareerQuest/`.

---

## 5. Honestly Disclosed Limitations & Unverified Items

1. **Automated Chrome DevTools WebGL Browser Run (Blocked on Host Setting):** The Chrome browser automation subagent could not attach because Chrome remote debugging (`DevToolsActivePort`) is not enabled on this Windows host. HTTP serving (`200 OK`, `application/wasm` MIME type) and CORS preflight (`200 OK`) were verified directly; manual verification in Chrome/Edge at `http://127.0.0.1:8080/` is recommended during final group demo rehearsal.
2. **Physical Mobile Device Testing (Unverified):** Mobile layouts (`390×844`) were rendered and visually inspected inside Unity, not on physical Android/iOS browser hardware.
3. **Live Gemini API Smoke Test (Unverified — No Key Supplied Yet):** `GeminiProvider` was thoroughly verified against mocked Gemini REST payloads (valid JSON, headers, prompt injection, timeouts, rate limits, malformed JSON, safety blocks). A live quota-consuming smoke test requires placing a valid `GEMINI_API_KEY` in `backend/.env`.
4. **Formal SRS Alignment (Pending):** `SRS - Group 2.pdf` supplied in Downloads was an unrelated sample SAMS document. Provisional requirement IDs (`CQ-FR-*`, `CQ-NFR-*`) are mapped in `REQUIREMENTS_TRACEABILITY.md`.
5. **Pilot Mission Scope:** Per the Gameplay Plan, IT Project Coordinator is fully playable; the remaining 4 roles are accurately labeled as Mission Previews without completion XP.
