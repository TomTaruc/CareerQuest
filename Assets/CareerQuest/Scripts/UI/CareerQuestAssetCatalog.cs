using UnityEngine;

namespace CareerQuest.Core
{
    /// <summary>
    /// Central ScriptableObject asset catalog stored in Resources/CareerQuestAssetCatalog.asset
    /// and automatically populated by CareerQuestProjectBuilder so every sprite, portrait,
    /// badge, and audio clip loads cleanly in Editor, Play Mode, Tests, and WebGL builds.
    /// </summary>
    [CreateAssetMenu(fileName = "CareerQuestAssetCatalog", menuName = "CareerQuest/Asset Catalog")]
    public class CareerQuestAssetCatalog : ScriptableObject
    {
        [Header("UI 9-Slice Sprites")]
        public Sprite panelCream;
        public Sprite panelDark;
        public Sprite buttonTeal;
        public Sprite buttonCream;
        public Sprite buttonDark;
        public Sprite promptBubble;

        [Header("Icons & Badges")]
        public Sprite iconXpStar;
        public Sprite iconJournal;
        public Sprite iconSettings;
        public Sprite badgeFirstInterview;
        public Sprite badgeCareerExplorer;
        public Sprite badgeProblemSolver;

        [Header("Portraits")]
        public Sprite portraitPlayer;
        public Sprite portraitMarco;
        public Sprite portraitAna;
        public Sprite portraitPaolo;
        public Sprite portraitBea;
        public Sprite portraitJoy;
        public Sprite portraitWelcome;

        [Header("Environments")]
        public Sprite sideviewHqBackdrop;
        public Sprite doorOpenOverlay;
        public Sprite cloudSmall;
        public Sprite cloudLarge;
        public Sprite interviewRoomBg;

        public Sprite GetPortraitForCareer(string careerId)
        {
            return careerId switch
            {
                "software_developer" => portraitMarco,
                "cybersecurity_analyst" => portraitAna,
                "data_analyst" => portraitPaolo,
                "cloud_support_associate" => portraitBea,
                "it_project_coordinator" => portraitJoy,
                _ => portraitWelcome
            };
        }

        public Sprite GetBadgeIcon(string badgeId)
        {
            return badgeId switch
            {
                "first_interview" => badgeFirstInterview,
                "career_explorer" => badgeCareerExplorer,
                "problem_solver" => badgeProblemSolver,
                _ => iconXpStar
            };
        }
    }
}
