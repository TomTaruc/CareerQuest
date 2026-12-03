using System;
using System.Collections.Generic;
using UnityEngine;

namespace CareerQuest.Core
{
    /// <summary>
    /// Loads and caches the shared versioned JSON career, interview, rubric,
    /// mission, and roadmap definitions from Resources/Content/.
    /// </summary>
    public class CareerContentRepository
    {
        public CareersCatalog CareersCatalog { get; private set; }
        public InterviewsCatalog InterviewsCatalog { get; private set; }
        public RubricCatalog RubricCatalog { get; private set; }
        public MissionsCatalog MissionsCatalog { get; private set; }
        public RoadmapsCatalog RoadmapsCatalog { get; private set; }

        private readonly Dictionary<string, CareerRole> _careersById = new Dictionary<string, CareerRole>();
        private readonly Dictionary<string, InterviewBank> _banksByCareerId = new Dictionary<string, InterviewBank>();
        private readonly Dictionary<string, TrialMission> _missionsByCareerId = new Dictionary<string, TrialMission>();
        private readonly Dictionary<string, TrialMission> _missionsById = new Dictionary<string, TrialMission>();
        private readonly Dictionary<string, CareerRoadmapData> _roadmapsByCareerId = new Dictionary<string, CareerRoadmapData>();
        private readonly Dictionary<string, SkillRubricDef> _skillsById = new Dictionary<string, SkillRubricDef>();

        public static CareerContentRepository LoadFromResources()
        {
            var repo = new CareerContentRepository();
            repo.LoadJsonStrings(
                ReadResource("Content/careers"),
                ReadResource("Content/interviews"),
                ReadResource("Content/rubric"),
                ReadResource("Content/missions"),
                ReadResource("Content/roadmaps")
            );
            return repo;
        }

        public static CareerContentRepository LoadFromJsonStrings(
            string careersJson,
            string interviewsJson,
            string rubricJson,
            string missionsJson,
            string roadmapsJson)
        {
            var repo = new CareerContentRepository();
            repo.LoadJsonStrings(careersJson, interviewsJson, rubricJson, missionsJson, roadmapsJson);
            return repo;
        }

        private static string ReadResource(string path)
        {
            TextAsset asset = Resources.Load<TextAsset>(path);
            if (asset == null)
            {
                throw new InvalidOperationException($"Missing required Resources TextAsset at '{path}'.");
            }
            return asset.text;
        }

        private void LoadJsonStrings(
            string careersJson,
            string interviewsJson,
            string rubricJson,
            string missionsJson,
            string roadmapsJson)
        {
            CareersCatalog = JsonUtility.FromJson<CareersCatalog>(careersJson);
            InterviewsCatalog = JsonUtility.FromJson<InterviewsCatalog>(interviewsJson);
            RubricCatalog = JsonUtility.FromJson<RubricCatalog>(rubricJson);
            MissionsCatalog = JsonUtility.FromJson<MissionsCatalog>(missionsJson);
            RoadmapsCatalog = JsonUtility.FromJson<RoadmapsCatalog>(roadmapsJson);

            _careersById.Clear();
            foreach (var c in CareersCatalog.careers) _careersById[c.id] = c;

            _banksByCareerId.Clear();
            foreach (var b in InterviewsCatalog.banks) _banksByCareerId[b.careerId] = b;

            _missionsByCareerId.Clear();
            _missionsById.Clear();
            foreach (var m in MissionsCatalog.missions)
            {
                _missionsByCareerId[m.careerId] = m;
                _missionsById[m.id] = m;
            }

            _roadmapsByCareerId.Clear();
            foreach (var r in RoadmapsCatalog.roadmaps) _roadmapsByCareerId[r.careerId] = r;

            _skillsById.Clear();
            foreach (var s in RubricCatalog.skills) _skillsById[s.id] = s;
        }

        public List<CareerRole> GetAllCareersOrdered()
        {
            var list = new List<CareerRole>(CareersCatalog.careers);
            list.Sort((a, b) => a.order.CompareTo(b.order));
            return list;
        }

        public CareerRole GetCareer(string careerId) =>
            !string.IsNullOrEmpty(careerId) && _careersById.TryGetValue(careerId, out var c) ? c : null;

        public InterviewBank GetInterviewBank(string careerId) =>
            !string.IsNullOrEmpty(careerId) && _banksByCareerId.TryGetValue(careerId, out var b) ? b : null;

        public TrialMission GetMissionForCareer(string careerId) =>
            !string.IsNullOrEmpty(careerId) && _missionsByCareerId.TryGetValue(careerId, out var m) ? m : null;

        public TrialMission GetMissionById(string missionId) =>
            !string.IsNullOrEmpty(missionId) && _missionsById.TryGetValue(missionId, out var m) ? m : null;

        public CareerRoadmapData GetRoadmapForCareer(string careerId) =>
            !string.IsNullOrEmpty(careerId) && _roadmapsByCareerId.TryGetValue(careerId, out var r) ? r : null;

        public SkillRubricDef GetSkill(string skillId) =>
            !string.IsNullOrEmpty(skillId) && _skillsById.TryGetValue(skillId, out var s) ? s : null;
    }
}
