using System;
using System.Collections.Generic;

namespace CareerQuest.Core
{
    // ---------- Versioned Content JSON Schemas ----------

    [Serializable]
    public class CareersCatalog
    {
        public int schemaVersion;
        public string contentVersion;
        public string notice;
        public List<CareerRole> careers = new List<CareerRole>();
    }

    [Serializable]
    public class CareerRole
    {
        public string id;
        public string name;
        public string signLabel;
        public int order;
        public string accentHex;
        public string summary;
        public List<string> responsibilities = new List<string>();
        public List<string> skillExamples = new List<string>();
        public string practiceExplanation;
        public List<SkillWeight> skillWeights = new List<SkillWeight>();
        public string missionId;
        public NpcInfo npc;
    }

    [Serializable]
    public class SkillWeight
    {
        public string skill;
        public int weight;
    }

    [Serializable]
    public class NpcInfo
    {
        public string id;
        public string name;
        public string title;
        public string company;
        public string greeting;
        public string outfit;
    }

    [Serializable]
    public class InterviewsCatalog
    {
        public int schemaVersion;
        public string contentVersion;
        public int defaultMainQuestionCount = 7;
        public int maxFollowUpsPerQuestion = 1;
        public int maxFollowUpsPerInterview = 2;
        public string disclaimer;
        public List<InterviewBank> banks = new List<InterviewBank>();
    }

    [Serializable]
    public class InterviewBank
    {
        public string careerId;
        public string openingDialogue;
        public string closingDialogue;
        public List<InterviewQuestionData> questions = new List<InterviewQuestionData>();
    }

    [Serializable]
    public class InterviewQuestionData
    {
        public string id;
        public int index;
        public string prompt;
        public List<string> primarySkills = new List<string>();
        public List<string> options = new List<string>();
        public string followUpPrompt;
        public List<string> followUpOptions = new List<string>();
    }

    [Serializable]
    public class RubricCatalog
    {
        public int schemaVersion;
        public string contentVersion;
        public int minSubstantiveAnswersForMatch = 3;
        public int minWordsForSubstantiveAnswer = 5;
        public List<SkillRubricDef> skills = new List<SkillRubricDef>();
    }

    [Serializable]
    public class SkillRubricDef
    {
        public string id;
        public string name;
        public string category; // "core" or "supporting"
        public string description;
        public List<string> keywords = new List<string>();
        public string evidenceSummaryTemplate;
    }

    [Serializable]
    public class MissionsCatalog
    {
        public int schemaVersion;
        public string contentVersion;
        public List<TrialMission> missions = new List<TrialMission>();
    }

    [Serializable]
    public class TrialMission
    {
        public string id;
        public string careerId;
        public string title;
        public bool isPlayable;
        public string statusLabel;
        public int xpReward;
        public string badgeId;
        public string npcName;
        public string npcRole;
        public string introDialogue;
        public string objective;
        public string scenarioSummary;
        public List<string> responsibilities = new List<string>();
        public List<string> skillsInvolved = new List<string>();
        public List<string> previewChoices = new List<string>();
        public List<MissionTaskItem> taskBoard = new List<MissionTaskItem>();
        public List<MissionChoice> choices = new List<MissionChoice>();
    }

    [Serializable]
    public class MissionTaskItem
    {
        public string taskId;
        public string title;
        public string owner;
        public string priority;
        public string deadline;
        public string status;
        public string dependency;
        public string note;
    }

    [Serializable]
    public class MissionChoice
    {
        public string id;
        public string label;
        public string shortTag;
        public string npcReaction;
        public string outcomeSummary;
        public List<string> strengthsShown = new List<string>();
        public List<string> tradeOffs = new List<string>();
        public string takeaway;
    }

    [Serializable]
    public class RoadmapsCatalog
    {
        public int schemaVersion;
        public string contentVersion;
        public string disclaimer;
        public List<CareerRoadmapData> roadmaps = new List<CareerRoadmapData>();
    }

    [Serializable]
    public class RoadmapStageData
    {
        public int stageNumber;
        public string title;
        public string explanation;
        public string objective;
        public string tools;
        public string exercise;
    }

    [Serializable]
    public class CareerRoadmapData
    {
        public string careerId;
        public string careerName;
        public string overview;
        public List<string> keySkills = new List<string>();
        public List<RoadmapStageData> stages = new List<RoadmapStageData>();
        public List<string> skillsToDevelop = new List<string>();
        public List<string> practiceActivities = new List<string>();
        public List<string> suggestedProjects = new List<string>();
        public List<string> entryLevelRoles = new List<string>();
        public string longTermDirection;
        public List<string> nextSteps = new List<string>();
    }

    // ---------- Runtime Session, Interview & Assessment Entities ----------

    [Serializable]
    public class QuestionPayload
    {
        public string questionId;
        public int mainQuestionIndex;
        public int totalMainQuestions;
        public bool isFollowUp;
        public string prompt;
        public int followUpCountUsed;
        public int maxFollowUps;
    }

    [Serializable]
    public class InterviewResponseRecord
    {
        public string responseId;
        public string questionId;
        public int mainQuestionIndex;
        public bool isFollowUp;
        public string answerText;
        public bool isSkipped;
        public string answerSource = "custom"; // preset, preset_edited, custom
    }

    [Serializable]
    public class SkillEvidence
    {
        public string responseId;
        public string questionId;
        public int questionIndex;
        public List<string> matchedIndicators = new List<string>();
        public string answerExcerpt;
        public string answerSource = "custom";
    }

    [Serializable]
    public class SkillAssessmentItem
    {
        public string skillId;
        public string skillName;
        public string category;
        public string level; // insufficient, emerging, demonstrated, strongly_demonstrated
        public string levelLabel;
        public string explanation;
        public List<SkillEvidence> evidence = new List<SkillEvidence>();
    }

    [Serializable]
    public class CareerRecommendation
    {
        public string careerId;
        public string careerName;
        public string shortDescription;
        public string reason;
        public List<string> demonstratedSkills = new List<string>();
        public List<string> supportingResponseIds = new List<string>();
        public bool isOriginalRole;
    }

    [Serializable]
    public class InterviewAssessmentResult
    {
        public string interviewId;
        public string sessionId;
        public string originalRoleId;
        public string status;
        public string assessmentSource; // "gemini", "demo", "fallback"
        public string assessmentSourceLabel;
        public string disclaimer;
        public string closingDialogue;
        public int answeredMainQuestions;
        public int skippedMainQuestions;
        public int followUpsAnswered;
        public bool insufficientEvidence;
        public string insufficientEvidenceMessage;
        public List<SkillAssessmentItem> skills = new List<SkillAssessmentItem>();
        public List<CareerRecommendation> recommendations = new List<CareerRecommendation>();
    }

    [Serializable]
    public class MissionResultRecord
    {
        public string missionId;
        public string careerId;
        public string selectedChoiceId;
        public string selectedChoiceTag;
        public bool completed;
        public int attemptCount;
    }

    [Serializable]
    public class CompletedInterviewSummary
    {
        public string interviewId;
        public string originalRoleId;
        public string assessmentSource;
        public bool insufficientEvidence;
        public List<string> recommendedCareerIds = new List<string>();
        public List<string> demonstratedSkillIds = new List<string>();
    }

    [Serializable]
    public class BadgeDefinition
    {
        public string id;
        public string name;
        public string description;
        public string iconKey;
    }

    [Serializable]
    public class PlayerProgress
    {
        public int explorationXp;
        public List<string> awardedMilestoneKeys = new List<string>();
        public List<string> visitedBoothIds = new List<string>();
        public List<string> unlockedBadgeIds = new List<string>();
        public List<string> openedRoadmapCareerIds = new List<string>();
        public List<CompletedInterviewSummary> completedInterviews = new List<CompletedInterviewSummary>();
        public List<MissionResultRecord> missionResults = new List<MissionResultRecord>();
    }

    [Serializable]
    public class UserSettingsData
    {
        public float musicVolume = 0.35f;
        public float sfxVolume = 0.75f;
        public bool muted = false;
        public bool reducedMotion = false;
        public bool preferDemoMode = false;
        public bool optInLocalSave = false;
        public string backendBaseUrl = "http://127.0.0.1:8000";
    }

    [Serializable]
    public class GuestSession
    {
        public string sessionId;
        public bool isSavedSession;
        public bool hasEnteredOffice;
        public bool welcomeDismissed;
        public string originalRoleId;
        public string selectedRoleId;
        public PlayerProgress progress = new PlayerProgress();
    }

    [Serializable]
    public class SaveEnvelope
    {
        public int schemaVersion = 1;
        public string savedAtIso;
        public bool includeSummariesOnly = true;
        public GuestSession session;
        public UserSettingsData settings;
    }
}
