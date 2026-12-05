using System;
using CareerQuest.Assessment;
using CareerQuest.Missions;
using CareerQuest.Persistence;
using CareerQuest.Progression;
using CareerQuest.Roadmaps;
using CareerQuest.Services;
using UnityEngine;

namespace CareerQuest.Core
{
    public static class SceneNames
    {
        public const string MainMenu = "MainMenu";
        public const string OfficeEntrance = "OfficeEntrance";
        public const string CareerLobby = "CareerLobby";
        public const string InterviewRoom = "InterviewRoom";
        public const string ResultsView = "ResultsView";
        public const string TrialMission = "TrialMission";
        public const string CareerRoadmap = "CareerRoadmap";
    }

    /// <summary>
    /// Persistent session manager unifying guest-session state, original vs selected role,
    /// progression, audio, backend communication, and opt-in local saves across all scenes.
    /// </summary>
    public class GuestSessionManager : MonoBehaviour
    {
        public static GuestSessionManager Instance { get; private set; }

        public CareerQuestConfig Config { get; private set; }
        public CareerContentRepository Content { get; private set; }
        public LocalSaveService SaveService { get; private set; }
        public ProgressionService Progression { get; private set; }
        public LocalAssessmentEngine AssessmentEngine { get; private set; }
        public MissionService Missions { get; private set; }
        public RoadmapBuilder Roadmaps { get; private set; }
        public BackendApiClient ApiClient { get; private set; }
        public AudioManager Audio { get; private set; }
        public SceneTransitionService Transitions { get; private set; }

        public GuestSession ActiveSession { get; private set; }
        public UserSettingsData Settings { get; private set; }
        public InterviewAssessmentResult LatestAssessment { get; private set; }
        public string LastLobbyBoothId { get; set; }

        public event Action OnSessionChanged;

        public static GuestSessionManager EnsureExists()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("CareerQuest_SessionManager");
            return go.AddComponent<GuestSessionManager>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeServices();
        }

        private void InitializeServices()
        {
            Config = Resources.Load<CareerQuestConfig>("CareerQuestConfig")
                     ?? CareerQuestConfig.CreateRuntimeDefaults();
            Content = CareerContentRepository.LoadFromResources();
            SaveService = new LocalSaveService();
            Settings = SaveService.LoadSettings(Config.defaultBackendUrl);

            Progression = new ProgressionService(Config);
            AssessmentEngine = new LocalAssessmentEngine(Content);
            Missions = new MissionService(Content, Progression);
            Roadmaps = new RoadmapBuilder(Content);
            ApiClient = new BackendApiClient(Settings.backendBaseUrl, Config.requestTimeoutSeconds);

            Audio = gameObject.AddComponent<AudioManager>();
            Audio.Initialize(Settings);

            Transitions = gameObject.AddComponent<SceneTransitionService>();

            // Always start with an isolated fresh guest session until user chooses Continue
            StartFreshGuestSession(notify: false);
        }

        public void StartFreshGuestSession(bool notify = true)
        {
            ActiveSession = new GuestSession
            {
                sessionId = "guest_" + Guid.NewGuid().ToString("N").Substring(0, 12),
                isSavedSession = false,
                hasEnteredOffice = false,
                welcomeDismissed = false,
                originalRoleId = string.Empty,
                selectedRoleId = string.Empty,
                progress = new PlayerProgress()
            };
            LatestAssessment = null;
            LastLobbyBoothId = string.Empty;
            if (notify) OnSessionChanged?.Invoke();
        }

        public bool TryContinueSavedSession()
        {
            if (!SaveService.TryLoadSave(out SaveEnvelope env))
            {
                return false;
            }

            ActiveSession = env.session;
            if (env.settings != null)
            {
                Settings = env.settings;
                ApplySettings(Settings);
            }
            LatestAssessment = null;
            OnSessionChanged?.Invoke();
            return true;
        }

        public void SelectBoothForInterview(string careerId)
        {
            ActiveSession.originalRoleId = careerId;
            ActiveSession.selectedRoleId = careerId;
            LastLobbyBoothId = careerId;
            Progression.RecordBoothVisit(ActiveSession.progress, careerId);
            AutoSaveIfOptedIn();
            OnSessionChanged?.Invoke();
        }

        /// <summary>
        /// Switches selectedRoleId (e.g., to a recommended career) WITHOUT overwriting originalRoleId.
        /// </summary>
        public void SetSelectedCareer(string careerId)
        {
            if (Content.GetCareer(careerId) == null) return;
            ActiveSession.selectedRoleId = careerId;
            AutoSaveIfOptedIn();
            OnSessionChanged?.Invoke();
        }

        public void KeepOriginalCareer()
        {
            if (!string.IsNullOrEmpty(ActiveSession.originalRoleId))
            {
                ActiveSession.selectedRoleId = ActiveSession.originalRoleId;
                AutoSaveIfOptedIn();
                OnSessionChanged?.Invoke();
            }
        }

        public void RecordCompletedAssessment(InterviewAssessmentResult result)
        {
            LatestAssessment = result;
            if (result != null)
            {
                ActiveSession.originalRoleId = result.originalRoleId;
                if (string.IsNullOrEmpty(ActiveSession.selectedRoleId))
                {
                    ActiveSession.selectedRoleId = result.originalRoleId;
                }
                Progression.RecordInterviewCompleted(ActiveSession.progress, result);
                AutoSaveIfOptedIn();
                OnSessionChanged?.Invoke();
            }
        }

        public void RecordRoadmapOpened(string careerId)
        {
            Progression.RecordRoadmapOpened(ActiveSession.progress, careerId);
            AutoSaveIfOptedIn();
            OnSessionChanged?.Invoke();
        }

        public void ApplySettings(UserSettingsData updated)
        {
            Settings = updated;
            ApiClient.BaseUrl = (Settings.backendBaseUrl ?? Config.defaultBackendUrl).TrimEnd('/');
            Audio.ApplySettings(Settings);
            SaveService.SaveSettings(Settings);
            if (Settings.optInLocalSave)
            {
                SaveService.SaveProgress(ActiveSession, Settings);
            }
            OnSessionChanged?.Invoke();
        }

        public void AutoSaveIfOptedIn()
        {
            if (Settings != null && Settings.optInLocalSave && ActiveSession != null)
            {
                SaveService.SaveProgress(ActiveSession, Settings);
            }
        }

        public void ResetAllProgressAndStartFresh()
        {
            SaveService.DeleteSavedProgress();
            if (Settings != null)
            {
                Settings.optInLocalSave = false;
                SaveService.SaveSettings(Settings);
            }
            StartFreshGuestSession(notify: true);
        }

        public string GetCurrentObjectiveHint(string sceneName)
        {
            switch (sceneName)
            {
                case SceneNames.OfficeEntrance:
                    return "Walk to CareerQuest HQ and press [E] Enter Office";
                case SceneNames.CareerLobby:
                    if (ActiveSession.progress.completedInterviews.Count == 0)
                        return "Enter any of the 5 career offices or visit the Welcome Desk";
                    if (ActiveSession.progress.missionResults.Count == 0)
                        return "Try a workplace challenge or explore another career office";
                    return "Explore more career offices or review your Career Journal";
                case SceneNames.InterviewRoom:
                    return "Pick an approach or write your own answer — skip anytime";
                case SceneNames.ResultsView:
                    return "Review your demonstrated skills and choose a career path";
                case SceneNames.TrialMission:
                    return "Review the scenario and choose your best next move";
                case SceneNames.CareerRoadmap:
                    return "Explore the 4 technical learning stages, then return to the lobby";
                default:
                    return "Try the role. Discover your path.";
            }
        }

        public void NavigateTo(string sceneName)
        {
            Audio?.PlaySfx("sfx_ui_click", 0.8f);
            Transitions.LoadScene(sceneName, Settings != null && Settings.reducedMotion);
        }
    }
}
