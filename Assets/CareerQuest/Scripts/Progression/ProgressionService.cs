using System;
using System.Collections.Generic;
using CareerQuest.Core;

namespace CareerQuest.Progression
{
    /// <summary>
    /// Manages Exploration XP (strictly deduplicated by milestone key) and documented badges.
    /// </summary>
    public class ProgressionService
    {
        public const string BadgeFirstInterview = "first_interview";
        public const string BadgeCareerExplorer = "career_explorer";
        public const string BadgeProblemSolver = "problem_solver";

        public static readonly IReadOnlyList<BadgeDefinition> AllBadges = new List<BadgeDefinition>
        {
            new BadgeDefinition
            {
                id = BadgeFirstInterview,
                name = "First Interview",
                description = "Completed your first practice interview in CareerQuest.",
                iconKey = "badge_first_interview"
            },
            new BadgeDefinition
            {
                id = BadgeCareerExplorer,
                name = "Career Explorer",
                description = "Visited at least three different IT career booths in the lobby.",
                iconKey = "badge_career_explorer"
            },
            new BadgeDefinition
            {
                id = BadgeProblemSolver,
                name = "Problem Solver",
                description = "Completed a playable career trial mission activity.",
                iconKey = "badge_problem_solver"
            }
        };

        public event Action<int, string> OnXpAwarded;
        public event Action<BadgeDefinition> OnBadgeUnlocked;

        private readonly CareerQuestConfig _config;

        public ProgressionService(CareerQuestConfig config)
        {
            _config = config;
        }

        public bool RecordBoothVisit(PlayerProgress progress, string careerId)
        {
            if (progress == null || string.IsNullOrWhiteSpace(careerId)) return false;

            if (!progress.visitedBoothIds.Contains(careerId))
            {
                progress.visitedBoothIds.Add(careerId);
            }

            bool awarded = AwardUniqueMilestone(
                progress,
                $"booth_visit:{careerId}",
                _config.firstBoothVisitXp,
                "Explored a new career booth"
            );

            if (progress.visitedBoothIds.Count >= 3)
            {
                TryUnlockBadge(progress, BadgeCareerExplorer);
            }

            return awarded;
        }

        public bool RecordInterviewCompleted(PlayerProgress progress, InterviewAssessmentResult result)
        {
            if (progress == null || result == null) return false;

            var summary = new CompletedInterviewSummary
            {
                interviewId = result.interviewId,
                originalRoleId = result.originalRoleId,
                assessmentSource = result.assessmentSource,
                insufficientEvidence = result.insufficientEvidence
            };
            foreach (var rec in result.recommendations)
            {
                summary.recommendedCareerIds.Add(rec.careerId);
            }
            foreach (var skill in result.skills)
            {
                if (skill.level != "insufficient")
                {
                    summary.demonstratedSkillIds.Add(skill.skillId);
                }
            }

            bool alreadyLogged = progress.completedInterviews.Exists(x => x.interviewId == result.interviewId);
            if (!alreadyLogged)
            {
                progress.completedInterviews.Add(summary);
            }

            bool awarded = AwardUniqueMilestone(
                progress,
                $"interview_complete:{result.originalRoleId}",
                _config.firstInterviewCompletedXp,
                "Completed practice interview"
            );

            TryUnlockBadge(progress, BadgeFirstInterview);
            return awarded;
        }

        public bool RecordPlayableMissionCompleted(
            PlayerProgress progress,
            TrialMission mission,
            string selectedChoiceId,
            string selectedChoiceTag)
        {
            if (progress == null || mission == null) return false;

            // Strictly block previews from awarding mission completion XP or badges
            if (!mission.isPlayable)
            {
                return false;
            }

            var existing = progress.missionResults.Find(m => m.missionId == mission.id);
            if (existing == null)
            {
                existing = new MissionResultRecord
                {
                    missionId = mission.id,
                    careerId = mission.careerId,
                    selectedChoiceId = selectedChoiceId,
                    selectedChoiceTag = selectedChoiceTag,
                    completed = true,
                    attemptCount = 1
                };
                progress.missionResults.Add(existing);
            }
            else
            {
                existing.selectedChoiceId = selectedChoiceId;
                existing.selectedChoiceTag = selectedChoiceTag;
                existing.completed = true;
                existing.attemptCount += 1;
            }

            int xp = mission.xpReward > 0 ? mission.xpReward : _config.firstPlayableMissionXp;
            bool awarded = AwardUniqueMilestone(
                progress,
                $"mission_complete:{mission.id}",
                xp,
                $"Completed {mission.title}"
            );

            if (!string.IsNullOrEmpty(mission.badgeId))
            {
                TryUnlockBadge(progress, mission.badgeId);
            }
            else
            {
                TryUnlockBadge(progress, BadgeProblemSolver);
            }

            return awarded;
        }

        public bool RecordRoadmapOpened(PlayerProgress progress, string careerId)
        {
            if (progress == null || string.IsNullOrWhiteSpace(careerId)) return false;

            if (!progress.openedRoadmapCareerIds.Contains(careerId))
            {
                progress.openedRoadmapCareerIds.Add(careerId);
            }

            return AwardUniqueMilestone(
                progress,
                $"roadmap_opened:{careerId}",
                _config.firstRoadmapOpenedXp,
                "Opened career roadmap"
            );
        }

        public bool AwardUniqueMilestone(PlayerProgress progress, string milestoneKey, int xpAmount, string reason)
        {
            if (progress == null || string.IsNullOrWhiteSpace(milestoneKey) || xpAmount <= 0)
            {
                return false;
            }
            if (progress.awardedMilestoneKeys.Contains(milestoneKey))
            {
                return false;
            }

            progress.awardedMilestoneKeys.Add(milestoneKey);
            progress.explorationXp += xpAmount;
            OnXpAwarded?.Invoke(xpAmount, reason);
            return true;
        }

        public bool TryUnlockBadge(PlayerProgress progress, string badgeId)
        {
            if (progress == null || string.IsNullOrWhiteSpace(badgeId)) return false;
            if (progress.unlockedBadgeIds.Contains(badgeId)) return false;

            BadgeDefinition def = GetBadgeDefinition(badgeId);
            if (def == null) return false;

            progress.unlockedBadgeIds.Add(badgeId);
            OnBadgeUnlocked?.Invoke(def);
            return true;
        }

        public static BadgeDefinition GetBadgeDefinition(string badgeId)
        {
            foreach (var b in AllBadges)
            {
                if (b.id == badgeId) return b;
            }
            return null;
        }
    }
}
