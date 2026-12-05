# CareerQuest (V1.1)

> **Try the role. Discover your path.**

An AI-powered 2D retro pixel-art career exploration game designed for Filipino senior high school and college students exploring IT and computing career paths. Built for **Group 2 — ITS120P/CM8** (*Taruc, Intal, Valena, Tomaro, Sanglay*).

## Screenshots (Actual Unity 6.3 LTS V1.1 Renders)

| Side-View Office Entrance | Top-Down Career Lobby (5 Mini-Offices) |
|---|---|
| ![Office Entrance](docs/screenshots/02_office_entrance.png) | ![Top-Down Career Fair Lobby](docs/screenshots/04_topdown_career_lobby.png) |

| Redesigned Face-to-Face Interview Room (A/B/C/D) | Evidence-Based Skills & Matching |
|---|---|
| ![Interview Room](docs/screenshots/07b_interview_room_option_selected.png) | ![Results View](docs/screenshots/08_results_assessment_and_matching.png) |

| Playable Pilot Mission (Sprint Rescue) | 4-Stage Technical Career Roadmap |
|---|---|
| ![Trial Mission](docs/screenshots/09_trial_mission_project_coordinator.png) | ![Career Roadmap](docs/screenshots/11_personalized_roadmap.png) |

> Full 21-page presentation showcase covering all 23 desktop (`1920×1080`, `1366×768`, `1280×720`) and mobile (`390×844`, `360×800`) screenshots: [docs/CareerQuest_Screenshots_Showcase.pdf](docs/CareerQuest_Screenshots_Showcase.pdf).

## Key Features (V1.1)

- **Guest-First Experience:** Play immediately without registration, email, or school ID.
- **Reframed Side-View Office Entrance:** Walk up to CareerQuest HQ and step through the sliding glass doors into the lobby.
- **Top-Down Career Lobby with 5 Mini-Offices & Doors:** Explore five themed IT career rooms — **Software Developer**, **Cybersecurity Analyst**, **Data Analyst**, **Cloud Support Associate**, and **IT Project Coordinator** — each with a role icon, decorative workstation/equipment, employer NPC, interactive swinging door, and central **Welcome Desk**.
- **Face-to-Face AI Practice Interviews (A/B/C/Other + Custom):** Opposing student & employer NPC portraits with active-speaker highlights, expandable conversation history, 7 situational questions per role, bounded follow-ups (max 1/question, 2/interview), editable A/B/C suggested approaches plus Option D custom input (with `preset`/`preset_edited`/`custom` provenance), keyboard shortcuts (`1/A..4/D`), Live AI (Gemini, server-side only), Demonstration Mode, and locked Fallback Mode.
- **Evidence-Based Skill Assessment:** Negation-aware deterministic rubric highlighting Communication, Teamwork, Leadership, Problem-Solving, Basic Technical Reasoning, and supporting tags with collapsible `[+] View Evidence` drawers and an encouraging `More Practice Needed` card when evidence is sparse — zero employability percentages or invented quotes.
- **Explainable Career Matching:** Up to 3 deterministic career recommendations with clear reasoning and separate `originalRoleId` vs. `selectedRoleId` tracking (`Keep My Original Role`).
- **Career Trial Missions:** Fully playable **IT Project Coordinator** pilot mission (*Sprint Rescue: Two Delayed Tasks* with color+icon status pills, 3 choices, trade-offs & replay) plus 4 accurately labeled role-specific **Mission Previews** (`"This scenario is not yet playable."`).
- **4-Stage Technical Career Roadmaps & Graphical Journal:** Vertical collapsible milestone timelines covering concrete tools, learning goals, and hands-on practice exercises; deduplicated Exploration XP, 3 graphical milestone badges (`First Interview`, `Career Explorer`, `Problem Solver`), grouped Settings toggles, and opt-in local saving.

## Technology Stack

- **Game Client:** Unity 6.3 LTS (`6000.3.30f1`), C#, Unity 2D Tilemap, Unity Input System, uGUI + TextMeshPro, Unity Test Framework, WebGL.
- **Backend:** Python 3.11+, FastAPI, Pydantic, HTTPX, pytest.
- **Content:** Shared versioned JSON (`Assets/CareerQuest/Resources/Content/`, V1.1 `schemaVersion: 2`).

## Controls

| Action | Desktop / Laptop | Mobile / Touch |
|---|---|---|
| Move | `W A S D` or Arrow Keys | On-screen D-Pad |
| Enter Door / Talk | `E` (or `Enter` / `Space`) | Bottom action button, Tap Office, or **Offices** quick menu |
| Pick Interview Option | `1–4` or `A–D` (when input unfocused) | Tap Option A / B / C / D |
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

- [DEVELOPMENT_PLAN.md](DEVELOPMENT_PLAN.md) • [docs/V1_1_IMPROVEMENT_PLAN.md](docs/V1_1_IMPROVEMENT_PLAN.md) • [PROGRESS.md](PROGRESS.md)
- [ARCHITECTURE.md](ARCHITECTURE.md) • [AI_INTEGRATION.md](AI_INTEGRATION.md) • [GAME_DESIGN.md](GAME_DESIGN.md)
- [REQUIREMENTS_TRACEABILITY.md](REQUIREMENTS_TRACEABILITY.md) • [TEST_PLAN.md](TEST_PLAN.md) • [QA_REPORT.md](QA_REPORT.md)
- [DEPLOYMENT.md](DEPLOYMENT.md) • [ASSET_LICENSES.md](ASSET_LICENSES.md) • [CHANGELOG.md](CHANGELOG.md)

## Known Limitations
- Only the IT Project Coordinator trial mission is fully playable; the remaining 4 roles are accurately labeled as Mission Previews without completion XP.
- Live Gemini API smoke testing requires placing a valid `GEMINI_API_KEY` in `backend/.env`.
- Live Chrome DevTools WebGL automation and physical mobile hardware testing remain to be run manually on target devices (see `QA_REPORT.md`).
