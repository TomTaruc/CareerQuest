# CareerQuest — Asset Inventory & Licenses

All visual and audio assets currently bundled in CareerQuest v1.0 are **100% original works** created specifically for this project by the CareerQuest development team (Group 2 — ITS120P/CM8) via reproducible procedural pixel-art and audio synthesis scripts included in the repository.

No third-party copyrighted artwork, fonts, or commercial stock audio are included in the repository.

## 1. Visual Assets (`Assets/CareerQuest/Art/`)

| Asset Category | Files | Resolution / Grid | Source / Generator | License |
|---|---|---|---|---|
| Side-view Office Entrance | `sideview_hq_backdrop.png`, `door_open_overlay.png`, `cloud_small.png`, `cloud_large.png` | 480×270 native (32 PPU) | `scripts/generate_assets.py` (Original, inspired by Group 2 Gameplay Plan p.1–2) | MIT / Project-Owned (Group 2) |
| Top-Down Lobby Tileset | `Tilesets/lobby_tileset.png` (13 tiles) | 32×32 tiles, 256×64 sheet | `scripts/generate_assets.py` | MIT / Project-Owned |
| Office & Booth Props | `welcome_desk.png`, `booth_desk_software.png`, `booth_desk_cyber.png`, `booth_desk_data.png`, `booth_desk_cloud.png`, `booth_desk_project.png`, `prop_plant_tall.png`, `prop_bookshelf.png`, `prop_filing_cabinet.png`, `prop_water_cooler.png`, `prop_chair_office.png`, `prop_floor_mat.png` | 32 PPU pixel grid | `scripts/generate_assets.py` | MIT / Project-Owned |
| Playable Character | `player_sheet.png` (4×4 top-down), `player_sideview_sheet.png` (4×1 side-view), `portrait_player.png` (64×64) | 32×32 / 32×40 / 64×64 | `scripts/generate_assets.py` | MIT / Project-Owned |
| Employer & Reception NPCs | `npc_marco_sheet.png`, `npc_ana_sheet.png`, `npc_paolo_sheet.png`, `npc_bea_sheet.png`, `npc_joy_sheet.png`, `npc_welcome_sheet.png` + 6 matching `portrait_*.png` | 64×32 (2-frame) & 64×64 | `scripts/generate_assets.py` | MIT / Project-Owned |
| Interview Room Backdrop | `Environment/interview_room_bg.png` | 480×270 native | `scripts/generate_assets.py` (Inspired by Group 2 Presentation p.1) | MIT / Project-Owned |
| Pixel UI & Badges | `ui_panel_cream.png`, `ui_panel_dark.png`, `ui_button_teal.png`, `ui_button_cream.png`, `ui_button_dark.png`, `ui_prompt_bubble.png`, `badge_first_interview.png`, `badge_career_explorer.png`, `badge_problem_solver.png`, `icon_xp_star.png`, `icon_journal.png`, `icon_settings.png` | 9-slice 32×32 / 24×24 | `scripts/generate_assets.py` | MIT / Project-Owned |

## 2. Audio Assets (`Assets/CareerQuest/Audio/`)

| Asset | Purpose | Format | Generator | License |
|---|---|---|---|---|
| `bgm_lobby.wav` | Cozy loopable office ambient music | 22.05 kHz 16-bit mono WAV | `scripts/generate_audio.py` | MIT / Project-Owned |
| `sfx_ui_click.wav`, `sfx_ui_hover.wav`, `sfx_dialogue_blip.wav`, `sfx_footstep.wav`, `sfx_door_open.wav`, `sfx_xp_chime.wav`, `sfx_badge_unlock.wav`, `sfx_mission_complete.wav` | Tasteful UI, walking, door, XP, badge, and mission SFX | 22.05 kHz 16-bit mono WAV | `scripts/generate_audio.py` | MIT / Project-Owned |

## 3. Software Dependencies

| Dependency | Usage | License |
|---|---|---|
| Unity Engine (`6000.3.30f1` LTS) & Unity Official Packages (`com.unity.2d.pixel-perfect`, `com.unity.2d.tilemap`, `com.unity.inputsystem`, `com.unity.ugui`, `com.unity.test-framework`) | Game client & WebGL build | Unity Personal / Unity Companion License |
| FastAPI, Uvicorn, Pydantic, HTTPX, python-dotenv, pytest | Python AI interview backend & test suite | MIT / BSD |
| Pillow, NumPy | Offline developer asset/audio generation scripts | HPND / BSD |
