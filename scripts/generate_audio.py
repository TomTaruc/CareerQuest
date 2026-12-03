#!/usr/bin/env python3
"""
CareerQuest Original Retro Audio Synthesizer
Generates warm, low-volume cozy chiptune/lo-fi WAV ambient loop and UI/gameplay SFX.
100% original procedural synthesis owned by CareerQuest (no third-party copyrighted audio).
"""

from __future__ import annotations

import math
import wave
from pathlib import Path

import numpy as np

REPO_ROOT = Path(__file__).resolve().parent.parent
AUDIO_ROOT = REPO_ROOT / "Assets" / "CareerQuest" / "Audio"
SR = 22050  # Compact web-friendly sample rate


def write_wav(rel_name: str, samples: np.ndarray) -> None:
    AUDIO_ROOT.mkdir(parents=True, exist_ok=True)
    clipped = np.clip(samples, -0.95, 0.95)
    pcm = (clipped * 32767.0).astype(np.int16)
    out = AUDIO_ROOT / rel_name
    with wave.open(str(out), "wb") as wf:
        wf.setnchannels(1)
        wf.setsampwidth(2)
        wf.setframerate(SR)
        wf.writeframes(pcm.tobytes())


def note_freq(midi: int) -> float:
    return 440.0 * (2.0 ** ((midi - 69) / 12.0))


def tone(freq: float, dur: float, wave_type: str = "triangle", amp: float = 0.25) -> np.ndarray:
    n = int(SR * dur)
    t = np.linspace(0.0, dur, n, endpoint=False)
    phase = 2.0 * np.pi * freq * t
    if wave_type == "sine":
        sig = np.sin(phase)
    elif wave_type == "square":
        sig = np.sign(np.sin(phase)) * 0.6
    elif wave_type == "triangle":
        sig = 2.0 / np.pi * np.arcsin(np.sin(phase))
    else:
        sig = np.sin(phase)

    # Smooth envelope to eliminate clicks
    atk = max(1, int(0.012 * SR))
    rel = max(1, int(min(dur * 0.35, 0.08) * SR))
    env = np.ones(n, dtype=np.float64)
    if atk < n:
        env[:atk] = np.linspace(0.0, 1.0, atk)
    if rel < n:
        env[-rel:] = np.linspace(1.0, 0.0, rel)
    return sig * env * amp


def generate_bgm_lobby() -> None:
    """Cozy 16-beat warm C-major/A-minor retro office loop (~10.67s seamless loop)."""
    beat = 0.333333  # 90 BPM eighth-note grid
    total_beats = 32
    total_samples = int(round(total_beats * beat * SR))
    mix = np.zeros(total_samples, dtype=np.float64)

    # Cozy warm Rhodes-like triangle chords (Cmaj7 -> Am7 -> Fmaj7 -> G6)
    chords = [
        (0,  [60, 64, 67, 71]),
        (8,  [57, 60, 64, 67]),
        (16, [53, 57, 60, 64]),
        (24, [55, 59, 62, 64]),
    ]
    for start_b, notes in chords:
        pos = int(round(start_b * beat * SR))
        for midi in notes:
            seg = tone(note_freq(midi - 12), 7.6 * beat, "sine", 0.055)
            end = min(total_samples, pos + len(seg))
            mix[pos:end] += seg[: end - pos]

    # Gentle playful melody (soft triangle)
    melody = [
        (0, 72, 2), (2, 76, 2), (4, 79, 2), (6, 76, 2),
        (8, 72, 2), (10, 74, 2), (12, 76, 4),
        (16, 69, 2), (18, 72, 2), (20, 76, 2), (22, 74, 2),
        (24, 71, 2), (26, 74, 2), (28, 72, 4),
    ]
    for start_b, midi, length_b in melody:
        pos = int(round(start_b * beat * SR))
        seg = tone(note_freq(midi), length_b * beat * 0.9, "triangle", 0.09)
        end = min(total_samples, pos + len(seg))
        mix[pos:end] += seg[: end - pos]

    # Subtle bass pulse
    bass = [(0, 48), (4, 55), (8, 45), (12, 52), (16, 41), (20, 48), (24, 43), (28, 50)]
    for start_b, midi in bass:
        pos = int(round(start_b * beat * SR))
        seg = tone(note_freq(midi), 3.2 * beat, "triangle", 0.075)
        end = min(total_samples, pos + len(seg))
        mix[pos:end] += seg[: end - pos]

    write_wav("bgm_lobby.wav", mix)


def generate_sfx() -> None:
    # UI Click (crisp wooden retro pop)
    write_wav("sfx_ui_click.wav", tone(660, 0.055, "triangle", 0.30) + tone(990, 0.055, "sine", 0.14))

    # UI Hover (gentle high tick)
    write_wav("sfx_ui_hover.wav", tone(880, 0.032, "sine", 0.14))

    # Dialogue Blip
    write_wav("sfx_dialogue_blip.wav", tone(520, 0.045, "triangle", 0.18))

    # Soft Footstep
    n = int(SR * 0.05)
    t = np.linspace(0.0, 0.05, n, endpoint=False)
    step = np.sin(2.0 * np.pi * (140 - 60 * t / 0.05) * t) * np.exp(-t * 55) * 0.18
    write_wav("sfx_footstep.wav", step)

    # Door Open (cozy sliding chime)
    door = np.concatenate([
        tone(note_freq(64), 0.10, "triangle", 0.22),
        tone(note_freq(69), 0.12, "triangle", 0.22),
        tone(note_freq(76), 0.20, "sine", 0.24),
    ])
    write_wav("sfx_door_open.wav", door)

    # XP Chime (bright ascending triad)
    xp = np.concatenate([
        tone(note_freq(72), 0.09, "triangle", 0.24),
        tone(note_freq(76), 0.09, "triangle", 0.24),
        tone(note_freq(79), 0.16, "triangle", 0.26),
    ])
    write_wav("sfx_xp_chime.wav", xp)

    # Badge Unlock (warm celebratory fanfare)
    badge = np.concatenate([
        tone(note_freq(72), 0.10, "triangle", 0.26),
        tone(note_freq(76), 0.10, "triangle", 0.26),
        tone(note_freq(79), 0.10, "triangle", 0.26),
        tone(note_freq(84), 0.28, "triangle", 0.30),
    ])
    write_wav("sfx_badge_unlock.wav", badge)

    # Mission Complete
    mission = np.concatenate([
        tone(note_freq(67), 0.10, "triangle", 0.24),
        tone(note_freq(72), 0.10, "triangle", 0.24),
        tone(note_freq(76), 0.12, "triangle", 0.26),
        tone(note_freq(79), 0.12, "triangle", 0.26),
        tone(note_freq(84), 0.32, "sine", 0.28),
    ])
    write_wav("sfx_mission_complete.wav", mission)


def main() -> None:
    generate_bgm_lobby()
    generate_sfx()
    print("Generated original CareerQuest WAV audio under:", AUDIO_ROOT)


if __name__ == "__main__":
    main()
