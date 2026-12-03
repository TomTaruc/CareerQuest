# CareerQuest

> **Try the role. Discover your path.**

An AI-powered 2D retro pixel-art career exploration game designed for Filipino senior high school and college students exploring IT and computing career paths. Built for **Group 2 — ITS120P/CM8** (*Taruc, Intal, Valena, Tomaro, Sanglay*).

## Screenshots (Actual Unity 6.3 LTS Renders)

| Side-View Office Entrance | Top-Down Career Fair Lobby |
|---|---|
| ![Office Entrance](docs/screenshots/02_office_entrance.png) | ![Top-Down Career Fair Lobby](docs/screenshots/04_topdown_career_lobby.png) |

| Practice Interview Room | Evidence-Based Skills & Matching |
|---|---|
| ![Interview Room](docs/screenshots/07_interview_room.png) | ![Results View](docs/screenshots/08_results_assessment_and_matching.png) |

| Playable Pilot Mission (Task Board) | Personalized Career Roadmap |
|---|---|
| ![Trial Mission](docs/screenshots/09_trial_mission_project_coordinator.png) | ![Career Roadmap](docs/screenshots/11_personalized_roadmap.png) |

## Features

- **Guest-First Experience:** Play immediately without registration, email, or school ID.
- **Side-View Office Entrance:** Walk up to CareerQuest HQ and step through the sliding glass doors.
- **Top-Down Career Fair Lobby:** Explore five distinct IT career booths — **Software Developer**, **Cybersecurity Analyst**, **Data Analyst**, **Cloud Support Associate**, and **IT Project Coordinator** — plus a central **Welcome Desk**. *(Network Support Specialist is reserved for a future expansion.)*
- **AI-Powered Practice Interviews:** Text-based 7-question situational interviews with bounded adaptive follow-ups (max 1/question, 2/interview), skip option, live Gemini API support (server-side only), deterministic Demonstration Mode, and automatic Fallback Mode.
- **Evidence-Based Skill Assessment:** Highlights Communication, Teamwork, Leadership, Problem-Solving, Basic Technical Reasoning, and supporting career tags linked directly to submitted `responseId`s — with zero employability percentages or invented quotes.
- **Explainable Career Matching:** Up to 3 supported recommendations with clear reasoning, insufficient-evidence safeguards, and separate `originalRoleId` vs. `selectedRoleId` tracking.
- **Career Trial Missions:** Fully playable **IT Project Coordinator** pilot mission (*Sprint Rescue: Two Delayed Tasks* interactive task board with 3 choices & trade-off feedback) plus 4 clearly labeled role-specific mission previews.
- **Personalized Career Roadmap & Progression:** Reusable career guide tailored to the chosen role and demonstrated skills, deduplicated Exploration XP, 3 milestone badges (`First Interview`, `Career Explorer`, `Problem Solver`), and a Career Journal.

## Technology Stack

- **Game Client:** Unity 6.3 LTS (`6000.3.30f1`), C#, Unity 2D Tilemap, Pixel Perfect Camera, Unity Input System, uGUI + TextMeshPro, Unity Test Framework, WebGL.
- **Backend:** Python 3.11+, FastAPI, Pydantic, HTTPX, pytest.
- **Content:** Shared versioned JSON (`Assets/CareerQuest/Resources/Content/`).

## Controls

| Action | Desktop / Laptop | Mobile / Touch |
|---|---|---|
| Move | `W A S D` or Arrow Keys | On-screen D-Pad |
| Interact / Talk / Enter | `E` (or `Enter` / `Space`) | Bottom action button, Tap Booth, or **Booths** quick menu |
| Close / Cancel | `Esc` or Close button | Close button |

## How to Launch & Test

### 1. Run the FastAPI Backend & Pytest Suite
```powershell
cd backend
python -m venv .venv
.\.venv\Scripts\pip install -r requirements.txt
.\.venv\Scripts\pytest -v
.\.venv\Scripts\uvicorn app.main:app --host 127.0.0.1 --port 8000
```

- **Demonstration Mode (default when `GEMINI_API_KEY` is blank):** Works fully locally with zero external API usage.
- **Live Gemini AI Mode:** Copy `.env.example` to `backend/.env` and set `GEMINI_API_KEY` (server-side only; never commit `.env`).

### 2. Run Unity Automated Tests & Build WebGL
```powershell
powershell -ExecutionPolicy Bypass -File scripts\run_unity_build_and_tests.ps1
```

Or open the repository folder in Unity `6000.3.30f1` LTS and run:
- `CareerQuest -> 1. Build Entire Project (Assets + Scenes + Build Settings)`
- `CareerQuest -> 2. Build WebGL Release`

### 3. Play the WebGL Build in Your Browser
```powershell
python scripts\serve_webgl.py 8080
```
Open `http://127.0.0.1:8080/` in Chrome, Edge, or Firefox.

## Documentation

- [DEVELOPMENT_PLAN.md](DEVELOPMENT_PLAN.md) • [PROGRESS.md](PROGRESS.md) • [ENVIRONMENT_REPORT.md](ENVIRONMENT_REPORT.md)
- [ARCHITECTURE.md](ARCHITECTURE.md) • [AI_INTEGRATION.md](AI_INTEGRATION.md) • [GAME_DESIGN.md](GAME_DESIGN.md)
- [REQUIREMENTS_TRACEABILITY.md](REQUIREMENTS_TRACEABILITY.md) • [TEST_PLAN.md](TEST_PLAN.md) • [QA_REPORT.md](QA_REPORT.md)
- [DEPLOYMENT.md](DEPLOYMENT.md) • [ASSET_LICENSES.md](ASSET_LICENSES.md) • [CHANGELOG.md](CHANGELOG.md)

## Known Limitations
- Formal SRS alignment is pending because `SRS - Group 2.pdf` was an unrelated sample SAMS document; provisional `CQ-FR-*` / `CQ-NFR-*` IDs are tracked in `REQUIREMENTS_TRACEABILITY.md`.
- Only the IT Project Coordinator trial mission is fully playable in v1.0; the other 4 roles are accurately labeled as Mission Previews without completion XP.
- Live Gemini API smoke testing requires placing a valid `GEMINI_API_KEY` in `backend/.env`; live Chrome DevTools automation & physical mobile hardware testing remain to be run manually on target devices.
