# CareerQuest — Environment Report

**Generated:** 2026-12-03  
**Workspace:** `c:\Users\motar\CareerQuest`  
**Git Branch:** `dev/careerquest-v1` (remote `origin`: `https://github.com/TomTaruc/CareerQuest.git`, empty on initial audit)

## 1. Host System

| Component | Detected Value |
|---|---|
| Operating System | Microsoft Windows 11 Home (64-bit) |
| CPU | AMD Ryzen 7 7730U with Radeon Graphics |
| RAM | 15.4 GB |
| GPU | AMD Radeon(TM) Graphics (integrated) |
| Disk Space (`C:\`) | 218.3 GB free / 734.1 GB used |
| Shell | Windows PowerShell 5.1 |

## 2. Installed Tooling

| Tool | Status | Version / Path |
|---|---|---|
| Git | Installed | `git version 2.52.0.windows.1` |
| Python | Installed | `Python 3.11.9` (`pymupdf`, `pypdf` verified) |
| Node.js / npm | Installed | Node `v24.12.0`, npm `11.6.2` |
| Winget | Installed | `v1.29.380` |
| Unity Hub | Installed (MSIX) | `UnityTechnologies.UnityHub 4.0.2.65535` |
| Unity CLI | Installed | `1.3.0` (`%LOCALAPPDATA%\Unity\bin\unity.exe`) |
| Unity Editor | Installing (`6000.3.30f1` LTS + `webgl`) | Target path: `C:\Users\motar\Unity\Editors` (unelevated user install) |
| Unity License | Pending user sign-in | Requires user authentication (`unity auth login`) and Personal license activation (`unity license activate --personal --accept-eula`) |

## 3. Reference Documents Audited

All supplied reference PDFs were copied into `docs/references/` and inspected (both text and rendered pages):

1. `CareerQuest_Gameplay_Plan.pdf` (from `CareerQuest_Gameplay_Plan_FRESH_COPY (1) (1).pdf`, 9 pages) — **Primary gameplay and visual authority.** Specifies side-view opening scene, 5-booth top-down career lobby, 5 core features, 6–8 question interviews, pilot playable mission + 4 mission outlines, personalized roadmap, XP/badges/journal.
2. `CareerQuest_Group2_Presentation.pdf` (from `CareerQuest++Group+2+.pdf`, 5 pages) — Confirms visual mockups (side-view intro, top-down lobby, interview room with seated student & employer NPC, chat + strength pill).
3. `CareerQuest_Proposal.pdf` (from `CareerQuest (2).pdf`, 4 pages) — Earlier concept mentioning 6 IT roles; superseded by the Gameplay Plan's 5-booth first-release scope (Network Support Specialist deferred).
4. `CareerQuest_SRS_Group2.pdf` (from `SRS - Group 2.pdf`, 8 pages) — **Note:** This file is a sample academic SRS for an unrelated "Student Attendance Monitoring System (SAMS)" by Group 1. Confirmed with the user that no formal CareerQuest SRS exists yet; provisional requirement IDs (`CQ-FR-*`, `CQ-NFR-*`) derived from the Gameplay Plan are tracked in `REQUIREMENTS_TRACEABILITY.md`.

## 4. Environment Constraints & Blockers

- **Admin elevation (UAC):** Non-interactive UAC elevation is blocked in the agent terminal, so Unity 6.3 LTS is installed unelevated under `C:\Users\motar\Unity\Editors`.
- **Unity Sign-In / License:** The user must sign in to their Unity account and activate a free Personal license before running the Unity Editor / batch-mode builds / Unity Test Framework.
- **Live Gemini API Key:** Not pre-configured in environment. Backend supports live Gemini via `backend/.env` (`GEMINI_API_KEY`) and deterministic Demo / Fallback mode without external credentials.
