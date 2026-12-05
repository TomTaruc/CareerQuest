#!/usr/bin/env python3
"""
CareerQuest V1.1 Pixel-Art Asset Expansion
Generates interactive career office doors, 5 role icons, 6 skill icons,
96x96 opposing interview conversation portraits (player facing right,
5 employer NPCs facing left), and enriched mini-office wall equipment.
"""

from __future__ import annotations

from pathlib import Path
from PIL import Image, ImageDraw

from generate_assets import (
    ART_ROOT,
    BOOTH_COLORS,
    C_CREAM,
    C_CREAM_HI,
    C_CREAM_SH,
    C_DOOR_GLASS,
    C_DOOR_GLASS_HI,
    C_GOLD,
    C_GOLD_HI,
    C_GRAY,
    C_GRAY_DARK,
    C_GRAY_HI,
    C_GRAY_SH,
    C_LEAF,
    C_LEAF_HI,
    C_MINT,
    C_NAVY,
    C_NAVY_MID,
    C_POT,
    C_SHADOW,
    C_SKY,
    C_TEAL,
    C_TEAL_DARK,
    C_TEAL_LIGHT,
    C_WHITE,
    C_WOOD,
    C_WOOD_DARK,
    C_WOOD_HI,
    C_WOOD_SH,
    HAIR_BROWN,
    HAIR_CHESTNUT,
    HAIR_DARK,
    SKIN_LIGHT,
    SKIN_MORENA,
    SKIN_WARM,
    new_img,
    rect_outline,
    save_img,
)


def generate_office_doors() -> None:
    """Interactive mini-office doors for the 5 lobby rooms (closed + glowing-open)."""
    # Closed door (36x32)
    img, d = new_img(36, 32)
    rect_outline(d, 2, 2, 33, 30, C_NAVY, C_NAVY, width=2)
    d.rectangle([5, 5, 30, 28], fill=C_WOOD)
    d.rectangle([7, 7, 28, 12], fill=C_WOOD_HI)
    # Frosted office glass window pane in upper door
    rect_outline(d, 9, 8, 26, 18, C_DOOR_GLASS)
    d.polygon([(10, 9), (16, 9), (10, 16)], fill=C_DOOR_GLASS_HI)
    # Brass handle
    d.rectangle([25, 20, 28, 23], fill=C_GOLD)
    save_img(img, "Props/office_door_closed.png")

    # Highlighted / open glowing door (36x32)
    img2, d2 = new_img(36, 32)
    rect_outline(d2, 2, 2, 33, 30, C_TEAL_LIGHT, C_NAVY, width=2)
    # Warm golden-cream interior light spilling through open doorway
    d2.rectangle([6, 5, 29, 28], fill=C_GOLD_HI)
    d2.rectangle([9, 7, 26, 26], fill=C_CREAM_HI)
    # Door swung inward on left edge
    rect_outline(d2, 4, 4, 11, 29, C_WOOD)
    d2.rectangle([6, 8, 9, 18], fill=C_DOOR_GLASS_HI)
    save_img(img2, "Props/office_door_open.png")


def generate_role_wall_props() -> None:
    """44x24 decorative role equipment for each mini-office wall."""
    # Software: Bug-tracking / code board
    img, d = new_img(44, 24)
    rect_outline(d, 1, 1, 42, 22, C_NAVY_MID, C_NAVY, width=2)
    d.rectangle([3, 3, 40, 20], fill=C_NAVY)
    d.line([(6, 7), (18, 7)], fill=C_MINT, width=2)
    d.line([(6, 12), (28, 12)], fill=C_GOLD_HI, width=2)
    d.line([(6, 17), (22, 17)], fill=BOOTH_COLORS["software"][1], width=2)
    d.rectangle([31, 6, 38, 12], fill=C_TEAL_LIGHT)
    save_img(img, "Props/wall_bug_board.png")

    # Cybersecurity: Alert dashboard
    img, d = new_img(44, 24)
    rect_outline(d, 1, 1, 42, 22, C_NAVY, C_NAVY, width=2)
    d.rectangle([3, 3, 40, 20], fill=(20, 42, 36, 255))
    d.polygon([(13, 5), (19, 7), (18, 15), (13, 18), (8, 15), (7, 7)], fill=C_MINT)
    d.rectangle([23, 6, 37, 9], fill=C_TEAL_LIGHT)
    d.rectangle([23, 12, 33, 15], fill=C_GOLD)
    d.rectangle([23, 17, 36, 19], fill=BOOTH_COLORS["cyber"][1])
    save_img(img, "Props/wall_alert_panel.png")

    # Data Analytics: Trend chart display
    img, d = new_img(44, 24)
    rect_outline(d, 1, 1, 42, 22, C_CREAM_HI, C_NAVY, width=2)
    d.rectangle([6, 14, 11, 19], fill=BOOTH_COLORS["software"][0])
    d.rectangle([13, 10, 18, 19], fill=C_TEAL)
    d.rectangle([20, 12, 25, 19], fill=C_GOLD)
    d.rectangle([27, 6, 32, 19], fill=BOOTH_COLORS["project"][0])
    d.line([(34, 8), (39, 8)], fill=C_GRAY_DARK)
    d.line([(34, 12), (39, 12)], fill=C_GRAY_DARK)
    save_img(img, "Props/wall_chart_screen.png")

    # Cloud Support: Server rack status monitor
    img, d = new_img(44, 24)
    rect_outline(d, 1, 1, 42, 22, C_NAVY_MID, C_NAVY, width=2)
    for rx in (5, 18, 31):
        rect_outline(d, rx, 4, rx + 9, 19, C_NAVY)
        for ry in (7, 11, 15):
            d.point([(rx + 2, ry), (rx + 4, ry)], fill=C_TEAL_LIGHT)
            d.point([(rx + 7, ry)], fill=C_GOLD_HI if ry == 11 and rx == 18 else C_MINT)
    save_img(img, "Props/wall_server_rack.png")

    # Project Coordination: Mini Kanban planning board
    img, d = new_img(44, 24)
    rect_outline(d, 1, 1, 42, 22, C_CREAM_HI, C_NAVY, width=2)
    d.line([(15, 3), (15, 20)], fill=C_GRAY_SH)
    d.line([(29, 3), (29, 20)], fill=C_GRAY_SH)
    d.rectangle([4, 5, 12, 9], fill=C_GOLD)
    d.rectangle([4, 12, 12, 16], fill=BOOTH_COLORS["software"][1])
    d.rectangle([18, 5, 26, 9], fill=C_MINT)
    d.rectangle([18, 12, 26, 16], fill=C_POT)
    d.rectangle([32, 5, 39, 9], fill=C_TEAL_LIGHT)
    save_img(img, "Props/wall_kanban_board.png")


def generate_role_and_skill_icons() -> None:
    """Crisp 24x24 pixel icons for the 5 career roles and 5 core + supporting skills."""
    # --- 5 Role Icons ---
    # Software: </>
    img, d = new_img(24, 24)
    rect_outline(d, 1, 1, 22, 22, BOOTH_COLORS["software"][0], C_NAVY, width=2)
    d.line([(9, 7), (5, 12), (9, 17)], fill=C_CREAM_HI, width=2)
    d.line([(15, 7), (19, 12), (15, 17)], fill=C_CREAM_HI, width=2)
    d.line([(13, 6), (11, 18)], fill=C_GOLD_HI, width=2)
    save_img(img, "UI/icon_role_software.png")

    # Cyber: Shield
    img, d = new_img(24, 24)
    rect_outline(d, 1, 1, 22, 22, BOOTH_COLORS["cyber"][0], C_NAVY, width=2)
    d.polygon([(12, 4), (18, 7), (17, 15), (12, 19), (7, 15), (6, 7)], fill=C_CREAM_HI, outline=C_NAVY)
    d.line([(9, 12), (11, 14), (15, 9)], fill=C_TEAL_DARK, width=2)
    save_img(img, "UI/icon_role_cyber.png")

    # Data: Bar chart
    img, d = new_img(24, 24)
    rect_outline(d, 1, 1, 22, 22, BOOTH_COLORS["data"][0], C_NAVY, width=2)
    d.rectangle([5, 13, 8, 19], fill=C_CREAM_HI)
    d.rectangle([10, 9, 13, 19], fill=C_GOLD_HI)
    d.rectangle([15, 5, 18, 19], fill=C_MINT)
    save_img(img, "UI/icon_role_data.png")

    # Cloud: Cloud silhouette
    img, d = new_img(24, 24)
    rect_outline(d, 1, 1, 22, 22, BOOTH_COLORS["cloud"][0], C_NAVY, width=2)
    d.ellipse([5, 10, 13, 17], fill=C_CREAM_HI)
    d.ellipse([9, 7, 17, 15], fill=C_CREAM_HI)
    d.ellipse([12, 10, 19, 17], fill=C_CREAM_HI)
    d.rectangle([8, 14, 16, 17], fill=C_CREAM_HI)
    save_img(img, "UI/icon_role_cloud.png")

    # Project: Task checklist board
    img, d = new_img(24, 24)
    rect_outline(d, 1, 1, 22, 22, BOOTH_COLORS["project"][0], C_NAVY, width=2)
    rect_outline(d, 5, 5, 18, 19, C_CREAM_HI)
    d.rectangle([9, 3, 14, 6], fill=C_GOLD)
    for y in (9, 13, 16):
        d.rectangle([7, y, 9, y + 1], fill=C_TEAL)
        d.line([(11, y), (16, y)], fill=C_NAVY)
    save_img(img, "UI/icon_role_project.png")

    # --- 6 Skill Icons ---
    def skill_base(bg):
        im, dr = new_img(24, 24)
        rect_outline(dr, 1, 1, 22, 22, bg, C_NAVY, width=2)
        return im, dr

    # Communication: Speech bubble
    img, d = skill_base(C_TEAL)
    d.rectangle([5, 5, 18, 15], fill=C_CREAM_HI, outline=C_NAVY)
    d.polygon([(8, 15), (12, 15), (7, 19)], fill=C_CREAM_HI)
    d.line([(7, 9), (16, 9)], fill=C_NAVY)
    d.line([(7, 12), (14, 12)], fill=C_NAVY)
    save_img(img, "UI/icon_skill_communication.png")

    # Teamwork: Two friendly figures
    img, d = skill_base(BOOTH_COLORS["software"][0])
    d.ellipse([5, 6, 10, 11], fill=C_CREAM_HI, outline=C_NAVY)
    d.rectangle([4, 12, 11, 18], fill=C_GOLD_HI, outline=C_NAVY)
    d.ellipse([13, 6, 18, 11], fill=C_CREAM_HI, outline=C_NAVY)
    d.rectangle([12, 12, 19, 18], fill=C_MINT, outline=C_NAVY)
    save_img(img, "UI/icon_skill_teamwork.png")

    # Leadership: Guiding star/flag
    img, d = skill_base(BOOTH_COLORS["project"][0])
    d.line([(7, 5), (7, 19)], fill=C_CREAM_HI, width=2)
    d.polygon([(8, 5), (18, 9), (8, 13)], fill=C_GOLD_HI, outline=C_NAVY)
    save_img(img, "UI/icon_skill_leadership.png")

    # Problem-Solving: Lightbulb / spark
    img, d = skill_base(C_WOOD)
    d.ellipse([7, 4, 16, 14], fill=C_GOLD_HI, outline=C_NAVY)
    d.rectangle([9, 14, 14, 18], fill=C_GRAY_HI, outline=C_NAVY)
    save_img(img, "UI/icon_skill_problem_solving.png")

    # Basic Technical Reasoning: Terminal chip
    img, d = skill_base(C_NAVY_MID)
    rect_outline(d, 5, 5, 18, 18, C_NAVY, C_MINT)
    d.line([(8, 9), (11, 12), (8, 15)], fill=C_MINT, width=2)
    d.line([(12, 15), (16, 15)], fill=C_GOLD_HI, width=2)
    save_img(img, "UI/icon_skill_technical.png")

    # Supporting Skill: Compass/Checklist diamond
    img, d = skill_base(BOOTH_COLORS["cyber"][0])
    d.polygon([(12, 4), (19, 12), (12, 19), (5, 12)], fill=C_CREAM_HI, outline=C_NAVY)
    d.rectangle([10, 10, 14, 14], fill=C_TEAL)
    save_img(img, "UI/icon_skill_supporting.png")


def _draw_large_interview_bust(
    rel_path: str,
    facing_right: bool,
    bg_col,
    shirt_col,
    shirt_hi,
    skin_ramp,
    hair_ramp,
    accent=None,
    glasses=False,
) -> None:
    """96x96 expressive opposing conversation portrait for the V1.1 Interview Room."""
    img, d = new_img(96, 96, bg_col)
    skin, skin_hi, skin_sh = skin_ramp
    hair, hair_hi = hair_ramp

    # Warm framed studio border
    d.rectangle([0, 0, 95, 95], outline=C_NAVY, width=3)
    d.rectangle([4, 4, 91, 91], outline=C_CREAM_HI, width=1)

    # Shoulders & collared shirt/blazer
    rect_outline(d, 14, 64, 82, 92, shirt_col, C_NAVY, width=2)
    d.rectangle([18, 67, 42, 89], fill=shirt_hi)
    if accent:
        tx = 50 if facing_right else 42
        d.polygon([(tx - 4, 66), (tx + 4, 66), (tx + 3, 90), (tx - 3, 90)], fill=accent)

    # Neck
    rect_outline(d, 38, 56, 58, 68, skin_sh, C_NAVY, width=2)

    # Head (3/4 conversational turn)
    rect_outline(d, 26, 20, 70, 60, skin, C_NAVY, width=2)
    d.rectangle([29, 24, 42, 50], fill=skin_hi)
    d.rectangle([28, 55, 68, 58], fill=skin_sh)

    # Hair styled directionally
    rect_outline(d, 22, 11, 74, 30, hair, C_NAVY, width=2)
    if facing_right:
        d.rectangle([23, 24, 33, 46], fill=hair)
        d.rectangle([66, 22, 73, 36], fill=hair)
    else:
        d.rectangle([63, 24, 73, 46], fill=hair)
        d.rectangle([23, 22, 30, 36], fill=hair)
    d.rectangle([28, 15, 56, 21], fill=hair_hi)

    # Eyes shifted slightly in gaze direction so characters truly look AT each other!
    shift = 4 if facing_right else -4
    ex1, ex2 = 36 + shift, 54 + shift
    d.rectangle([ex1, 35, ex1 + 5, 41], fill=C_NAVY)
    d.rectangle([ex2, 35, ex2 + 5, 41], fill=C_NAVY)
    d.point([(ex1 + 1, 36), (ex2 + 1, 36), (ex1 + 2, 36), (ex2 + 2, 36)], fill=C_WHITE)

    if glasses:
        d.rectangle([ex1 - 3, 33, ex1 + 8, 43], outline=C_NAVY_MID, width=2)
        d.rectangle([ex2 - 3, 33, ex2 + 8, 43], outline=C_NAVY_MID, width=2)
        d.line([(ex1 + 8, 38), (ex2 - 3, 38)], fill=C_NAVY_MID, width=2)

    # Warm friendly smile
    mx = 44 + shift
    d.line([(mx - 5, 50), (mx + 5, 50)], fill=C_NAVY, width=2)
    d.point([(mx - 6, 49), (mx + 6, 49)], fill=C_NAVY)

    save_img(img, rel_path)


def generate_large_interview_portraits() -> None:
    # Student on LEFT facing RIGHT
    _draw_large_interview_bust(
        "Characters/interview_player_right.png",
        facing_right=True,
        bg_col=C_MINT,
        shirt_col=C_TEAL,
        shirt_hi=C_TEAL_LIGHT,
        skin_ramp=SKIN_WARM,
        hair_ramp=HAIR_DARK,
        accent=C_GOLD,
        glasses=False,
    )

    # Five Employer NPCs on RIGHT facing LEFT
    specs = [
        ("marco", BOOTH_COLORS["software"][0], BOOTH_COLORS["software"][1], SKIN_MORENA, HAIR_DARK, C_CREAM_HI, False),
        ("ana",   BOOTH_COLORS["cyber"][0],    BOOTH_COLORS["cyber"][1],    SKIN_WARM,   HAIR_BROWN, C_GOLD, True),
        ("paolo", BOOTH_COLORS["data"][0],     BOOTH_COLORS["data"][1],     SKIN_LIGHT,  HAIR_DARK, C_TEAL, True),
        ("bea",   BOOTH_COLORS["cloud"][0],    BOOTH_COLORS["cloud"][1],    SKIN_MORENA, HAIR_CHESTNUT, C_CREAM_HI, False),
        ("joy",   BOOTH_COLORS["project"][0],  BOOTH_COLORS["project"][1],  SKIN_WARM,   HAIR_DARK, C_GOLD_HI, False),
    ]
    for name, shirt, hi, skin, hair, accent, glasses in specs:
        _draw_large_interview_bust(
            f"NPCs/interview_npc_{name}.png",
            facing_right=False,
            bg_col=C_CREAM,
            shirt_col=shirt,
            shirt_hi=hi,
            skin_ramp=skin,
            hair_ramp=hair,
            accent=accent,
            glasses=glasses,
        )


def main() -> None:
    generate_office_doors()
    generate_role_wall_props()
    generate_role_and_skill_icons()
    generate_large_interview_portraits()
    print("Generated all V1.1 pixel-art asset expansions under:", ART_ROOT)


if __name__ == "__main__":
    main()
