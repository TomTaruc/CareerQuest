using System.Collections.Generic;
using CareerQuest.Core;

namespace CareerQuest.Roadmaps
{
    public class PersonalizedRoadmapViewModel
    {
        public string CareerId;
        public string CareerName;
        public string AccentHex;
        public string Overview;
        public string Disclaimer;
        public bool PersonalizedFromInterview;
        public List<RoadmapStageData> Stages = new List<RoadmapStageData>();
        public List<string> DemonstratedStrengths = new List<string>();
        public List<string> SkillsToDevelop = new List<string>();
        public List<string> PracticeActivities = new List<string>();
        public List<string> SuggestedProjects = new List<string>();
        public List<string> EntryLevelRoles = new List<string>();
        public string LongTermDirection;
        public List<string> NextSteps = new List<string>();
    }

    /// <summary>
    /// Builds a personalized career roadmap for any of the 5 approved roles from
    /// one reusable template combined with validated interview skill tags.
    /// </summary>
    public class RoadmapBuilder
    {
        private readonly CareerContentRepository _content;

        public RoadmapBuilder(CareerContentRepository content)
        {
            _content = content;
        }

        public PersonalizedRoadmapViewModel Build(string selectedCareerId, InterviewAssessmentResult latestAssessment)
        {
            CareerRoadmapData template = _content.GetRoadmapForCareer(selectedCareerId);
            CareerRole role = _content.GetCareer(selectedCareerId);
            if (template == null || role == null) return null;

            var vm = new PersonalizedRoadmapViewModel
            {
                CareerId = role.id,
                CareerName = template.careerName,
                AccentHex = role.accentHex,
                Overview = template.overview,
                Disclaimer = _content.RoadmapsCatalog.disclaimer,
                Stages = template.stages != null ? new List<RoadmapStageData>(template.stages) : new List<RoadmapStageData>(),
                PracticeActivities = new List<string>(template.practiceActivities),
                SuggestedProjects = new List<string>(template.suggestedProjects),
                EntryLevelRoles = new List<string>(template.entryLevelRoles),
                LongTermDirection = template.longTermDirection,
                NextSteps = new List<string>(template.nextSteps)
            };

            var demonstratedIds = new HashSet<string>();
            if (latestAssessment != null && latestAssessment.skills != null)
            {
                foreach (var sk in latestAssessment.skills)
                {
                    if (sk.level == "demonstrated" || sk.level == "strongly_demonstrated" || sk.level == "emerging")
                    {
                        demonstratedIds.Add(sk.skillId);
                        if (template.keySkills.Contains(sk.skillId))
                        {
                            vm.DemonstratedStrengths.Add($"{sk.skillName} ({sk.levelLabel})");
                        }
                    }
                }
            }

            vm.PersonalizedFromInterview = vm.DemonstratedStrengths.Count > 0;

            if (!vm.PersonalizedFromInterview)
            {
                vm.DemonstratedStrengths.Add(
                    "Complete a practice interview to highlight specific strengths from your own answers."
                );
            }

            // Combine role-specific skills to develop with any key rubric skills not yet demonstrated
            vm.SkillsToDevelop.AddRange(template.skillsToDevelop);
            if (latestAssessment != null)
            {
                foreach (var keySkillId in template.keySkills)
                {
                    if (!demonstratedIds.Contains(keySkillId))
                    {
                        var def = _content.GetSkill(keySkillId);
                        if (def != null)
                        {
                            string focusItem = $"Build practice evidence in {def.name}: {def.description}";
                            if (!vm.SkillsToDevelop.Contains(focusItem))
                            {
                                vm.SkillsToDevelop.Add(focusItem);
                            }
                        }
                    }
                }
            }

            return vm;
        }
    }
}
