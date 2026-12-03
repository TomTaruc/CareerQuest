using System;
using CareerQuest.Core;
using CareerQuest.Progression;

namespace CareerQuest.Missions
{
    public class MissionChoiceOutcome
    {
        public bool Accepted;
        public string ErrorMessage;
        public TrialMission Mission;
        public MissionChoice Choice;
        public bool XpNewlyAwarded;
    }

    /// <summary>
    /// Reusable career trial mission service supporting fully playable pilot missions
    /// and clearly labeled mission previews without false completion rewards.
    /// </summary>
    public class MissionService
    {
        private readonly CareerContentRepository _content;
        private readonly ProgressionService _progression;

        public MissionService(CareerContentRepository content, ProgressionService progression)
        {
            _content = content;
            _progression = progression;
        }

        public TrialMission GetMissionForCareer(string careerId)
        {
            return _content.GetMissionForCareer(careerId);
        }

        public MissionChoiceOutcome SubmitChoice(PlayerProgress progress, string careerId, string choiceId)
        {
            TrialMission mission = _content.GetMissionForCareer(careerId);
            if (mission == null)
            {
                return new MissionChoiceOutcome
                {
                    Accepted = false,
                    ErrorMessage = $"No trial mission configured for career '{careerId}'."
                };
            }

            if (!mission.isPlayable)
            {
                return new MissionChoiceOutcome
                {
                    Accepted = false,
                    Mission = mission,
                    ErrorMessage = "This mission is currently a preview outline and cannot be completed for XP."
                };
            }

            MissionChoice chosen = mission.choices.Find(c => c.id == choiceId);
            if (chosen == null)
            {
                return new MissionChoiceOutcome
                {
                    Accepted = false,
                    Mission = mission,
                    ErrorMessage = $"Invalid choice '{choiceId}' for mission '{mission.id}'."
                };
            }

            bool awarded = _progression.RecordPlayableMissionCompleted(
                progress,
                mission,
                chosen.id,
                chosen.shortTag
            );

            return new MissionChoiceOutcome
            {
                Accepted = true,
                Mission = mission,
                Choice = chosen,
                XpNewlyAwarded = awarded
            };
        }
    }
}
