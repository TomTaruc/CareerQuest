# CareerQuest — Game Design Document

**Title:** CareerQuest  
**Tagline:** *Try the role. Discover your path.*  
**Genre:** Retro 2D Pixel-Art Career Exploration RPG  
**Target Audience:** Filipino senior high school and college students exploring IT & computing paths.

## 1. Visual Direction

CareerQuest reproduces the warm, welcoming, retro pixel-art office atmosphere established in Group 2's Gameplay Plan and Presentation mockups:
- **Grid & Rendering:** 32×32 pixel grid, 32 PPU, point filtering, uncompressed sprites, `PixelPerfectCamera`, dark-navy `#142430` outlines, consistent top-left warm lighting.
- **Core Palette:** Dark Navy `#142430`, Deep Teal `#087F78`, Muted Mint `#A8D6C8`, Warm Cream `#EAE2CF`, Soft Gray `#A8B7B7`, Wooden Brown `#B88B61`.
- **Booth Accents:** Software Developer (`#577F9C`), Cybersecurity Analyst (`#648F80`), Data Analyst (`#B88B61`), Cloud Support Associate (`#6F7AA8`), IT Project Coordinator (`#91758D`).

## 2. Core Scenes & Layout

1. **Main Menu:** Framed retro pixel-art menu over the CareerQuest HQ backdrop (`Play as Guest`, `Continue` when valid save exists, `How to Play`, `Settings & Privacy`, `Credits`).
2. **Scene A — Side-View Office Entrance:** Horizontal walk along the sidewalk to CareerQuest HQ (`CAREERQUEST HQ` facade sign, 3 multi-pane office windows, teal `ENTER OFFICE` awning, flanking potted plants, drifting clouds, `LET'S GO!` speech bubble). Pressing `E` or clicking `Enter Office` slides open the glass doors and transitions into the lobby.
3. **Scene B — Top-Down Career Fair Lobby (Highest Priority):** Exact mockup layout — Software Developer (top-left), Cybersecurity Analyst (top-right), Welcome Desk (center), Data Analyst (bottom-left), Cloud Support Associate (bottom-center), IT Project Coordinator (bottom-right), Player Entrance (bottom). Each booth includes distinct desk props, a 2-frame animated fictional employer NPC, highlight border, visited indicator, and open collision-safe walkways.
4. **Interview Room:** Pixel-art office room with seated student & employer NPC across a desk, city skyline window, bookshelf, honest AI mode banner, `Question X / 7` progress counter, transcript history, free-text input, `Skip Question`, and confirmed `Leave Room`.
5. **Results View:** Evidence-based Skills Snapshot (`Insufficient`, `Emerging`, `Demonstrated`, `Strongly Demonstrated` — zero employability percentages) with real `responseId` excerpts, plus up to 3 explained Career Suggestions (`Try This Career`, `Keep Exploring My Original Role`, `Return to Lobby`).
6. **Career Trial Mission:**
   - **Playable Pilot Mission:** *IT Project Coordinator — Sprint Rescue: Two Delayed Tasks* with interactive pixel-styled task board (4 tasks, owners, priorities, deadlines, dependencies, `DELAYED`/`BLOCKED` tags), 3 meaningful choices, nuanced trade-off feedback, and retry.
   - **4 Honest Mission Previews:** Software Developer, Cybersecurity Analyst, Data Analyst, and Cloud Support Associate — clearly labeled as previews in v1.0 with sample decisions, zero false completion XP, and a direct button to their roadmap.
7. **Personalized Career Roadmap:** One reusable exploration-journal template dynamically reflecting `selectedRoleId` and demonstrated interview strengths.

## 3. Progression & Enjoyment

- **Exploration XP (Deduplicated):** First booth visit (+10 XP), first completed interview per role (+30 XP), first completed playable mission (+25 XP), first opened roadmap per role (+10 XP). Repeated clicks or retries never farm XP.
- **Badges:** `First Interview` (complete 1 interview), `Career Explorer` (visit ≥ 3 booths), `Problem Solver` (complete the playable trial mission activity).
- **Career Journal:** Tracks visited booths, completed interviews, past suggestions, mission attempts, opened roadmaps, badges, XP, and temporary vs. locally saved session status.
