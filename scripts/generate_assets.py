#!/usr/bin/env python3
"""
CareerQuest Pixel-Art Asset Generator
Generates cohesive 32x32-grid retro pixel-art sprites, tilesets, environments,
character/NPC sheets, portraits, and UI 9-slice frames faithful to the Group 2
CareerQuest visual mockups.

All generated assets are 100% original to CareerQuest (MIT/CC0 project-owned).
"""

from __future__ import annotations

import math
from pathlib import Path
from typing import Tuple

from PIL import Image, ImageDraw

REPO_ROOT = Path(__file__).resolve().parent.parent
ART_ROOT = REPO_ROOT / "Assets" / "CareerQuest" / "Art"

# Core palette harmonized with CareerQuest concept mockups
C_TRANSPARENT = (0, 0, 0, 0)
C_NAVY = (20, 36, 48, 255)         # #142430 outlines & headers
C_NAVY_MID = (34, 56, 74, 255)     # #22384A secondary dark
C_TEAL = (8, 127, 120, 255)        # #087F78 brand teal
C_TEAL_LIGHT = (28, 165, 155, 255) # #1CA59B highlight teal
C_TEAL_DARK = (6, 89, 84, 255)     # #065954 shadow teal
C_MINT = (168, 214, 200, 255)      # #A8D6C8 muted mint
C_SKY = (205, 229, 221, 255)       # #CDE5DD soft morning sky
C_SKY_TOP = (182, 216, 208, 255)   # #B6D8D0 upper sky
C_CREAM = (234, 226, 207, 255)     # #EAE2CF warm cream floor/wall
C_CREAM_HI = (246, 241, 229, 255)  # #F6F1E5 warm highlight
C_CREAM_LINE = (218, 208, 186, 255)# #DAD0BA tile grout
C_CREAM_SH = (196, 184, 160, 255)  # #C4B8A0 wall shadow
C_GRAY = (168, 183, 183, 255)      # #A8B7B7 sidewalk / metal
C_GRAY_HI = (198, 210, 210, 255)
C_GRAY_SH = (126, 145, 146, 255)
C_GRAY_DARK = (86, 104, 108, 255)
C_WOOD = (184, 139, 97, 255)       # #B88B61 desk wood
C_WOOD_HI = (212, 169, 124, 255)
C_WOOD_SH = (138, 99, 64, 255)
C_WOOD_DARK = (96, 66, 42, 255)

# Five career booth accent ramps (base, light, dark)
BOOTH_COLORS = {
    "software": ((87, 127, 156, 255), (124, 165, 194, 255), (56, 87, 110, 255)),
    "cyber":    ((100, 143, 128, 255), (136, 179, 163, 255), (67, 102, 90, 255)),
    "data":     ((184, 139, 97, 255), (214, 170, 128, 255), (136, 98, 63, 255)),
    "cloud":    ((111, 122, 168, 255), (148, 159, 204, 255), (76, 85, 125, 255)),
    "project":  ((145, 117, 141, 255), (180, 152, 176, 255), (104, 80, 101, 255)),
}

# Environment & character accents
C_LEAF = (76, 132, 92, 255)
C_LEAF_HI = (114, 168, 122, 255)
C_LEAF_SH = (46, 88, 60, 255)
C_POT = (168, 108, 72, 255)
C_POT_HI = (196, 134, 96, 255)
C_POT_SH = (122, 74, 48, 255)
C_GLASS = (112, 152, 172, 255)
C_GLASS_HI = (168, 204, 218, 255)
C_GLASS_SH = (76, 110, 130, 255)
C_DOOR_GLASS = (58, 92, 92, 255)
C_DOOR_GLASS_HI = (88, 130, 128, 255)
C_GOLD = (224, 184, 84, 255)
C_GOLD_HI = (248, 222, 136, 255)
C_GOLD_SH = (168, 128, 46, 255)
C_WHITE = (250, 250, 246, 255)
C_SHADOW = (20, 36, 48, 64)

# Skin & hair tones
SKIN_WARM = ((224, 174, 134, 255), (242, 198, 160, 255), (186, 136, 98, 255))
SKIN_MORENA = ((196, 142, 102, 255), (218, 166, 126, 255), (156, 106, 72, 255))
SKIN_LIGHT = ((238, 196, 164, 255), (250, 218, 190, 255), (198, 154, 122, 255))
HAIR_DARK = ((36, 30, 32, 255), (62, 54, 58, 255))
HAIR_BROWN = ((78, 52, 38, 255), (112, 78, 56, 255))
HAIR_CHESTNUT = ((104, 62, 44, 255), (138, 88, 62, 255))


def ensure_dirs() -> None:
    for sub in ["Characters", "NPCs", "Environment", "Tilesets", "Props", "UI"]:
        (ART_ROOT / sub).mkdir(parents=True, exist_ok=True)


def new_img(w: int, h: int, fill=C_TRANSPARENT) -> Tuple[Image.Image, ImageDraw.ImageDraw]:
    img = Image.new("RGBA", (w, h), fill)
    return img, ImageDraw.Draw(img)


def save_img(img: Image.Image, rel_path: str) -> None:
    out = ART_ROOT / rel_path
    out.parent.mkdir(parents=True, exist_ok=True)
    img.save(out, format="PNG")


def rect_outline(d: ImageDraw.ImageDraw, x0, y0, x1, y1, fill, outline=C_NAVY, width=1):
    d.rectangle([x0, y0, x1, y1], fill=fill, outline=outline, width=width)


def draw_potted_plant(d: ImageDraw.ImageDraw, cx: int, bottom_y: int, scale: int = 1):
    # Terracotta pot
    pw = 8 * scale
    ph = 7 * scale
    d.ellipse([cx - pw - 1, bottom_y - 2, cx + pw + 1, bottom_y + 2], fill=C_SHADOW)
    rect_outline(d, cx - pw + 1, bottom_y - ph, cx + pw - 1, bottom_y, C_POT)
    d.rectangle([cx - pw + 2, bottom_y - ph + 1, cx - pw + 4, bottom_y - 1], fill=C_POT_HI)
    d.rectangle([cx + pw - 3, bottom_y - ph + 1, cx + pw - 2, bottom_y - 1], fill=C_POT_SH)
    # Pot rim
    rect_outline(d, cx - pw, bottom_y - ph - 2 * scale, cx + pw, bottom_y - ph + 1, C_POT_HI)
    # Lush layered pixel foliage
    fy = bottom_y - ph - 2 * scale
    clusters = [
        (cx, fy - 7 * scale, 6 * scale, 6 * scale, C_LEAF_SH),
        (cx - 5 * scale, fy - 4 * scale, 5 * scale, 4 * scale, C_LEAF),
        (cx + 5 * scale, fy - 4 * scale, 5 * scale, 4 * scale, C_LEAF),
        (cx, fy - 11 * scale, 5 * scale, 5 * scale, C_LEAF),
        (cx - 2 * scale, fy - 12 * scale, 3 * scale, 3 * scale, C_LEAF_HI),
        (cx + 3 * scale, fy - 6 * scale, 3 * scale, 2 * scale, C_LEAF_HI),
    ]
    for lx, ly, rx, ry, col in clusters:
        d.ellipse([lx - rx, ly - ry, lx + rx, ly + ry], fill=col, outline=C_NAVY)
    # Re-fill inner highlights to soften internal outlines
    d.ellipse([cx - 3 * scale, fy - 13 * scale, cx + 1 * scale, fy - 9 * scale], fill=C_LEAF_HI)
    d.ellipse([cx - 5 * scale, fy - 6 * scale, cx + 4 * scale, fy - 1 * scale], fill=C_LEAF)


def generate_sideview_hq() -> None:
    """480x270 (16:9 native pixel art) matching Gameplay Plan p.1-2 side-view entrance."""
    W, H = 480, 270
    img, d = new_img(W, H, C_SKY)

    # Soft layered sky gradient bands (retro pixel bands, not smooth SaaS gradient)
    d.rectangle([0, 0, W, 62], fill=C_SKY_TOP)
    d.rectangle([0, 62, W, 128], fill=C_SKY)
    d.rectangle([0, 128, W, 206], fill=(216, 234, 227, 255))

    # Subtle distant city skyline silhouettes on left & right
    skyline_col = (176, 206, 198, 255)
    for bx, bw, bh in [(10, 32, 68), (44, 24, 52), (72, 28, 76), (378, 30, 74), (412, 26, 56), (442, 32, 82)]:
        d.rectangle([bx, 206 - bh, bx + bw, 206], fill=skyline_col)
        # tiny pale windows
        for wy in range(206 - bh + 6, 196, 10):
            for wx in range(bx + 5, bx + bw - 5, 8):
                d.rectangle([wx, wy, wx + 3, wy + 5], fill=(198, 224, 216, 255))

    # Decorative pixel sun glow (subtle)
    d.ellipse([414, 24, 444, 54], fill=(244, 242, 218, 255))

    # Streetlamp on far left & bench on far right
    d.rectangle([38, 134, 42, 210], fill=C_NAVY_MID)
    rect_outline(d, 32, 124, 48, 135, C_GOLD_HI)
    d.rectangle([34, 206, 46, 212], fill=C_NAVY)

    # Sidewalk & curb
    d.rectangle([0, 206, W, 212], fill=C_GRAY_HI)
    d.line([(0, 206), (W, 206)], fill=C_NAVY, width=2)
    d.rectangle([0, 212, W, 240], fill=C_GRAY)
    for sx in range(0, W, 48):
        d.line([(sx, 212), (sx, 240)], fill=C_GRAY_SH, width=1)
    # Asphalt road strip at bottom matching mockup
    d.rectangle([0, 240, W, H], fill=(122, 140, 142, 255))
    d.line([(0, 240), (W, 240)], fill=C_NAVY, width=2)
    for dx in range(12, W, 44):
        d.rectangle([dx, 253, dx + 22, 257], fill=C_GRAY)

    # Main CareerQuest HQ building (centered x=116..364, y=28..210)
    bx0, by0, bx1, by1 = 116, 28, 364, 210
    # Drop shadow on sidewalk
    d.rectangle([bx0 + 6, by1, bx1 + 6, by1 + 6], fill=C_SHADOW)
    # Roof cap & warm cream facade
    rect_outline(d, bx0, by0, bx1, by1, C_CREAM, C_NAVY, width=2)
    # Subtle horizontal architectural masonry lines
    for ly in range(by0 + 32, by1, 18):
        d.line([(bx0 + 2, ly), (bx1 - 2, ly)], fill=C_CREAM_LINE, width=1)
    # Vertical shading edge on right
    d.rectangle([bx1 - 10, by0 + 2, bx1 - 2, by1 - 2], fill=C_CREAM_LINE)
    # Base plinth
    d.rectangle([bx0 + 2, by1 - 10, bx1 - 2, by1 - 2], fill=C_GRAY_SH)
    d.line([(bx0 + 2, by1 - 10), (bx1 - 2, by1 - 10)], fill=C_NAVY, width=1)

    # Top dark-navy parapet fascia + CareerQuest HQ sign band (matching mockup)
    rect_outline(d, bx0 - 4, by0 - 4, bx1 + 4, by0 + 16, C_NAVY, C_NAVY)
    d.rectangle([bx0 + 48, by0 + 4, bx1 - 48, by0 + 26], fill=C_NAVY, outline=C_TEAL_LIGHT, width=1)
    # Subtle pixel highlight dots on sign corners
    for sx, sy in [(bx0 + 52, by0 + 8), (bx1 - 54, by0 + 8), (bx0 + 52, by0 + 22), (bx1 - 54, by0 + 22)]:
        d.rectangle([sx, sy, sx + 1, sy + 1], fill=C_MINT)

    # Three iconic upper office windows (matching mockup p.1-2)
    win_xs = [140, 214, 288]
    for wx in win_xs:
        wy, ww, wh = 68, 52, 42
        rect_outline(d, wx - 2, wy - 2, wx + ww + 2, wy + wh + 2, C_NAVY)
        d.rectangle([wx, wy, wx + ww, wy + wh], fill=C_GLASS)
        # Sky diagonal shine
        d.polygon([(wx + 4, wy + 2), (wx + 18, wy + 2), (wx + 2, wy + 20), (wx + 2, wy + 8)], fill=C_GLASS_HI)
        # Subtle interior pixel desks/blinds silhouettes
        d.rectangle([wx + 4, wy + 24, wx + ww - 4, wy + 34], fill=C_GLASS_SH)
        for dx in range(wx + 7, wx + ww - 7, 8):
            d.rectangle([dx, wy + 26, dx + 4, wy + 30], fill=C_CREAM_HI)
        # Window mullions (2x2 grid)
        d.rectangle([wx + ww // 2 - 1, wy, wx + ww // 2 + 1, wy + wh], fill=C_NAVY)
        d.rectangle([wx, wy + wh // 2 - 1, wx + ww, wy + wh // 2 + 1], fill=C_NAVY)
        # Window sill
        rect_outline(d, wx - 4, wy + wh + 2, wx + ww + 4, wy + wh + 6, C_CREAM_SH)

    # Teal awning / ENTER OFFICE banner above doors
    rect_outline(d, 190, 126, 290, 144, C_TEAL, C_NAVY, width=2)
    d.line([(192, 128), (288, 128)], fill=C_TEAL_LIGHT, width=1)
    d.line([(192, 142), (288, 142)], fill=C_TEAL_DARK, width=1)

    # Double glass entrance doors
    rect_outline(d, 200, 144, 280, 210, C_NAVY, C_NAVY, width=2)
    # Left & right door panels
    d.rectangle([204, 148, 238, 208], fill=C_DOOR_GLASS)
    d.rectangle([242, 148, 276, 208], fill=C_DOOR_GLASS)
    # Reflections
    d.polygon([(206, 152), (218, 152), (206, 178)], fill=C_DOOR_GLASS_HI)
    d.polygon([(244, 152), (256, 152), (244, 178)], fill=C_DOOR_GLASS_HI)
    # Gold handles
    d.rectangle([233, 176, 236, 184], fill=C_GOLD)
    d.rectangle([244, 176, 247, 184], fill=C_GOLD)
    # Entrance concrete steps
    rect_outline(d, 194, 208, 286, 214, C_GRAY_HI)

    # Potted plants flanking entrance (matching mockup)
    draw_potted_plant(d, 148, 210, scale=2)
    draw_potted_plant(d, 332, 210, scale=2)

    save_img(img, "Environment/sideview_hq_backdrop.png")

    # Door open overlay (for entrance transition animation)
    door_img, dd = new_img(84, 68)
    rect_outline(dd, 2, 2, 82, 66, C_NAVY)
    # Warm glowing interior cream lobby visible when doors slide open
    dd.rectangle([16, 4, 68, 64], fill=C_CREAM_HI)
    dd.rectangle([20, 8, 64, 60], fill=C_CREAM)
    # Slid-open glass doors on edges
    dd.rectangle([4, 4, 16, 64], fill=C_DOOR_GLASS)
    dd.rectangle([68, 4, 80, 64], fill=C_DOOR_GLASS)
    save_img(door_img, "Environment/door_open_overlay.png")

    # Drifting clouds for ambient side-view movement
    for name, cw, ch in [("cloud_small.png", 44, 18), ("cloud_large.png", 68, 24)]:
        cimg, cd = new_img(cw, ch)
        cd.ellipse([2, ch // 3, cw // 2, ch - 2], fill=C_WHITE)
        cd.ellipse([cw // 4, 2, cw * 3 // 4, ch - 2], fill=C_WHITE)
        cd.ellipse([cw // 2, ch // 3, cw - 2, ch - 2], fill=C_WHITE)
        cd.rectangle([cw // 6, ch - 6, cw * 5 // 6, ch - 2], fill=(230, 240, 236, 255))
        save_img(cimg, f"Environment/{name}")


def generate_lobby_tileset() -> None:
    """8x2 grid of 32x32 tiles = 256x64 tileset for the Top-Down Career Fair Lobby."""
    T = 32
    img, d = new_img(T * 8, T * 2)

    def tile_box(col, row):
        return col * T, row * T

    # Tile 0: Cream floor tile A (warm tiled grid matching mockup)
    x, y = tile_box(0, 0)
    d.rectangle([x, y, x + T - 1, y + T - 1], fill=C_CREAM)
    d.rectangle([x, y, x + T - 1, y + T - 1], outline=C_CREAM_LINE)
    d.point([(x + 4, y + 4), (x + 24, y + 18)], fill=C_CREAM_HI)

    # Tile 1: Cream floor tile B (subtle alternating tint)
    x, y = tile_box(1, 0)
    d.rectangle([x, y, x + T - 1, y + T - 1], fill=(229, 220, 200, 255))
    d.rectangle([x, y, x + T - 1, y + T - 1], outline=C_CREAM_LINE)
    d.point([(x + 12, y + 8), (x + 26, y + 25)], fill=C_CREAM_HI)

    # Tile 2: Hallway warm carpet runner
    x, y = tile_box(2, 0)
    d.rectangle([x, y, x + T - 1, y + T - 1], fill=(214, 204, 184, 255))
    d.rectangle([x + 2, y + 2, x + T - 3, y + T - 3], outline=(196, 184, 162, 255))

    # Tile 3: Dark navy outer wall top
    x, y = tile_box(3, 0)
    d.rectangle([x, y, x + T - 1, y + T - 1], fill=C_NAVY)
    d.rectangle([x, y + T - 8, x + T - 1, y + T - 1], fill=C_NAVY_MID)
    d.line([(x, y + T - 1), (x + T - 1, y + T - 1)], fill=C_WOOD_SH)

    # Tile 4: Office interior upper wall (wainscoting cream + wood baseboard)
    x, y = tile_box(4, 0)
    d.rectangle([x, y, x + T - 1, y + 18], fill=C_CREAM_SH)
    d.rectangle([x, y + 18, x + T - 1, y + 26], fill=C_WOOD)
    d.rectangle([x, y + 26, x + T - 1, y + T - 1], fill=C_WOOD_SH)
    d.line([(x, y), (x + T - 1, y)], fill=C_NAVY, width=2)
    d.line([(x, y + T - 1), (x + T - 1, y + T - 1)], fill=C_NAVY)

    # Tile 5: Booth partition horizontal wall
    x, y = tile_box(5, 0)
    d.rectangle([x, y, x + T - 1, y + T - 1], fill=C_CREAM)
    rect_outline(d, x, y + 10, x + T - 1, y + 22, C_GRAY_HI)
    d.rectangle([x, y + 18, x + T - 1, y + 21], fill=C_GRAY_SH)

    # Tile 6: Teal entrance mat
    x, y = tile_box(6, 0)
    d.rectangle([x, y, x + T - 1, y + T - 1], fill=C_CREAM)
    rect_outline(d, x + 2, y + 4, x + T - 3, y + T - 5, C_TEAL)
    d.rectangle([x + 5, y + 7, x + T - 6, y + T - 8], outline=C_MINT)

    # Tile 7: Wood floor accent (inside booths)
    x, y = tile_box(7, 0)
    d.rectangle([x, y, x + T - 1, y + T - 1], fill=(224, 212, 188, 255))
    for py in range(0, T, 8):
        d.line([(x, y + py), (x + T - 1, y + py)], fill=(208, 194, 168, 255))
    d.line([(x + 14, y), (x + 14, y + 8)], fill=(208, 194, 168, 255))
    d.line([(x + 24, y + 16), (x + 24, y + 24)], fill=(208, 194, 168, 255))

    # Row 1: Five subtle tinted booth floor tiles (index 8..12)
    for idx, key in enumerate(["software", "cyber", "data", "cloud", "project"]):
        x, y = tile_box(idx, 1)
        base, hi, _ = BOOTH_COLORS[key]
        # Blend 14% booth accent into cream floor for cozy cohesive booths
        blended = (
            int(C_CREAM[0] * 0.86 + hi[0] * 0.14),
            int(C_CREAM[1] * 0.86 + hi[1] * 0.14),
            int(C_CREAM[2] * 0.86 + hi[2] * 0.14),
            255,
        )
        grout = (max(0, blended[0] - 14), max(0, blended[1] - 14), max(0, blended[2] - 14), 255)
        d.rectangle([x, y, x + T - 1, y + T - 1], fill=blended, outline=grout)

    save_img(img, "Tilesets/lobby_tileset.png")


def generate_props() -> None:
    """Crisp pixel-art office furniture and booth-specific props."""

    # 1. Central Welcome Desk (96x48)
    img, d = new_img(96, 48)
    d.rectangle([4, 42, 92, 47], fill=C_SHADOW)
    rect_outline(d, 4, 8, 92, 42, C_WOOD, C_NAVY, width=2)
    d.rectangle([6, 10, 90, 17], fill=C_WOOD_HI)
    d.rectangle([6, 35, 90, 40], fill=C_WOOD_SH)
    # Recessed front panel + dark navy plaque
    rect_outline(d, 18, 21, 78, 35, C_TEAL_DARK)
    d.rectangle([20, 23, 76, 33], fill=C_TEAL)
    # Small computer monitor on left + brochure stand on right
    rect_outline(d, 10, 2, 26, 13, C_NAVY_MID)
    d.rectangle([12, 4, 24, 11], fill=C_MINT)
    rect_outline(d, 74, 4, 86, 13, C_CREAM_HI)
    d.rectangle([76, 6, 84, 11], fill=C_GOLD)
    save_img(img, "Props/welcome_desk.png")

    # 2. Five Role-Specific Booth Desks (64x40 each)
    for role_key, (col, hi, sh) in BOOTH_COLORS.items():
        img, d = new_img(64, 40)
        d.rectangle([3, 34, 61, 39], fill=C_SHADOW)
        rect_outline(d, 3, 12, 61, 35, C_WOOD, C_NAVY, width=2)
        d.rectangle([5, 14, 59, 19], fill=C_WOOD_HI)
        d.rectangle([5, 29, 59, 33], fill=C_WOOD_SH)
        # Front role accent trim strip
        d.rectangle([7, 23, 57, 28], fill=col, outline=C_NAVY)

        # Monitor & role-specific desktop props
        if role_key == "software":
            # Dual code monitors + mug
            rect_outline(d, 10, 2, 32, 16, C_NAVY)
            d.rectangle([12, 4, 30, 14], fill=C_NAVY_MID)
            # Colorful code lines
            d.line([(14, 6), (24, 6)], fill=C_MINT)
            d.line([(16, 9), (28, 9)], fill=C_GOLD_HI)
            d.line([(14, 12), (22, 12)], fill=hi)
            rect_outline(d, 35, 4, 52, 16, C_NAVY)
            d.rectangle([37, 6, 50, 14], fill=C_NAVY_MID)
            d.line([(39, 8), (48, 8)], fill=C_TEAL_LIGHT)
            d.line([(39, 11), (45, 11)], fill=C_WHITE)
            rect_outline(d, 54, 11, 59, 17, C_CREAM_HI)  # coffee mug
        elif role_key == "cyber":
            # Security shield monitor + alert indicator
            rect_outline(d, 12, 2, 38, 16, C_NAVY)
            d.rectangle([14, 4, 36, 14], fill=(22, 44, 38, 255))
            d.polygon([(25, 5), (30, 7), (29, 12), (25, 14), (21, 12), (20, 7)], fill=C_MINT)
            rect_outline(d, 42, 6, 54, 16, C_NAVY)
            d.rectangle([44, 8, 52, 14], fill=C_TEAL_DARK)
            d.rectangle([46, 10, 50, 12], fill=C_GOLD_HI)  # safe amber alert dot
        elif role_key == "data":
            # Chart monitor + clipboard
            rect_outline(d, 10, 2, 36, 16, C_NAVY)
            d.rectangle([12, 4, 34, 14], fill=C_CREAM_HI)
            # Bar chart bars
            d.rectangle([15, 9, 18, 13], fill=BOOTH_COLORS["software"][0])
            d.rectangle([20, 6, 23, 13], fill=C_TEAL)
            d.rectangle([25, 8, 28, 13], fill=C_GOLD)
            d.rectangle([30, 5, 33, 13], fill=BOOTH_COLORS["project"][0])
            rect_outline(d, 41, 8, 55, 17, C_WHITE)
            d.line([(43, 11), (53, 11)], fill=C_GRAY_DARK)
            d.line([(43, 14), (50, 14)], fill=C_GRAY_DARK)
        elif role_key == "cloud":
            # Cloud dashboard monitor + mini server tower
            rect_outline(d, 8, 3, 34, 16, C_NAVY)
            d.rectangle([10, 5, 32, 14], fill=C_NAVY_MID)
            d.ellipse([15, 7, 25, 12], fill=C_WHITE)
            d.ellipse([20, 6, 28, 12], fill=C_WHITE)
            rect_outline(d, 40, 1, 56, 17, C_NAVY_MID)
            for sy in (4, 8, 12):
                d.rectangle([42, sy, 54, sy + 2], fill=C_NAVY)
                d.point([(44, sy + 1), (47, sy + 1)], fill=C_TEAL_LIGHT)
                d.point([(52, sy + 1)], fill=C_GOLD_HI)
        elif role_key == "project":
            # Mini Kanban board stand + laptop
            rect_outline(d, 8, 1, 34, 16, C_CREAM_HI)
            d.line([(16, 2), (16, 15)], fill=C_GRAY_SH)
            d.line([(25, 2), (25, 15)], fill=C_GRAY_SH)
            d.rectangle([10, 4, 14, 7], fill=C_GOLD)
            d.rectangle([10, 9, 14, 12], fill=BOOTH_COLORS["software"][1])
            d.rectangle([18, 4, 23, 7], fill=C_MINT)
            d.rectangle([27, 4, 32, 7], fill=BOOTH_COLORS["project"][1])
            rect_outline(d, 39, 6, 55, 16, C_GRAY_DARK)
            d.rectangle([41, 8, 53, 14], fill=C_MINT)

        save_img(img, f"Props/booth_desk_{role_key}.png")

    # 3. Potted Plant Tall (32x48)
    img, d = new_img(32, 48)
    draw_potted_plant(d, 16, 44, scale=1)
    # Taller top crown for indoor ficus
    d.ellipse([8, 8, 24, 24], fill=C_LEAF, outline=C_NAVY)
    d.ellipse([10, 6, 20, 16], fill=C_LEAF_HI)
    save_img(img, "Props/prop_plant_tall.png")

    # 4. Bookshelf (48x48)
    img, d = new_img(48, 48)
    d.rectangle([3, 43, 45, 47], fill=C_SHADOW)
    rect_outline(d, 3, 2, 45, 44, C_WOOD, C_NAVY, width=2)
    d.rectangle([5, 4, 43, 7], fill=C_WOOD_HI)
    book_cols = [BOOTH_COLORS["software"][0], C_TEAL, BOOTH_COLORS["project"][0], C_GOLD, BOOTH_COLORS["cyber"][0], C_POT]
    for shelf_y in (9, 21, 33):
        d.rectangle([6, shelf_y, 42, shelf_y + 9], fill=C_WOOD_DARK)
        bx = 7
        for i in range(6):
            bw = 5
            if bx + bw > 41:
                break
            bh = 8 if i % 2 == 0 else 7
            d.rectangle([bx, shelf_y + (9 - bh), bx + bw - 1, shelf_y + 8], fill=book_cols[(i + shelf_y) % len(book_cols)], outline=C_NAVY)
            bx += bw + 1
    save_img(img, "Props/prop_bookshelf.png")

    # 5. Filing Cabinet (32x44)
    img, d = new_img(32, 44)
    d.rectangle([4, 39, 28, 43], fill=C_SHADOW)
    rect_outline(d, 4, 4, 28, 40, C_GRAY, C_NAVY, width=2)
    d.rectangle([6, 6, 26, 9], fill=C_GRAY_HI)
    for dy in (12, 21, 30):
        rect_outline(d, 7, dy, 25, dy + 7, C_GRAY_HI)
        d.rectangle([13, dy + 2, 19, dy + 4], fill=C_NAVY_MID)
    save_img(img, "Props/prop_filing_cabinet.png")

    # 6. Water Cooler (28x48)
    img, d = new_img(28, 48)
    d.rectangle([5, 43, 23, 47], fill=C_SHADOW)
    rect_outline(d, 6, 20, 22, 44, C_CREAM_HI, C_NAVY, width=2)
    d.rectangle([10, 24, 18, 30], fill=C_GRAY_SH)
    d.point([(12, 26)], fill=(196, 72, 72, 255))
    d.point([(16, 26)], fill=BOOTH_COLORS["software"][0])
    # Blue water jug on top
    rect_outline(d, 7, 4, 21, 20, (132, 192, 218, 255), C_NAVY, width=1)
    d.rectangle([9, 6, 13, 18], fill=(184, 226, 242, 255))
    save_img(img, "Props/prop_water_cooler.png")

    # 7. Office Chair (24x28)
    img, d = new_img(24, 28)
    d.ellipse([4, 21, 20, 26], fill=C_SHADOW)
    rect_outline(d, 5, 4, 19, 16, C_NAVY_MID, C_NAVY, width=1)
    d.rectangle([7, 6, 17, 13], fill=BOOTH_COLORS["software"][0])
    rect_outline(d, 4, 15, 20, 22, C_NAVY_MID, C_NAVY, width=1)
    save_img(img, "Props/prop_chair_office.png")

    # 8. Entrance Floor Indicator Mat (64x24)
    img, d = new_img(64, 24)
    rect_outline(d, 2, 2, 62, 22, C_NAVY, C_NAVY, width=2)
    d.rectangle([4, 4, 60, 20], outline=C_TEAL_LIGHT)
    # Upward pixel arrow indicating walk into lobby
    d.polygon([(32, 6), (38, 12), (34, 12), (34, 18), (30, 18), (30, 12), (26, 12)], fill=C_MINT)
    save_img(img, "Props/prop_floor_mat.png")


def _draw_topdown_character(
    d: ImageDraw.ImageDraw,
    ox: int,
    oy: int,
    direction: str,
    step_frame: int,
    shirt_col,
    shirt_hi,
    pants_col,
    skin_ramp,
    hair_ramp,
    accent_tie=None,
):
    """Draw a charming 32x32 RPG character (matching Stardew/Pokemon indoor proportions)."""
    skin, skin_hi, skin_sh = skin_ramp
    hair, hair_hi = hair_ramp
    bob = -1 if step_frame in (1, 3) else 0

    # Ground contact shadow
    d.ellipse([ox + 8, oy + 26, ox + 24, oy + 31], fill=C_SHADOW)

    # Legs / shoes with walk stride
    l_off = -1 if step_frame == 1 else (1 if step_frame == 3 else 0)
    r_off = -l_off
    if direction in ("down", "up"):
        rect_outline(d, ox + 10, oy + 21 + l_off, ox + 15, oy + 28 + l_off, pants_col)
        rect_outline(d, ox + 17, oy + 21 + r_off, ox + 22, oy + 28 + r_off, pants_col)
        d.rectangle([ox + 11, oy + 26 + l_off, ox + 14, oy + 27 + l_off], fill=C_NAVY)
        d.rectangle([ox + 18, oy + 26 + r_off, ox + 21, oy + 27 + r_off], fill=C_NAVY)
    else:
        # Side stride
        rect_outline(d, ox + 12 + l_off, oy + 21, ox + 17 + l_off, oy + 28, pants_col)
        rect_outline(d, ox + 14 + r_off, oy + 21, ox + 19 + r_off, oy + 28, pants_col)

    # Torso / shirt
    rect_outline(d, ox + 9, oy + 13 + bob, ox + 23, oy + 22 + bob, shirt_col)
    d.rectangle([ox + 10, oy + 14 + bob, ox + 15, oy + 18 + bob], fill=shirt_hi)
    if accent_tie and direction == "down":
        d.rectangle([ox + 15, oy + 15 + bob, ox + 17, oy + 21 + bob], fill=accent_tie)

    # Arms
    arm_l = 1 if step_frame == 1 else (-1 if step_frame == 3 else 0)
    if direction in ("down", "up"):
        rect_outline(d, ox + 6, oy + 14 + bob + arm_l, ox + 9, oy + 21 + bob + arm_l, shirt_col)
        rect_outline(d, ox + 23, oy + 14 + bob - arm_l, ox + 26, oy + 21 + bob - arm_l, shirt_col)
        d.rectangle([ox + 7, oy + 19 + bob + arm_l, ox + 8, oy + 20 + bob + arm_l], fill=skin)
        d.rectangle([ox + 24, oy + 19 + bob - arm_l, ox + 25, oy + 20 + bob - arm_l], fill=skin)
    else:
        rect_outline(d, ox + 13 + arm_l, oy + 14 + bob, ox + 18 + arm_l, oy + 21 + bob, shirt_hi)

    # Head
    rect_outline(d, ox + 9, oy + 3 + bob, ox + 23, oy + 14 + bob, skin)
    d.rectangle([ox + 10, oy + 4 + bob, ox + 14, oy + 10 + bob], fill=skin_hi)
    d.rectangle([ox + 10, oy + 12 + bob, ox + 22, oy + 13 + bob], fill=skin_sh)

    # Hair & face per direction
    if direction == "down":
        rect_outline(d, ox + 8, oy + 2 + bob, ox + 24, oy + 7 + bob, hair)
        d.rectangle([ox + 10, oy + 3 + bob, ox + 18, oy + 5 + bob], fill=hair_hi)
        # Eyes
        d.rectangle([ox + 12, oy + 9 + bob, ox + 13, oy + 11 + bob], fill=C_NAVY)
        d.rectangle([ox + 19, oy + 9 + bob, ox + 20, oy + 11 + bob], fill=C_NAVY)
        d.point([(ox + 12, oy + 9 + bob), (ox + 19, oy + 9 + bob)], fill=C_WHITE)
    elif direction == "up":
        rect_outline(d, ox + 8, oy + 2 + bob, ox + 24, oy + 12 + bob, hair)
        d.rectangle([ox + 10, oy + 4 + bob, ox + 20, oy + 7 + bob], fill=hair_hi)
    elif direction == "right":
        rect_outline(d, ox + 8, oy + 2 + bob, ox + 23, oy + 7 + bob, hair)
        d.rectangle([ox + 8, oy + 5 + bob, ox + 12, oy + 11 + bob], fill=hair)
        d.rectangle([ox + 19, oy + 9 + bob, ox + 20, oy + 11 + bob], fill=C_NAVY)
    elif direction == "left":
        rect_outline(d, ox + 9, oy + 2 + bob, ox + 24, oy + 7 + bob, hair)
        d.rectangle([ox + 20, oy + 5 + bob, ox + 24, oy + 11 + bob], fill=hair)
        d.rectangle([ox + 12, oy + 9 + bob, ox + 13, oy + 11 + bob], fill=C_NAVY)


def _draw_portrait(rel_path: str, bg_col, shirt_col, shirt_hi, skin_ramp, hair_ramp, accent=None, glasses=False):
    """64x64 close-up pixel-art dialogue portrait."""
    img, d = new_img(64, 64, bg_col)
    skin, skin_hi, skin_sh = skin_ramp
    hair, hair_hi = hair_ramp

    # Subtle diagonal stripe background + crisp border
    d.rectangle([0, 0, 63, 63], outline=C_NAVY, width=2)
    d.rectangle([3, 3, 60, 60], outline=C_CREAM_HI, width=1)

    # Shoulders / outfit
    rect_outline(d, 10, 44, 54, 61, shirt_col, C_NAVY, width=2)
    d.rectangle([14, 46, 28, 59], fill=shirt_hi)
    if accent:
        d.polygon([(29, 45), (35, 45), (34, 60), (30, 60)], fill=accent)

    # Neck
    rect_outline(d, 26, 38, 38, 46, skin_sh)

    # Face
    rect_outline(d, 18, 14, 46, 42, skin, C_NAVY, width=2)
    d.rectangle([20, 18, 28, 34], fill=skin_hi)
    d.rectangle([20, 38, 44, 40], fill=skin_sh)

    # Hair
    rect_outline(d, 15, 8, 49, 22, hair, C_NAVY, width=2)
    d.rectangle([16, 18, 20, 30], fill=hair)
    d.rectangle([44, 18, 48, 30], fill=hair)
    d.rectangle([20, 11, 36, 15], fill=hair_hi)

    # Expressive eyes & warm smile
    d.rectangle([24, 25, 27, 29], fill=C_NAVY)
    d.rectangle([37, 25, 40, 29], fill=C_NAVY)
    d.point([(25, 26), (38, 26)], fill=C_WHITE)
    if glasses:
        d.rectangle([22, 24, 29, 30], outline=C_NAVY_MID, width=1)
        d.rectangle([35, 24, 42, 30], outline=C_NAVY_MID, width=1)
        d.line([(29, 27), (35, 27)], fill=C_NAVY_MID)
    # Warm smile
    d.line([(28, 35), (36, 35)], fill=C_NAVY, width=1)
    d.point([(27, 34), (37, 34)], fill=C_NAVY)

    save_img(img, rel_path)


def generate_characters_and_npcs() -> None:
    # 1. Player Top-Down Sheet: 4 cols (frames) x 4 rows (Down, Up, Left, Right) = 128x128
    img, d = new_img(128, 128)
    for row, direction in enumerate(["down", "up", "left", "right"]):
        for col in range(4):
            _draw_topdown_character(
                d, col * 32, row * 32, direction, col,
                C_TEAL, C_TEAL_LIGHT, C_NAVY_MID, SKIN_WARM, HAIR_DARK, accent_tie=C_GOLD
            )
    save_img(img, "Characters/player_sheet.png")

    # 2. Player Side-View Sheet (4 frames of 32x40 = 128x40)
    sv_img, sv_d = new_img(128, 40)
    for col in range(4):
        _draw_topdown_character(
            sv_d, col * 32, 6, "right", col,
            C_TEAL, C_TEAL_LIGHT, C_NAVY_MID, SKIN_WARM, HAIR_DARK
        )
    save_img(sv_img, "Characters/player_sideview_sheet.png")

    # Player Portrait
    _draw_portrait("Characters/portrait_player.png", C_MINT, C_TEAL, C_TEAL_LIGHT, SKIN_WARM, HAIR_DARK, accent=C_GOLD)

    # 3. Five Employer NPCs + Receptionist (2-frame idle sheets 64x32 + 64x64 portraits)
    npc_specs = [
        ("npc_marco", BOOTH_COLORS["software"][0], BOOTH_COLORS["software"][1], C_NAVY_MID, SKIN_MORENA, HAIR_DARK, C_CREAM_HI, False),
        ("npc_ana",   BOOTH_COLORS["cyber"][0],    BOOTH_COLORS["cyber"][1],    C_NAVY,     SKIN_WARM,   HAIR_BROWN, C_GOLD, True),
        ("npc_paolo", BOOTH_COLORS["data"][0],     BOOTH_COLORS["data"][1],     C_NAVY_MID, SKIN_LIGHT,  HAIR_DARK, C_TEAL, True),
        ("npc_bea",   BOOTH_COLORS["cloud"][0],    BOOTH_COLORS["cloud"][1],    C_NAVY,     SKIN_MORENA, HAIR_CHESTNUT, C_CREAM_HI, False),
        ("npc_joy",   BOOTH_COLORS["project"][0],  BOOTH_COLORS["project"][1],  C_NAVY_MID, SKIN_WARM,   HAIR_DARK, C_GOLD_HI, False),
        ("npc_welcome", C_TEAL_DARK,               C_TEAL,                      C_NAVY,     SKIN_LIGHT,  HAIR_BROWN, C_CREAM_HI, False),
    ]
    for name, shirt, shirt_hi, pants, skin, hair, tie, glasses in npc_specs:
        n_img, n_d = new_img(64, 32)
        _draw_topdown_character(n_d, 0, 0, "down", 0, shirt, shirt_hi, pants, skin, hair, accent_tie=tie)
        # Frame 2 subtle breathing bob
        _draw_topdown_character(n_d, 32, 0, "down", 1, shirt, shirt_hi, pants, skin, hair, accent_tie=tie)
        save_img(n_img, f"NPCs/{name}_sheet.png")

        # Close-up portrait
        short_id = name.replace("npc_", "")
        _draw_portrait(f"NPCs/portrait_{short_id}.png", C_CREAM, shirt, shirt_hi, skin, hair, accent=tie, glasses=glasses)


def generate_interview_room() -> None:
    """480x270 pixel-art Interview Room closely matching Group 2 Presentation p.1 bottom mockup."""
    W, H = 480, 270
    img, d = new_img(W, H, C_CREAM)

    # Floor (cool soft office tiles)
    d.rectangle([0, 198, W, H], fill=C_GRAY)
    for fx in range(0, W, 32):
        d.line([(fx, 198), (fx, H)], fill=C_GRAY_SH)
    for fy in range(198, H, 20):
        d.line([(0, fy), (W, fy)], fill=C_GRAY_SH)
    # Wood baseboard
    rect_outline(d, 0, 190, W, 200, C_WOOD_SH)
    # Wall panel subtle vertical wainscoting
    for wx in range(0, W, 48):
        d.line([(wx, 34), (wx, 190)], fill=C_CREAM_LINE)

    # Top dark navy room header fascia
    d.rectangle([0, 0, W, 34], fill=C_NAVY)
    d.line([(0, 34), (W, 34)], fill=C_TEAL, width=2)

    # Left window showing calm city skyline (matching mockup)
    rect_outline(d, 22, 52, 98, 126, C_GLASS, C_NAVY, width=2)
    d.rectangle([24, 54, 96, 98], fill=C_SKY)
    for bx, bw, bh in [(28, 16, 36), (48, 14, 48), (66, 22, 42)]:
        d.rectangle([bx, 124 - bh, bx + bw, 124], fill=C_GRAY_SH)
    d.rectangle([59, 54, 61, 124], fill=C_NAVY)
    d.rectangle([24, 88, 96, 90], fill=C_NAVY)

    # Potted plant bottom-left (matching mockup)
    draw_potted_plant(d, 48, 212, scale=2)

    # Right bookshelf with binders & storage box (matching mockup)
    rect_outline(d, 384, 108, 458, 212, C_WOOD, C_NAVY, width=2)
    for sy in (116, 148, 180):
        d.rectangle([390, sy, 452, sy + 24], fill=C_WOOD_DARK)
    # Top binders
    for i, bx in enumerate(range(394, 446, 10)):
        c = BOOTH_COLORS["software"][0] if i % 2 == 0 else C_TEAL
        rect_outline(d, bx, 118, bx + 8, 139, c)
    # Middle archive box
    rect_outline(d, 398, 154, 444, 171, C_CREAM_HI)
    d.rectangle([416, 159, 426, 163], fill=C_NAVY_MID)
    # Bottom binders
    for i, bx in enumerate(range(394, 446, 10)):
        c = BOOTH_COLORS["project"][0] if i % 2 == 0 else BOOTH_COLORS["cyber"][0]
        rect_outline(d, bx, 182, bx + 8, 203, c)

    # Role poster frame on right wall
    rect_outline(d, 398, 52, 448, 94, C_CREAM_HI, C_NAVY, width=2)
    rect_outline(d, 406, 60, 440, 82, BOOTH_COLORS["software"][0])

    # Central Interview Desk + Chairs + Monitor (matching mockup)
    # Left student chair & Right employer chair
    rect_outline(d, 118, 168, 156, 224, BOOTH_COLORS["software"][2], C_NAVY, width=2)
    rect_outline(d, 324, 168, 362, 224, BOOTH_COLORS["software"][2], C_NAVY, width=2)

    # Wooden desk in center
    d.rectangle([160, 222, 326, 230], fill=C_SHADOW)
    rect_outline(d, 162, 168, 318, 224, C_WOOD, C_NAVY, width=2)
    d.rectangle([164, 170, 316, 178], fill=C_WOOD_HI)
    d.rectangle([164, 214, 316, 222], fill=C_WOOD_SH)

    # Desk monitor + pencil cup + tiny succulent
    rect_outline(d, 218, 132, 266, 164, C_NAVY, C_NAVY, width=2)
    d.rectangle([222, 136, 262, 160], fill=BOOTH_COLORS["software"][0])
    d.rectangle([236, 164, 248, 170], fill=C_NAVY_MID)
    rect_outline(d, 194, 152, 208, 168, C_GOLD)
    rect_outline(d, 274, 156, 290, 168, C_POT)
    d.ellipse([273, 146, 291, 159], fill=C_LEAF, outline=C_NAVY)

    # Seated student silhouette on left (teal shirt, facing right)
    rect_outline(d, 132, 148, 158, 188, C_TEAL, C_NAVY, width=2)
    rect_outline(d, 134, 122, 158, 148, SKIN_WARM[0], C_NAVY, width=2)
    rect_outline(d, 132, 118, 159, 130, HAIR_DARK[0], C_NAVY, width=2)
    d.rectangle([152, 134, 154, 138], fill=C_NAVY)

    # Seated employer NPC silhouette on right (white shirt/blazer, facing left)
    rect_outline(d, 322, 148, 348, 188, C_CREAM_HI, C_NAVY, width=2)
    rect_outline(d, 322, 122, 346, 148, SKIN_MORENA[0], C_NAVY, width=2)
    rect_outline(d, 321, 118, 348, 130, HAIR_DARK[0], C_NAVY, width=2)
    d.rectangle([326, 134, 328, 138], fill=C_NAVY)

    save_img(img, "Environment/interview_room_bg.png")


def generate_ui_and_badges() -> None:
    """Crisp pixel-art 9-slice UI panels, buttons, icons, and badges."""

    def make_panel(name: str, fill, border, hi, sh, size=32):
        img, d = new_img(size, size)
        d.rectangle([0, 0, size - 1, size - 1], fill=border)
        d.rectangle([2, 2, size - 3, size - 3], fill=fill)
        d.line([(2, 2), (size - 3, 2)], fill=hi)
        d.line([(2, 2), (2, size - 3)], fill=hi)
        d.line([(2, size - 3), (size - 3, size - 3)], fill=sh)
        d.line([(size - 3, 2), (size - 3, size - 3)], fill=sh)
        # Pixel corner dots
        for cx, cy in [(4, 4), (size - 5, 4), (4, size - 5), (size - 5, size - 5)]:
            d.point([(cx, cy)], fill=sh)
        save_img(img, f"UI/{name}")

    make_panel("ui_panel_cream.png", C_CREAM, C_NAVY, C_CREAM_HI, C_CREAM_SH)
    make_panel("ui_panel_dark.png", C_NAVY, C_TEAL_LIGHT, C_NAVY_MID, (10, 20, 28, 255))
    make_panel("ui_button_teal.png", C_TEAL, C_NAVY, C_TEAL_LIGHT, C_TEAL_DARK)
    make_panel("ui_button_cream.png", C_CREAM_HI, C_NAVY, C_WHITE, C_CREAM_SH)
    make_panel("ui_button_dark.png", C_NAVY_MID, C_NAVY, BOOTH_COLORS["software"][0], C_NAVY)
    make_panel("ui_prompt_bubble.png", C_WHITE, C_NAVY, C_WHITE, C_MINT, size=24)

    # Pixel badges (32x32)
    def make_badge(name: str, ribbon_col, inner_col, glyph: str):
        img, d = new_img(32, 32)
        # Ribbon tails
        d.polygon([(8, 20), (14, 20), (14, 30), (11, 27), (8, 30)], fill=ribbon_col, outline=C_NAVY)
        d.polygon([(18, 20), (24, 20), (24, 30), (21, 27), (18, 30)], fill=ribbon_col, outline=C_NAVY)
        # Gold medal circle
        d.ellipse([5, 3, 27, 25], fill=C_GOLD, outline=C_NAVY, width=2)
        d.ellipse([8, 6, 24, 22], fill=inner_col, outline=C_GOLD_SH)
        if glyph == "star":
            d.polygon([(16, 8), (18, 13), (22, 13), (19, 16), (20, 20), (16, 17), (12, 20), (13, 16), (10, 13), (14, 13)], fill=C_GOLD_HI)
        elif glyph == "compass":
            d.polygon([(16, 8), (19, 14), (16, 20), (13, 14)], fill=C_WHITE)
            d.polygon([(16, 8), (19, 14), (16, 14)], fill=C_GOLD_HI)
        elif glyph == "check":
            d.line([(11, 14), (15, 18), (21, 10)], fill=C_WHITE, width=2)
        save_img(img, f"UI/{name}")

    make_badge("badge_first_interview.png", BOOTH_COLORS["software"][0], C_TEAL, "star")
    make_badge("badge_career_explorer.png", BOOTH_COLORS["project"][0], BOOTH_COLORS["cloud"][0], "compass")
    make_badge("badge_problem_solver.png", C_TEAL_DARK, BOOTH_COLORS["cyber"][0], "check")

    # Pixel HUD Icons (24x24)
    # XP Star
    img, d = new_img(24, 24)
    d.polygon([(12, 2), (15, 9), (22, 9), (16, 14), (18, 21), (12, 17), (6, 21), (8, 14), (2, 9), (9, 9)], fill=C_GOLD, outline=C_NAVY)
    save_img(img, "UI/icon_xp_star.png")

    # Journal Book
    img, d = new_img(24, 24)
    rect_outline(d, 4, 3, 20, 21, C_WOOD, C_NAVY, width=2)
    d.rectangle([6, 5, 9, 19], fill=C_TEAL)
    d.line([(11, 8), (18, 8)], fill=C_CREAM_HI)
    d.line([(11, 12), (18, 12)], fill=C_CREAM_HI)
    d.line([(11, 16), (16, 16)], fill=C_CREAM_HI)
    save_img(img, "UI/icon_journal.png")

    # Settings Gear
    img, d = new_img(24, 24)
    d.ellipse([4, 4, 20, 20], fill=C_GRAY_HI, outline=C_NAVY, width=2)
    d.ellipse([9, 9, 15, 15], fill=C_NAVY)
    for gx, gy in [(11, 1), (11, 20), (1, 11), (20, 11)]:
        d.rectangle([gx, gy, gx + 2, gy + 2], fill=C_NAVY)
    save_img(img, "UI/icon_settings.png")


def main() -> None:
    ensure_dirs()
    generate_sideview_hq()
    generate_lobby_tileset()
    generate_props()
    generate_characters_and_npcs()
    generate_interview_room()
    generate_ui_and_badges()
    print("Generated all CareerQuest pixel-art assets under:", ART_ROOT)


if __name__ == "__main__":
    main()
