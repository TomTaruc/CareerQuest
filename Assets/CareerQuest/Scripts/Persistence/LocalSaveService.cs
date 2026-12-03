using System;
using CareerQuest.Core;
using UnityEngine;

namespace CareerQuest.Persistence
{
    public interface IKeyValueStore
    {
        bool HasKey(string key);
        string GetString(string key, string fallback = "");
        void SetString(string key, string value);
        void DeleteKey(string key);
        void Save();
    }

    public class UnityPlayerPrefsStore : IKeyValueStore
    {
        public bool HasKey(string key) => PlayerPrefs.HasKey(key);
        public string GetString(string key, string fallback = "") => PlayerPrefs.GetString(key, fallback);
        public void SetString(string key, string value) => PlayerPrefs.SetString(key, value);
        public void DeleteKey(string key) => PlayerPrefs.DeleteKey(key);
        public void Save() => PlayerPrefs.Save();
    }

    /// <summary>
    /// Explicit opt-in, versioned local save service.
    /// Never stores API keys or raw unconsented interview transcripts; handles corrupt data safely.
    /// </summary>
    public class LocalSaveService
    {
        public const int CurrentSchemaVersion = 1;
        public const string SaveKey = "CareerQuest.SaveEnvelope.v1";
        public const string SettingsKey = "CareerQuest.Settings.v1";

        private readonly IKeyValueStore _store;

        public LocalSaveService(IKeyValueStore store = null)
        {
            _store = store ?? new UnityPlayerPrefsStore();
        }

        public bool HasValidSave()
        {
            return TryLoadSave(out _);
        }

        public bool TryLoadSave(out SaveEnvelope envelope)
        {
            envelope = null;
            if (!_store.HasKey(SaveKey)) return false;

            string raw = _store.GetString(SaveKey, string.Empty);
            if (string.IsNullOrWhiteSpace(raw)) return false;

            try
            {
                var parsed = JsonUtility.FromJson<SaveEnvelope>(raw);
                if (parsed == null || parsed.schemaVersion != CurrentSchemaVersion || parsed.session == null)
                {
                    return false;
                }
                if (string.IsNullOrWhiteSpace(parsed.session.sessionId) || parsed.session.progress == null)
                {
                    return false;
                }
                envelope = parsed;
                return true;
            }
            catch (Exception)
            {
                // Corrupt save is safely ignored without crashing the game
                return false;
            }
        }

        public bool SaveProgress(GuestSession session, UserSettingsData settings)
        {
            if (session == null || settings == null || !settings.optInLocalSave)
            {
                return false;
            }

            session.isSavedSession = true;
            var envelope = new SaveEnvelope
            {
                schemaVersion = CurrentSchemaVersion,
                savedAtIso = DateTime.UtcNow.ToString("o"),
                includeSummariesOnly = true,
                session = session,
                settings = settings
            };

            string json = JsonUtility.ToJson(envelope);
            _store.SetString(SaveKey, json);
            _store.Save();
            return true;
        }

        public void SaveSettings(UserSettingsData settings)
        {
            if (settings == null) return;
            _store.SetString(SettingsKey, JsonUtility.ToJson(settings));
            _store.Save();
        }

        public UserSettingsData LoadSettings(string defaultBackendUrl)
        {
            var fallback = new UserSettingsData { backendBaseUrl = defaultBackendUrl };
            if (!_store.HasKey(SettingsKey)) return fallback;

            try
            {
                var parsed = JsonUtility.FromJson<UserSettingsData>(_store.GetString(SettingsKey, ""));
                if (parsed == null) return fallback;
                if (string.IsNullOrWhiteSpace(parsed.backendBaseUrl))
                {
                    parsed.backendBaseUrl = defaultBackendUrl;
                }
                return parsed;
            }
            catch (Exception)
            {
                return fallback;
            }
        }

        public void DeleteSavedProgress()
        {
            if (_store.HasKey(SaveKey))
            {
                _store.DeleteKey(SaveKey);
                _store.Save();
            }
        }
    }
}
