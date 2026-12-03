# CareerQuest — Development Progress

**Last Updated:** 2026-12-03 23:35 (+08:00)  
**Active Branch:** `dev/careerquest-v1`

## Stage Summary

| Stage | Name | Status | Verification Evidence |
|---|---|---|---|
| A | Environment & Baseline | **Completed & Verified** | Unity `6000.3.30f1` LTS + WebGL installed & licensed; all 4 reference PDFs audited; 5 versioned JSON content files validated |
| B | Visual Foundation | **Completed & Verified** | 45 original pixel-art PNGs + 9 WAV clips; all 7 scenes + 3 prefabs + 13 persistent Tilemap tiles built (`BuildAll` exit 0); 17 Unity screenshots verified against Group 2 mockups |
| C | Core Interaction Systems | **Completed & Verified** | Main Menu, Guest Session, Side-View Entrance, Top-Down 5-Booth Lobby + Welcome Desk, Role Info Modal, Touch D-Pad, Quick Booths, Modal Input Locking (`PlayMode` PASS) |
| D | Interview & AI Systems | **Completed & Verified** | FastAPI backend (`25/25 pytest` + live HTTP/CORS verified), `GeminiProvider`, `DemoProvider`, `InterviewFallbackService`, Unity `InterviewRoom` & `InterviewStateMachine` |
| E | Assessment & Career Matching | **Completed & Verified** | Deterministic rubric, `responseId` evidence linking, Scenario 1 match, insufficient-evidence guard (`EditMode` + `pytest` PASS + screenshots `08`, `15`) |
| F | Missions & Roadmaps | **Completed & Verified** | Playable IT Project Coordinator pilot task board + 4 honest previews + reusable personalized roadmap (`EditMode` + `PlayMode` PASS + screenshots `09`, `10`, `11`) |
| G | Progression & Polish | **Completed & Verified** | Deduplicated Exploration XP, 3 Badges + Toast, Career Journal, Settings & Privacy, opt-in versioned Local Save, cozy retro audio (`EditMode` PASS + screenshots `13`, `14`) |
| H | QA, Audits & WebGL Release | **Completed (with honestly disclosed host limits)** | 3 formal QA audit passes, 11 defects logged & fixed (`0` critical/high open), `39/39` automated tests passing, WebGL release built (`Builds/WebGL`, exit 0, `200 OK` + `application/wasm`), `QA_REPORT.md` complete |

## Final Test Results
- **Backend pytest:** `25 passed, 0 failed, 0 skipped` (3.10s)
- **Unity Edit Mode:** `10 passed, 0 failed, 0 skipped` (0.23s)
- **Unity Play Mode:** `4 passed, 0 failed, 0 skipped` (5.75s)
- **WebGL Build (`Builds/WebGL`):** Succeeded (`exit 0`, 43.3 MB uncompressed, served cleanly on `http://127.0.0.1:8080/`).
- **Remaining Manual Checks for Demo:** Open `http://127.0.0.1:8080/` in Chrome/Edge on laptop & a real phone to verify live browser FPS/touch input; optionally add `GEMINI_API_KEY` to `backend/.env` for a live Gemini smoke test.
