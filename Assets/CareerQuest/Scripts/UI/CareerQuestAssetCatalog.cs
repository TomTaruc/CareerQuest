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

        [Header("V1.1 Role & Skill Icons")]
        public Sprite iconRoleSoftware;
        public Sprite iconRoleCyber;
        public Sprite iconRoleData;
        public Sprite iconRoleCloud;
        public Sprite iconRoleProject;
        public Sprite iconSkillCommunication;
        public Sprite iconSkillTeamwork;
        public Sprite iconSkillLeadership;
        public Sprite iconSkillProblemSolving;
        public Sprite iconSkillTechnical;
        public Sprite iconSkillSupporting;

        [Header("V1.1 Office Doors")]
        public Sprite officeDoorClosed;
        public Sprite officeDoorOpen;

        [Header("Portraits (64x64)")]
        public Sprite portraitPlayer;
        public Sprite portraitMarco;
        public Sprite portraitAna;
        public Sprite portraitPaolo;
        public Sprite portraitBea;
        public Sprite portraitJoy;
        public Sprite portraitWelcome;

        [Header("V1.1 Large Opposing Interview Portraits (96x96)")]
        public Sprite interviewPlayerRight;
        public Sprite interviewNpcMarco;
        public Sprite interviewNpcAna;
        public Sprite interviewNpcPaolo;
        public Sprite interviewNpcBea;
        public Sprite interviewNpcJoy;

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

        public Sprite GetLargeInterviewPortrait(string careerId)
        {
            return careerId switch
            {
                "software_developer" => interviewNpcMarco != null ? interviewNpcMarco : portraitMarco,
                "cybersecurity_analyst" => interviewNpcAna != null ? interviewNpcAna : portraitAna,
                "data_analyst" => interviewNpcPaolo != null ? interviewNpcPaolo : portraitPaolo,
                "cloud_support_associate" => interviewNpcBea != null ? interviewNpcBea : portraitBea,
                "it_project_coordinator" => interviewNpcJoy != null ? interviewNpcJoy : portraitJoy,
                _ => portraitWelcome
            };
        }

        public Sprite GetRoleIcon(string careerId)
        {
            return careerId switch
            {
                "software_developer" => iconRoleSoftware,
                "cybersecurity_analyst" => iconRoleCyber,
                "data_analyst" => iconRoleData,
                "cloud_support_associate" => iconRoleCloud,
                "it_project_coordinator" => iconRoleProject,
                _ => iconXpStar
            };
        }

        public Sprite GetSkillIcon(string skillId)
        {
            return skillId switch
            {
                "communication" => iconSkillCommunication,
                "teamwork" => iconSkillTeamwork,
                "leadership" => iconSkillLeadership,
                "problem_solving" => iconSkillProblemSolving,
                "technical_reasoning" => iconSkillTechnical,
                _ => iconSkillSupporting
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
