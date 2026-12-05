#!/usr/bin/env python3
"""
Builds a presentation-ready PDF showcasing all 23 verified CareerQuest V1.1
Unity 6.3 LTS gameplay screenshots across desktop (1280x720, 1366x768, 1920x1080)
and mobile portrait (390x844, 360x800) viewports.
"""

from __future__ import annotations

from pathlib import Path
import shutil
import pymupdf

REPO_ROOT = Path(__file__).resolve().parent.parent
SHOT_DIR = REPO_ROOT / "docs" / "screenshots"
OUT_PDF = REPO_ROOT / "docs" / "CareerQuest_Screenshots_Showcase.pdf"
DOWNLOADS_PDF = Path.home() / "Downloads" / "CareerQuest_Screenshots_Showcase.pdf"

# Brand colors (0..1 RGB floats for PyMuPDF)
NAVY = (20 / 255, 36 / 255, 48 / 255)
NAVY_MID = (34 / 255, 56 / 255, 74 / 255)
TEAL = (8 / 255, 127 / 255, 120 / 255)
MINT = (168 / 255, 214 / 255, 200 / 255)
CREAM = (234 / 255, 226 / 255, 207 / 255)
CREAM_HI = (246 / 255, 241 / 255, 229 / 255)
MUTED = (82 / 255, 102 / 255, 114 / 255)

# Landscape 16:9 presentation page size (points): 960 x 540
PW, PH = 960.0, 540.0

DESKTOP_SLIDES = [
    ("01_main_menu.png", "01 / MAIN MENU (V1.1)", "Bright Guest-First Main Menu",
     "Enlarged pixel-art menu card over an unobscured CareerQuest HQ backdrop with drifting clouds, one-line tagline description, and Play as Guest."),
    ("02_office_entrance.png", "02 / SCENE A — SIDE-VIEW INTRO", "CareerQuest HQ Office Entrance",
     "Reframed side-view building showcasing the full CAREERQUEST HQ sign, windows, glass entrance doors, landscaping, and animated student."),
    ("03_enter_office_interaction.png", "03 / SCENE A — INTERACTION", "Entering CareerQuest HQ",
     "Approaching the glass entrance doors surfaces a clear [E] Enter Office prompt with smooth door-open transition into the Career Lobby."),
    ("04_topdown_career_lobby.png", "04 / SCENE B — TOP-DOWN LOBBY (V1.1)", "Five Mini-Office Career Rooms & Doors",
     "Redesigned lobby featuring 5 themed IT career offices with role icons, wall equipment displays, employer NPCs, interactive doors, and Welcome Desk."),
    ("04b_lobby_office_door_focused.png", "05 / SCENE B — OFFICE DOOR INTERACTION", "Approaching a Career Office Door",
     "Walking up to any career office door highlights the room, swings the door open, and displays [E] Enter — Software Developer."),
    ("05_welcome_desk_modal.png", "06 / ONBOARDING (V1.1)", "Streamlined 3-Step Welcome Desk Guide",
     "Concise Explore -> Interview -> Discover onboarding cards with compact keyboard & mobile controls and a single Start Exploring CTA."),
    ("06_role_info_software_developer.png", "07 / CAREER INFORMATION (V1.1)", "Character-Led Role Information Screen",
     "Prominent interviewer portrait & role icon, concise responsibilities and skill tags, and three clear actions: Back to Lobby, View Roadmap, Start Interview."),
    ("07_interview_room.png", "08 / CORE FEATURE 1 — INTERVIEW ROOM (V1.1)", "Opposing Face-to-Face Interview & A/B/C/D Choices",
     "Complete redesign with opposing Student (left) and Employer NPC (right) portraits, Question 1 of 7, Mode pill, History drawer, and A/B/C/D options."),
    ("07b_interview_room_option_selected.png", "09 / ASSISTED ANSWER SELECTION (V1.1)", "Editable Suggested Approach & Active Speaker Highlight",
     "Selecting Option A highlights the student speaker frame and loads the approach into the editable response box without auto-submitting."),
    ("07c_interview_history_drawer.png", "10 / INTERVIEW HISTORY (V1.1)", "Expandable Conversation History Drawer",
     "Keeps the main conversation stage uncluttered while allowing students to inspect every previous greeting, question, and response anytime."),
    ("08_results_assessment_and_matching.png", "11 / CORE FEATURES 2 & 3 (V1.1)", "Your Skills, Collapsible Evidence & Career Matching",
     "Skill icons, clear status pills, collapsible [+] View Evidence drawers, honest practice framing, and Keep My Original Role control."),
    ("09_trial_mission_project_coordinator.png", "12 / CORE FEATURE 4 — PLAYABLE MISSION", "Sprint Rescue — IT Project Coordinator Challenge",
     "Color + icon status pills ([!] Delayed, [X] Blocked), clean task dependency cards, A/B/C decisions, trade-off feedback, and replay."),
    ("10_mission_preview_software_dev.png", "13 / MISSION PREVIEW (V1.1)", "Honest Role-Specific Mission Preview",
     "Clearly labeled Mission Preview ('This scenario is not yet playable.') with responsibilities, example decisions, skills involved, and roadmap CTA."),
    ("11_personalized_roadmap.png", "14 / CORE FEATURE 5 — 4-STAGE ROADMAP (V1.1)", "Structured 4-Stage Technical Career Roadmap",
     "Separates demonstrated behavioral approaches from 4 collapsible technical learning stages with tools, learning goals, and hands-on exercises."),
    ("13_career_journal.png", "15 / PROGRESSION & ACHIEVEMENTS (V1.1)", "Graphical Career Journal & Milestone Bars",
     "Displays XP, Guest/Saved pill, exploration progress bar, and graphical badge achievement cards (First Interview, Career Explorer, Problem Solver)."),
    ("14_settings_privacy.png", "16 / SETTINGS & PRIVACY (V1.1)", "Grouped Toggle Switches & Collapsible Privacy",
     "Clean Audio, Accessibility, Interview Mode, and Progress toggle groups with collapsible Privacy & Simulation Details and confirmed Reset."),
    ("15_results_insufficient_evidence.png", "17 / RESPONSIBLE AI GUARD (V1.1)", "Encouraging More Practice Needed Guidance",
     "When responses are skipped or too brief, CareerQuest surfaces a warm More Practice Needed card at the top instead of inventing career matches."),
    ("19_desktop_lobby_1920x1080.png", "18 / WIDESCREEN DESKTOP (1920x1080)", "Full HD 1920x1080 Lobby Verification",
     "Verified crisp pixel-art rendering, HUD proportions, and unobstructed mini-office doors on 1920x1080 Full HD desktop displays."),
    ("20_desktop_interview_1366x768.png", "19 / LAPTOP DESKTOP (1366x768)", "1366x768 Laptop Interview Verification",
     "Verified that the opposing portraits, question box, all four A/B/C/D options, and response box fit cleanly on 1366x768 laptop screens."),
]

MOBILE_SHOTS = [
    ("18_mobile_main_menu_360x800.png", "Main Menu (360x800)", "Unstretched HQ + crisp card"),
    ("12_mobile_lobby_390x844.png", "Lobby (390x844)", "Portrait camera + Touch D-Pad"),
    ("16_mobile_interview_390x844.png", "Interview (390x844)", "Opposing portraits + A/B/C/D"),
    ("17_mobile_roadmap_390x844.png", "Roadmap (390x844)", "4-stage collapsible timeline"),
]


def add_cover(doc: pymupdf.Document) -> None:
    page = doc.new_page(width=PW, height=PH)
    page.draw_rect(pymupdf.Rect(0, 0, PW, PH), fill=NAVY, color=NAVY)
    page.draw_rect(pymupdf.Rect(0, 0, PW, 14), fill=TEAL, color=TEAL)
    page.draw_rect(pymupdf.Rect(0, PH - 10, PW, PH), fill=TEAL, color=TEAL)

    page.draw_rect(pymupdf.Rect(56, 56, 110, 110), fill=TEAL, color=MINT, width=2)
    page.insert_textbox(
        pymupdf.Rect(56, 67, 110, 108),
        "CQ",
        fontsize=24,
        fontname="hebo",
        color=CREAM_HI,
        align=pymupdf.TEXT_ALIGN_CENTER,
    )

    page.insert_text((126, 80), "CAREERQUEST V1.1  /  GROUP 2 — ITS120P/CM8", fontsize=12, fontname="hebo", color=MINT)
    page.insert_text((126, 98), "UI/UX REFINEMENT & GAMEPLAY SHOWCASE (UNITY 6.3 LTS)", fontsize=10, fontname="helv", color=CREAM)

    page.insert_text((56, 178), "CareerQuest V1.1", fontsize=42, fontname="hebo", color=CREAM_HI)
    page.insert_text((56, 214), "Try the role. Discover your path.", fontsize=21, fontname="hebo", color=MINT)
    page.insert_textbox(
        pymupdf.Rect(56, 238, 468, 424),
        "23 actual rendered Unity 6.3 LTS (6000.3.30f1) screenshots documenting the V1.1 UI/UX refinement pass: "
        "bright Main Menu, reframed CareerQuest HQ entrance, 5 themed IT Career Mini-Offices with interactive doors, "
        "streamlined 3-step onboarding, face-to-face opposing-portrait Interview Room with editable A/B/C/Other assisted choices, "
        "evidence-backed Results with collapsible drawers, Sprint Rescue challenge, 4-stage technical Career Roadmaps, "
        "graphical Career Journal, grouped Settings toggles, and Desktop (1920x1080, 1366x768, 1280x720) + Mobile (390x844, 360x800) verification.",
        fontsize=11.5,
        fontname="helv",
        color=CREAM,
    )

    # Preview thumbnail of redesigned Interview Room on right side of cover
    feat_path = SHOT_DIR / "07b_interview_room_option_selected.png"
    if feat_path.exists():
        frame = pymupdf.Rect(496, 134, 904, 364)
        page.draw_rect(frame, fill=NAVY_MID, color=TEAL, width=2.5)
        page.insert_image(pymupdf.Rect(502, 140, 898, 358), filename=str(feat_path), keep_proportion=True)
        page.insert_text((496, 382), "Featured V1.1 Redesign: Opposing-Portrait Interview Room + A/B/C/D Choices", fontsize=9.8, fontname="helv", color=MINT)

    page.draw_line((56, 444), (904, 444), color=NAVY_MID, width=1.2)
    page.insert_text((56, 472), "Prepared by Group 2: Taruc • Intal • Valena • Tomaro • Sanglay", fontsize=11, fontname="hebo", color=CREAM_HI)
    page.insert_text((56, 492), "23 Verified Screenshots  •  50/50 Automated Tests Passing  •  All employers & scenarios are fictional educational practice.", fontsize=10, fontname="helv", color=MINT)


def add_desktop_slide(doc: pymupdf.Document, filename: str, badge: str, title: str, caption: str, page_num: int, total_pages: int) -> None:
    page = doc.new_page(width=PW, height=PH)
    page.draw_rect(pymupdf.Rect(0, 0, PW, PH), fill=CREAM_HI, color=CREAM_HI)

    page.draw_rect(pymupdf.Rect(0, 0, PW, 68), fill=NAVY, color=NAVY)
    page.draw_rect(pymupdf.Rect(0, 68, PW, 72), fill=TEAL, color=TEAL)

    page.insert_text((36, 26), badge, fontsize=10, fontname="hebo", color=MINT)
    page.insert_text((36, 52), title, fontsize=19, fontname="hebo", color=CREAM_HI)
    page.insert_text((PW - 108, 42), f"{page_num:02d} / {total_pages:02d}", fontsize=11, fontname="hebo", color=MINT)

    img_path = SHOT_DIR / filename
    img_w = 720.0
    img_h = 405.0
    x0 = (PW - img_w) / 2.0
    y0 = 84.0
    frame = pymupdf.Rect(x0 - 4, y0 - 4, x0 + img_w + 4, y0 + img_h + 4)
    page.draw_rect(frame, fill=NAVY, color=NAVY, width=2)
    if img_path.exists():
        page.insert_image(pymupdf.Rect(x0, y0, x0 + img_w, y0 + img_h), filename=str(img_path), keep_proportion=True)

    page.insert_textbox(
        pymupdf.Rect(36, 498, PW - 36, 534),
        caption,
        fontsize=10.2,
        fontname="helv",
        color=MUTED,
        align=pymupdf.TEXT_ALIGN_CENTER,
    )


def add_mobile_slide(doc: pymupdf.Document, page_num: int, total_pages: int) -> None:
    page = doc.new_page(width=PW, height=PH)
    page.draw_rect(pymupdf.Rect(0, 0, PW, PH), fill=CREAM_HI, color=CREAM_HI)

    page.draw_rect(pymupdf.Rect(0, 0, PW, 68), fill=NAVY, color=NAVY)
    page.draw_rect(pymupdf.Rect(0, 68, PW, 72), fill=TEAL, color=TEAL)
    page.insert_text((36, 26), "20 / RESPONSIVE MOBILE PORTRAIT (360x800 & 390x844)", fontsize=10, fontname="hebo", color=MINT)
    page.insert_text((36, 52), "Mobile Portrait Showcase (Main Menu, Lobby, Interview, Roadmap)", fontsize=19, fontname="hebo", color=CREAM_HI)
    page.insert_text((PW - 108, 42), f"{page_num:02d} / {total_pages:02d}", fontsize=11, fontname="hebo", color=MINT)

    card_w = 172.0
    card_h = 374.0
    gap = 42.0
    total_w = 4 * card_w + 3 * gap
    start_x = (PW - total_w) / 2.0
    top_y = 90.0

    for idx, (fname, heading, sub) in enumerate(MOBILE_SHOTS):
        x0 = start_x + idx * (card_w + gap)
        frame = pymupdf.Rect(x0 - 4, top_y - 4, x0 + card_w + 4, top_y + card_h + 4)
        page.draw_rect(frame, fill=NAVY, color=NAVY, width=2)
        p = SHOT_DIR / fname
        if p.exists():
            page.insert_image(pymupdf.Rect(x0, top_y, x0 + card_w, top_y + card_h), filename=str(p), keep_proportion=True)
        page.insert_textbox(
            pymupdf.Rect(x0 - 18, top_y + card_h + 10, x0 + card_w + 18, top_y + card_h + 32),
            heading,
            fontsize=10.5,
            fontname="hebo",
            color=NAVY,
            align=pymupdf.TEXT_ALIGN_CENTER,
        )
        page.insert_textbox(
            pymupdf.Rect(x0 - 20, top_y + card_h + 28, x0 + card_w + 20, top_y + card_h + 50),
            sub,
            fontsize=9.0,
            fontname="helv",
            color=MUTED,
            align=pymupdf.TEXT_ALIGN_CENTER,
        )


def main() -> None:
    doc = pymupdf.open()
    total_pages = 1 + len(DESKTOP_SLIDES) + 1  # Cover + 19 desktop + 1 mobile 4-up = 21 pages
    add_cover(doc)
    for idx, (fname, badge, title, caption) in enumerate(DESKTOP_SLIDES, start=2):
        add_desktop_slide(doc, fname, badge, title, caption, idx, total_pages)
    add_mobile_slide(doc, total_pages, total_pages)

    OUT_PDF.parent.mkdir(parents=True, exist_ok=True)
    doc.save(str(OUT_PDF), deflate=True)
    doc.close()

    if DOWNLOADS_PDF.parent.exists():
        shutil.copy2(OUT_PDF, DOWNLOADS_PDF)
    print(f"Created {OUT_PDF} ({OUT_PDF.stat().st_size} bytes, {total_pages} pages, 23 screenshots)")


if __name__ == "__main__":
    main()
