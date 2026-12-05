using System.Collections.Generic;
using CareerQuest.Assessment;
using CareerQuest.Core;
using CareerQuest.Interviews;
using CareerQuest.Missions;
using CareerQuest.Persistence;
using CareerQuest.Progression;
using CareerQuest.Roadmaps;
using NUnit.Framework;

namespace CareerQuest.Tests.EditMode
{
    public class CareerQuestEditModeTests
    {
        private CareerContentRepository _content;
        private CareerQuestConfig _config;
        private ProgressionService _progression;
        private LocalAssessmentEngine _assessment;

        private class InMemoryStore : IKeyValueStore
        {
            private readonly Dictionary<string, string> _data = new Dictionary<string, string>();
            public bool HasKey(string key) => _data.ContainsKey(key);
            public string GetString(string key, string fallback = "") => _data.TryGetValue(key, out var v) ? v : fallback;
            public void SetString(string key, string value) => _data[key] = value;
            public void DeleteKey(string key) => _data.Remove(key);
            public void Save() { }
        }

        [SetUp]
        public void SetUp()
        {
            _content = CareerContentRepository.LoadFromResources();
            _config = CareerQuestConfig.CreateRuntimeDefaults();
            _progression = new ProgressionService(_config);
            _assessment = new LocalAssessmentEngine(_content);
        }

        [Test]
        public void Content_HasExactlyFiveApprovedBooths_AndSevenQuestionsEach()
        {
            var careers = _content.GetAllCareersOrdered();
            Assert.AreEqual(5, careers.Count);
            Assert.IsNull(_content.GetCareer("network_support_specialist"));

            foreach (var c in careers)
            {
                var bank = _content.GetInterviewBank(c.id);
                Assert.IsNotNull(bank, $"Missing interview bank for {c.id}");
                Assert.AreEqual(7, bank.questions.Count, $"Expected 7 main questions for {c.id}");
                Assert.IsNotNull(_content.GetMissionForCareer(c.id), $"Missing mission for {c.id}");
                Assert.IsNotNull(_content.GetRoadmapForCareer(c.id), $"Missing roadmap for {c.id}");
            }
        }

        [Test]
        public void InterviewStateMachine_ValidatesEmptyWhitespaceAndOversizedInput()
        {
            var sm = new InterviewStateMachine(_content, _assessment);
            sm.BeginNew("guest_val", "software_developer", preferDemo: true);

            Assert.IsFalse(sm.ValidateAnswer("").IsValid);
            Assert.IsFalse(sm.ValidateAnswer("   \t\n  ").IsValid);
            Assert.IsFalse(sm.ValidateAnswer("a").IsValid);
            Assert.IsFalse(sm.ValidateAnswer(new string('x', 1501)).IsValid);
            Assert.IsTrue(sm.ValidateAnswer("I would check logs and reproduce the bug first.").IsValid);
        }

        [Test]
        public void InterviewStateMachine_EnforcesFollowUpLimitsAndSevenMainQuestions()
        {
            var sm = new InterviewStateMachine(_content, _assessment, maxChars: 1500, maxFollowUps: 2);
            sm.BeginNew("guest_full", "software_developer", preferDemo: true);

            int followUps = 0;
            var mainSeen = new List<int>();
            int step = 0;

            while (sm.Status == "in_progress")
            {
                step++;
                var q = sm.CurrentQuestion;
                Assert.AreEqual(7, q.totalMainQuestions);
                if (q.isFollowUp) followUps++;
                else mainSeen.Add(q.mainQuestionIndex);

                sm.SubmitAnswerLocally(
                    "I organize tasks on a board, listen to teammates, prioritize deadlines, and communicate updates clearly.",
                    $"req_{step}"
                );
            }

            Assert.AreEqual("completed", sm.Status);
            Assert.AreEqual(new List<int> { 1, 2, 3, 4, 5, 6, 7 }, mainSeen);
            Assert.LessOrEqual(followUps, 2);
            Assert.IsNotNull(sm.Result);
            Assert.AreEqual("software_developer", sm.Result.originalRoleId);
        }

        [Test]
        public void InterviewStateMachine_DuplicateRequestIdDoesNotDoubleRecord()
        {
            var sm = new InterviewStateMachine(_content, _assessment);
            sm.BeginNew("guest_dup", "data_analyst", preferDemo: true);

            sm.SubmitAnswerLocally("I clean missing rows before charting survey patterns.", "same_req_1");
            int countAfterFirst = sm.RecordedResponses.Count;

            sm.SubmitAnswerLocally("I clean missing rows before charting survey patterns.", "same_req_1");
            Assert.AreEqual(countAfterFirst, sm.RecordedResponses.Count);
        }

        [Test]
        public void Assessment_Scenario1_RecommendsProjectCoordinatorWithRealEvidence()
        {
            var responses = new List<InterviewResponseRecord>
            {
                new InterviewResponseRecord { responseId = "r1", questionId = "sd_q1", mainQuestionIndex = 1, answerText = "I organize tasks on a board with teammates and prioritize urgent deadlines." },
                new InterviewResponseRecord { responseId = "r2", questionId = "sd_q2", mainQuestionIndex = 2, answerText = "I listen to every classmate, facilitate discussion, and align the team on a fair plan." },
                new InterviewResponseRecord { responseId = "r3", questionId = "sd_q3", mainQuestionIndex = 3, answerText = "I divide the checklist across the group and schedule short updates together." },
                new InterviewResponseRecord { responseId = "r4", questionId = "sd_q4", mainQuestionIndex = 4, answerText = "I check dependencies, reassign tasks fairly, and communicate progress clearly." },
                new InterviewResponseRecord { responseId = "r5", questionId = "sd_q5", mainQuestionIndex = 5, answerText = "I explain concepts in plain language with a simple example." }
            };

            var res = _assessment.Evaluate("int_s1", "sess_s1", "software_developer", "demo", responses);
            Assert.IsFalse(res.insufficientEvidence);
            Assert.AreEqual("software_developer", res.originalRoleId);
            Assert.GreaterOrEqual(res.recommendations.Count, 1);
            Assert.LessOrEqual(res.recommendations.Count, 3);
            Assert.AreEqual("it_project_coordinator", res.recommendations[0].careerId);

            var validIds = new HashSet<string> { "r1", "r2", "r3", "r4", "r5" };
            foreach (var sk in res.skills)
            {
                foreach (var ev in sk.evidence)
                {
                    Assert.IsTrue(validIds.Contains(ev.responseId), "Evidence cited an unknown responseId!");
                }
            }
        }

        [Test]
        public void Assessment_InsufficientEvidence_DoesNotInventMatches()
        {
            var sm = new InterviewStateMachine(_content, _assessment);
            sm.BeginNew("guest_skip", "cybersecurity_analyst", preferDemo: true);
            for (int i = 0; i < 7; i++)
            {
                sm.SkipQuestionLocally($"skip_{i}");
            }

            Assert.AreEqual("completed", sm.Status);
            Assert.IsTrue(sm.Result.insufficientEvidence);
            Assert.AreEqual(0, sm.Result.recommendations.Count);
        }

        [Test]
        public void Missions_PlayableAwardsOnce_PreviewsCannotAwardXp()
        {
            var svc = new MissionService(_content, _progression);
            var prog = new PlayerProgress();

            // Preview mission must be rejected for completion XP
            var previewOut = svc.SubmitChoice(prog, "software_developer", "anything");
            Assert.IsFalse(previewOut.Accepted);
            Assert.AreEqual(0, prog.explorationXp);
            Assert.AreEqual(0, prog.unlockedBadgeIds.Count);

            // Playable pilot mission awards 25 XP + Problem Solver badge ONCE
            var first = svc.SubmitChoice(prog, "it_project_coordinator", "choice_priorities_deps");
            Assert.IsTrue(first.Accepted);
            Assert.IsTrue(first.XpNewlyAwarded);
            Assert.AreEqual(25, prog.explorationXp);
            Assert.IsTrue(prog.unlockedBadgeIds.Contains(ProgressionService.BadgeProblemSolver));

            // Retry with another choice works educationally, increments attempts, does NOT duplicate XP
            var retry = svc.SubmitChoice(prog, "it_project_coordinator", "choice_discuss_team");
            Assert.IsTrue(retry.Accepted);
            Assert.IsFalse(retry.XpNewlyAwarded);
            Assert.AreEqual(25, prog.explorationXp);
            Assert.AreEqual(2, prog.missionResults[0].attemptCount);
        }

        [Test]
        public void RoadmapBuilder_UpdatesForAllFiveRolesAndPersonalizesStrengths()
        {
            var builder = new RoadmapBuilder(_content);
            var sampleResult = new InterviewAssessmentResult
            {
                originalRoleId = "software_developer",
                skills = new List<SkillAssessmentItem>
                {
                    new SkillAssessmentItem { skillId = "planning", skillName = "Planning & Organization", level = "strongly_demonstrated", levelLabel = "Strongly Demonstrated" },
                    new SkillAssessmentItem { skillId = "teamwork", skillName = "Teamwork", level = "demonstrated", levelLabel = "Demonstrated" }
                }
            };

            foreach (var role in _content.GetAllCareersOrdered())
            {
                var vm = builder.Build(role.id, sampleResult);
                Assert.IsNotNull(vm);
                Assert.AreEqual(role.id, vm.CareerId);
                Assert.Greater(vm.SkillsToDevelop.Count, 0);
                Assert.Greater(vm.EntryLevelRoles.Count, 0);
            }

            var pcMap = builder.Build("it_project_coordinator", sampleResult);
            Assert.IsTrue(pcMap.PersonalizedFromInterview);
            Assert.IsTrue(pcMap.DemonstratedStrengths.Exists(s => s.Contains("Planning")));
        }

        [Test]
        public void Progression_DeduplicatesXpAndUnlocksCareerExplorerAtThreeBooths()
        {
            var prog = new PlayerProgress();
            Assert.IsTrue(_progression.RecordBoothVisit(prog, "software_developer"));
            Assert.IsFalse(_progression.RecordBoothVisit(prog, "software_developer")); // No farming!
            Assert.AreEqual(10, prog.explorationXp);

            _progression.RecordBoothVisit(prog, "cybersecurity_analyst");
            Assert.IsFalse(prog.unlockedBadgeIds.Contains(ProgressionService.BadgeCareerExplorer));

            _progression.RecordBoothVisit(prog, "data_analyst");
            Assert.AreEqual(30, prog.explorationXp);
            Assert.IsTrue(prog.unlockedBadgeIds.Contains(ProgressionService.BadgeCareerExplorer));
        }

        [Test]
        public void LocalSaveService_HandlesOptInCorruptSaveAndResetSafely()
        {
            var store = new InMemoryStore();
            var save = new LocalSaveService(store);

            var session = new GuestSession { sessionId = "guest_abc", originalRoleId = "software_developer" };
            session.progress.explorationXp = 40;
            var settings = new UserSettingsData { optInLocalSave = false };

            // Opt-in disabled -> must NOT persist
            Assert.IsFalse(save.SaveProgress(session, settings));
            Assert.IsFalse(save.HasValidSave());

            // Opt-in enabled -> persists cleanly
            settings.optInLocalSave = true;
            Assert.IsTrue(save.SaveProgress(session, settings));
            Assert.IsTrue(save.TryLoadSave(out var loaded));
            Assert.AreEqual(40, loaded.session.progress.explorationXp);

            // Corrupt JSON -> handled safely without exception
            store.SetString(LocalSaveService.SaveKey, "{corrupted json!!!");
            Assert.IsFalse(save.TryLoadSave(out _));

            // Reset clears cleanly
            save.DeleteSavedProgress();
            Assert.IsFalse(save.HasValidSave());
        }

        [Test]
        public void V1_1_Content_All35QuestionsHave3AssistedOptions_AndAll5RoadmapsHave4Stages()
        {
            var careers = _content.GetAllCareersOrdered();
            Assert.AreEqual(5, careers.Count);

            int totalMainQuestions = 0;
            foreach (var c in careers)
            {
                var bank = _content.GetInterviewBank(c.id);
                Assert.AreEqual(7, bank.questions.Count);
                foreach (var q in bank.questions)
                {
                    totalMainQuestions++;
                    Assert.IsNotNull(q.options, $"Missing assisted options on {q.id}");
                    Assert.AreEqual(3, q.options.Count, $"Expected 3 assisted options on {q.id}");
                    Assert.IsNotNull(q.followUpOptions, $"Missing follow-up options on {q.id}");
                    Assert.AreEqual(3, q.followUpOptions.Count, $"Expected 3 follow-up options on {q.id}");
                    foreach (var opt in q.options)
                    {
                        Assert.Greater(opt.Trim().Length, 15, $"Assisted option too short on {q.id}");
                    }
                }

                var roadmap = _content.GetRoadmapForCareer(c.id);
                Assert.IsNotNull(roadmap.stages, $"Missing V1.1 stages on roadmap {c.id}");
                Assert.AreEqual(4, roadmap.stages.Count, $"Expected 4 learning stages on roadmap {c.id}");
                foreach (var st in roadmap.stages)
                {
                    Assert.IsNotEmpty(st.title);
                    Assert.IsNotEmpty(st.objective);
                    Assert.IsNotEmpty(st.tools, $"Stage {st.stageNumber} on {c.id} missing tools");
                    Assert.IsNotEmpty(st.exercise);
                }
            }
            Assert.AreEqual(35, totalMainQuestions);
        }

        [Test]
        public void V1_1_InterviewStateMachine_ReturnsAssistedOptionsForBankQuestions_AndEmptyForDynamicAiFollowUp()
        {
            var sm = new InterviewStateMachine(_content, _assessment);
            sm.BeginNew("guest_opt", "software_developer", preferDemo: true);

            var mainOpts = sm.GetCurrentAssistedOptions();
            Assert.AreEqual(3, mainOpts.Count, "Main question should expose 3 authored assisted options");

            // Simulate dynamic Live AI follow-up whose prompt does not match the predefined bank followUpPrompt
            sm.SyncFromBackendStart("ai_1", "gemini", "Live AI active", new QuestionPayload
            {
                questionId = "sd_q1_ai_fu",
                mainQuestionIndex = 1,
                totalMainQuestions = 7,
                isFollowUp = true,
                prompt = "Can you describe what specific log message you checked first?"
            });
            var dynamicOpts = sm.GetCurrentAssistedOptions();
            Assert.AreEqual(0, dynamicOpts.Count, "Dynamic Live AI follow-up must not display unrelated canned choices");
        }

        [Test]
        public void V1_1_Assessment_OI04_NegationAwareAndTracksAnswerSourceProvenance()
        {
            var responses = new List<InterviewResponseRecord>
            {
                new InterviewResponseRecord
                {
                    responseId = "neg_1",
                    questionId = "sd_q1",
                    mainQuestionIndex = 1,
                    answerSource = "custom",
                    answerText = "I hate teamwork and I avoid collaborating with classmates or teammates."
                },
                new InterviewResponseRecord
                {
                    responseId = "pos_1",
                    questionId = "sd_q2",
                    mainQuestionIndex = 2,
                    answerSource = "preset_edited",
                    answerText = "I don't guess randomly, instead I inspect the logs and debug step by step."
                }
            };

            var res = _assessment.Evaluate("int_oi04", "sess_oi04", "software_developer", "demo", responses);
            var teamwork = res.skills.Find(s => s.skillId == "teamwork");
            Assert.IsNotNull(teamwork);
            Assert.AreEqual("insufficient", teamwork.level, "Negated teamwork mentions must not award positive credit");

            var problemSolving = res.skills.Find(s => s.skillId == "problem_solving");
            Assert.IsNotNull(problemSolving);
            Assert.AreNotEqual("insufficient", problemSolving.level, "Clause after 'instead' should still count");
            Assert.IsTrue(problemSolving.evidence.Exists(e => e.answerSource == "preset_edited"), "Evidence must preserve answerSource provenance");
        }
    }
}
