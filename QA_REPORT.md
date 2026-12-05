# CareerQuest — Software Quality Assurance & Audit Report (V1.1)

**Audit Date:** 2026-12-05  
**Project Version:** `1.1.0` (Branch `dev/careerquest-v1.1`, branched from `dev/careerquest-v1`)  
**Unity Editor Version:** `6000.3.30f1` (Unity 6.3 LTS, x86_64, WebGL Build Support installed)  
**Backend Runtime:** Python `3.11.9` + FastAPI + Uvicorn + Pydantic + HTTPX + pytest `8.4.2`

---

## 1. Executive Summary

CareerQuest V1.1 builds on the completed V1.0 release with a comprehensive UI/UX, gameplay presentation, accessibility, content, and SRS-compliance refinement pass:

1. **Formal SRS Reconciliation (`docs/references/CareerQuest_SRS_Final.pdf`):** Reconciled `REQUIREMENTS_TRACEABILITY.md` against the official 30-page final SRS (`FR-01`..`FR-25`, `NFR-01`..`NFR-09`, `AC-01`..`AC-34`, `OI-01`..`OI-06`) and resolved `OI-01`..`OI-05` with dedicated regression tests.
2. **Unified Design System & 21 New Pixel-Art Assets:** Consolidated spacing, typography, touch heights, and reusable primitives in `PixelUITheme.cs`; generated interactive office doors, 5 role wall displays, 5 role icons, 6 skill icons, and 6 large 96×96 opposing conversation portraits (`scripts/generate_assets_v1_1.py`).
3. **Complete Gameplay Presentation Upgrade:** Bright Main Menu, reframed `OfficeEntrance`, 5 themed Career Mini-Offices with swinging doors, 3-step Welcome Guide, character-led Role Info screen, face-to-face opposing-portrait Interview Room with editable A/B/C/Other assisted answer choices (`answerSource` provenance), collapsible Skill Evidence & top `More Practice Needed` card, icon+label Mission status pills, 4-stage collapsible Technical Roadmaps, graphical Career Journal progress bars, and grouped Settings toggles.
4. **Full Automated Regression & Visual Audit:** Expanded automated verification from `39/39` (V1.0) to **`50/50` passing tests**, visually audited all **23 rendered screenshots** across 5 desktop & mobile resolutions (`1920×1080`, `1366×768`, `1280×720`, `390×844`, `360×800`), caught and fixed **7 V1.1 visual/layout defects**, rebuilt the V1.1 WebGL bundle (`Builds/WebGL`, exit code `0`), and regenerated the 21-page `docs/CareerQuest_Screenshots_Showcase.pdf`.

---

## 2. Automated Test Execution Summary (V1.1 Final Run)

| Test Suite | Runner / Command | Total | Passed | Failed | Skipped | Result |
|---|---|---:|---:|---:|---:|---|
| Backend API, AI, Rubric, SRS `OI-01..05` & Content V1.1 | `backend\.venv\Scripts\pytest -v` | 31 | 31 | 0 | 0 | **PASSED** (3.75s) |
| Unity Edit Mode Unit Suite (incl. 35×3 options, 5×4 roadmaps, C# `OI-04` negation) | `Unity.exe -batchmode -nographics -runTests -testPlatform EditMode` | 13 | 13 | 0 | 0 | **PASSED** (`exit 0`) |
| Unity Play Mode Gameplay, 5-Office Doors, A/B/C Selection & 23 Multi-Viewport Captures | `Unity.exe -batchmode -runTests -testPlatform PlayMode` | 6 | 6 | 0 | 0 | **PASSED** (`exit 0`) |
| **Total Automated Tests** | | **50** | **50** | **0** | **0** | **100% PASS** |

### Live Integration Verification (V1.1 Actual Execution Evidence)
- `GET http://127.0.0.1:8000/api/v1/health` -> `200 OK` (`activeProvider=demo`, `geminiConfigured=False`, `careersLoaded=5`).
- `OPTIONS http://127.0.0.1:8000/api/v1/interviews/start` (`Origin: http://127.0.0.1:8080`) -> `200 OK`, `Access-Control-Allow-Origin: http://127.0.0.1:8080`.
- `POST /api/v1/interviews/start` -> `200 OK` (`demo`, `sd_q1`).
- `POST /api/v1/interviews/{id}/answer` with `answerSource: "preset"` -> `200 OK` (`in_progress`, `demo`).
- Local V1.1 WebGL HTTP server (`python scripts/serve_webgl.py 8080`) -> `index.html` (`200 OK`, 3,450 bytes) and `Build/WebGL.wasm` (`200 OK`, `Content-Type: application/wasm`, 35,261,289 bytes).

---

## 3. V1.1 Defect Register (All Resolved)

### SRS Open Issues & Implementation Defects Resolved in V1.1
| ID | Area | Fix | Verification | Status |
|---|---|---|---|---|
| **OI-01** | Premature `/complete` (`FR-14`) | Reject `status == "in_progress"` with HTTP `409 Conflict`; keep completed `/complete` idempotent | `test_oi01_premature_complete_is_rejected_and_completed_complete_is_idempotent` | **Verified Fixed** |
| **OI-02** | In-memory session TTL & cancel cleanup (`NFR-04`) | Added 30-minute (`1800s`) inactivity expiry (`purge_expired_sessions`) and cache wipe on cancel | `test_oi02_session_and_caches_expire_after_30_minutes_inactivity` | **Verified Fixed** |
| **OI-03** | Fallback consistency (`FR-08`, `NFR-05`) | Locked `locked_to_fallback = True` on Live AI failure with clean student notice `"Live AI is unavailable. Continue in practice mode."` | `test_oi03_fallback_locks_subsequent_turns_so_provider_matches_displayed_mode` | **Verified Fixed** |
| **OI-04** | Negated keyword false positives (`NFR-06`) | Clause-level negation polarity tracking (resetting on contrast cues like `but`/`instead`) in Python & C# | `test_oi04_negated_keywords_*` + `V1_1_Assessment_OI04_*` | **Verified Fixed** |
| **OI-05** | Gemini strict JSON types (`NFR-08`) | Strict `isinstance` checks on `acknowledgement`, `shouldFollowUp`, `followUpQuestion` | `test_oi05_gemini_strict_type_validation_rejects_bad_types` | **Verified Fixed** |

### Visual & Layout Defects Caught & Fixed During V1.1 Screenshot Audit
| Defect ID | Screen(s) | Issue Observed in Initial V1.1 Capture | Implemented Fix | Re-Verified Screenshot(s) |
|---|---|---|---|---|
| **V11-01** | `OfficeEntrance` (`02`, `03`) | `orthoSize = 3.65f` cropped the top half of `"CAREERQUEST HQ"` behind the HUD bar | Adjusted camera to `orthoSize = 4.25f`, `y = 0.25f` | `02_office_entrance.png`, `03_enter_office_interaction.png` |
| **V11-02** | `CareerLobby` (`04`, `04b`, `12`, `19`) | Bottom-row office doors overlapped `DATA ANALYTICS`, `CLOUD`, and `PROJECT MGMT` header text | Positioned bottom-row doors on the top-right walkway wall and shifted bottom-row sign labels left (`-0.18f`) | `04_topdown_career_lobby.png`, `04b_lobby_office_door_focused.png`, `19_desktop_lobby_1920x1080.png` |
| **V11-03** | `InterviewRoom` (`07`, `07b`, `20`) | Tall center question panel pushed Options C & D below the desktop scroll fold | Set explicit compact stage height (`168f`, `flexibleHeight = 0`) & `42f` desktop option cards so all 4 options A/B/C/D fit cleanly above the fold | `07_interview_room.png`, `07b_interview_room_option_selected.png`, `20_desktop_interview_1366x768.png` |
| **V11-04** | `InterviewRoom` mobile (`16`) | `"Demonstration"` and `"Leave"` wrapped mid-word in narrow 390px header | Widened compact pill/button min widths (`112f`/`92f`/`76f`) and set `NoWrap` | `16_mobile_interview_390x844.png` |
| **V11-05** | `MainMenu` (`01`, `18`) | Extra bottom whitespace when `Continue` hidden; portrait `360×800` stretched HQ backdrop sun | Dynamic card height (`446f` vs `500f`) and `AspectRatioFitter` (`EnvelopeParent`, `16:9`) on backdrop | `01_main_menu.png`, `18_mobile_main_menu_360x800.png` |
| **V11-06** | `ResultsView` (`15`) | `More Practice Needed` card appeared below 5 empty skill rows when evidence was insufficient | Surfaced `More Practice Needed` card + `Retry Interview` CTA at the top of the scroll view | `15_results_insufficient_evidence.png` |
| **V11-07** | `WelcomeModal` (`05`) & Mobile Roadmap (`17`) | Controls text said `"Booths Menu"` instead of `"Offices Menu"`; mobile `"View Role Challenge"` wrapped tightly | Synced wording to `"Offices Menu"` and widened mobile button (`178f`) | `05_welcome_desk_modal.png`, `17_mobile_roadmap_390x844.png` |

**Unresolved Critical / High Defects:** `0`

---

## 4. V1.1 WebGL Build Footprint (`Builds/WebGL`)

- **Build Result:** `SUCCEEDED` (`exit code 0`, build time `07m 38s`)
- **Total Uncompressed Size:** **43.4 MB** (`43,408,526 bytes`)
  - `WebGL.wasm`: 35,261,289 bytes (33.6 MB)
  - `WebGL.data`: 7,676,768 bytes (7.3 MB)
  - `WebGL.framework.js`: 438,025 bytes (428 KB)
  - `WebGL.loader.js`: 25,779 bytes (25 KB)

---

## 5. Verification Status & Honestly Disclosed Limitations

| Capability | Status | Notes |
|---|---|---|
| Unity V1.1 Build, Scenes, Prefabs & Asset Catalog | **Implemented and verified** | `BuildAll` exit 0, zero compiler errors |
| Backend API, SRS `OI-01..05`, Assessment & Content V1.1 | **Implemented and verified** | `31/31` `pytest` + live FastAPI HTTP/CORS checks |
| Unity EditMode & PlayMode Gameplay/UI/Door/Option Suites | **Implemented and verified** | `13/13` EditMode + `6/6` PlayMode PASS |
| Visual UI/UX Audit (Desktop & Mobile Resolutions) | **Implemented and verified** | 23 screenshots inspected across `1920×1080`, `1366×768`, `1280×720`, `390×844`, `360×800`; V1.0 baseline archived in `docs/screenshots_v1_0_baseline/` |
| WebGL Release Compilation & Static WASM Serving | **Implemented and verified** | `Builds/WebGL` exit 0 + `200 OK` / `application/wasm` verified |
| Live Interactive Chrome DevTools WebGL Browser Run | **Not verified on this host** | Host Chrome remote debugging (`DevToolsActivePort`) is disabled; open `http://127.0.0.1:8080/` manually in Chrome/Edge to verify live browser FPS & pointer/keyboard feel |
| Physical Mobile Phone Hardware Browser Testing | **Not verified** | Portrait `390×844` & `360×800` verified via Unity RenderTexture captures only; test on real Android/iOS browsers before live class presentation |
| Live Gemini API Key Smoke Test (`OI-06`) | **Pending user API key** | All Gemini HTTP/JSON/error paths verified with mocks; add `GEMINI_API_KEY` to `backend/.env` for live quota smoke check |
