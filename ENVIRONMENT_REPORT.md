# CareerQuest — Environment Report

**Updated:** 2026-12-03  
**Workspace:** `c:\Users\motar\CareerQuest`  
**Git Branch:** `dev/careerquest-v1` (remote `origin`: `https://github.com/TomTaruc/CareerQuest.git`)

## 1. Host System

| Component | Detected Value |
|---|---|
| Operating System | Microsoft Windows 11 Home (64-bit) |
| CPU | AMD Ryzen 7 7730U with Radeon Graphics |
| RAM | 15.4 GB |
| GPU | AMD Radeon(TM) Graphics (integrated) |
| Disk Space (`C:\`) | ~210 GB free |
| Shell | Windows PowerShell 5.1 / PowerShell 7.7 |

## 2. Installed Tooling & Verified Modules

| Tool | Status | Version / Path |
|---|---|---|
| Git | Verified | `git version 2.52.0.windows.1` |
| Python | Verified | `Python 3.11.9` + `backend/.venv` (`fastapi`, `uvicorn`, `pydantic`, `httpx`, `pytest 8.4.2`) |
| Node.js / npm | Verified | Node `v24.12.0`, npm `11.6.2` |
| Unity Hub | Installed (MSIX) | `UnityTechnologies.UnityHub 4.0.2.65535` |
| Unity CLI | Verified | `1.3.0` (`%LOCALAPPDATA%\Unity\bin\unity.exe`) |
| Unity Editor | **Verified** | **`6000.3.30f1` LTS** (`C:\Users\motar\Unity\Editors\6000.3.30f1\Editor\Unity.exe`) |
| Unity Web Build Support | **Verified** | `C:\Users\motar\Unity\Editors\6000.3.30f1\Editor\Data\PlaybackEngines\WebGLSupport` |
| Unity License | **Active** | Unity Personal (`Assigned`, signed in via Unity CLI) |

## 3. Reference Documents Audited

All supplied reference PDFs were archived into `docs/references/` and inspected (text + rendered PNGs):
1. `CareerQuest_Gameplay_Plan.pdf` (9 pages) — Primary gameplay and visual authority (5 booths, 5 core features, 1 playable pilot mission + 4 previews).
2. `CareerQuest_Group2_Presentation.pdf` (5 pages) — Visual mockups for office entrance, lobby, and interview room.
3. `CareerQuest_Proposal.pdf` (4 pages) — Earlier 6-role concept superseded by the Gameplay Plan's 5-booth first-release scope.
4. `CareerQuest_SRS_Group2.pdf` (8 pages) — Confirmed unrelated sample SAMS SRS; provisional `CQ-FR-*` / `CQ-NFR-*` IDs used in `REQUIREMENTS_TRACEABILITY.md`.

## 4. Environment Limitations Disclosed

- **Chrome DevTools Automation:** Chrome remote debugging (`DevToolsActivePort`) is not enabled on the host, blocking automated Chrome browser attachment; WebGL build artifacts and HTTP/WASM/CORS headers were verified directly.
- **Physical Mobile Devices:** Not attached to this host; mobile portrait viewports (`390×844`) were rendered and visually verified inside Unity Play Mode.
- **Live Gemini API Key:** No runtime key is stored in the repository; live Gemini mode activates automatically when the user sets `GEMINI_API_KEY` in `backend/.env`.
