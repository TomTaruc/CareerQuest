using UnityEngine;

namespace CareerQuest.Core
{
    [CreateAssetMenu(fileName = "CareerQuestConfig", menuName = "CareerQuest/Config")]
    public class CareerQuestConfig : ScriptableObject
    {
        [Header("Backend Connection")]
        public string defaultBackendUrl = "http://127.0.0.1:8000";
        public int requestTimeoutSeconds = 12;

        [Header("Exploration XP Defaults (Configurable)")]
        public int firstBoothVisitXp = 10;
        public int firstInterviewCompletedXp = 30;
        public int firstPlayableMissionXp = 25;
        public int firstRoadmapOpenedXp = 10;

        [Header("Gameplay Tuning")]
        public float sideViewWalkSpeed = 3.2f;
        public float lobbyWalkSpeed = 3.8f;
        public float interactionRadius = 1.6f;

        [Header("Interview Rules")]
        public int maxAnswerCharacters = 1500;
        public int maxFollowUpsPerQuestion = 1;
        public int maxFollowUpsPerInterview = 2;

        public static CareerQuestConfig CreateRuntimeDefaults()
        {
            return CreateInstance<CareerQuestConfig>();
        }
    }
}
