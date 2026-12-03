using System.Collections.Generic;
using UnityEngine;

namespace CareerQuest.Core
{
    /// <summary>
    /// Manages looping cozy office BGM and pixel-art UI/gameplay sound effects.
    /// Completely optional: game remains 100% playable when muted.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private AudioSource _bgmSource;
        private AudioSource _sfxSource;
        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();

        public float MusicVolume { get; private set; } = 0.35f;
        public float SfxVolume { get; private set; } = 0.75f;
        public bool IsMuted { get; private set; }

        public void Initialize(UserSettingsData settings)
        {
            if (_bgmSource == null)
            {
                _bgmSource = gameObject.AddComponent<AudioSource>();
                _bgmSource.loop = true;
                _bgmSource.playOnAwake = false;
            }
            if (_sfxSource == null)
            {
                _sfxSource = gameObject.AddComponent<AudioSource>();
                _sfxSource.loop = false;
                _sfxSource.playOnAwake = false;
            }

            LoadClips();
            ApplySettings(settings);
        }

        private void LoadClips()
        {
            string[] names =
            {
                "bgm_lobby",
                "sfx_ui_click",
                "sfx_ui_hover",
                "sfx_dialogue_blip",
                "sfx_door_open",
                "sfx_footstep",
                "sfx_xp_chime",
                "sfx_badge_unlock",
                "sfx_mission_complete"
            };

            foreach (string name in names)
            {
                AudioClip clip = Resources.Load<AudioClip>("Audio/" + name);
                if (clip != null)
                {
                    _clips[name] = clip;
                }
            }
        }

        public void ApplySettings(UserSettingsData settings)
        {
            if (settings == null) return;
            MusicVolume = Mathf.Clamp01(settings.musicVolume);
            SfxVolume = Mathf.Clamp01(settings.sfxVolume);
            IsMuted = settings.muted;

            if (_bgmSource != null)
            {
                _bgmSource.mute = IsMuted;
                _bgmSource.volume = MusicVolume;
            }
            if (_sfxSource != null)
            {
                _sfxSource.mute = IsMuted;
                _sfxSource.volume = SfxVolume;
            }
        }

        public void PlayLobbyMusic()
        {
            if (_bgmSource == null) return;
            if (_clips.TryGetValue("bgm_lobby", out var clip))
            {
                if (_bgmSource.clip != clip)
                {
                    _bgmSource.clip = clip;
                }
                if (!_bgmSource.isPlaying)
                {
                    _bgmSource.Play();
                }
            }
        }

        public void PlaySfx(string clipName, float volumeScale = 1f)
        {
            if (IsMuted || _sfxSource == null) return;
            if (_clips.TryGetValue(clipName, out var clip))
            {
                _sfxSource.PlayOneShot(clip, Mathf.Clamp01(SfxVolume * volumeScale));
            }
        }
    }
}
