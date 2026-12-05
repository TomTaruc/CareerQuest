using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CareerQuest.Core;

namespace CareerQuest.Assessment
{
    /// <summary>
    /// Deterministic evidence-based skill assessment and career matching engine.
    /// Mirrors the server-side Python rubric so offline Demo / Fallback Mode produces
    /// genuine, responseId-linked educational feedback with zero fabricated claims.
    /// </summary>
    public class LocalAssessmentEngine
    {
        private static readonly Regex WordRegex = new Regex("[a-z0-9']+", RegexOptions.Compiled);
        private static readonly Regex ClauseSplitRegex = new Regex(@"[.!?;,\n]+", RegexOptions.Compiled);
        private static readonly HashSet<string> NegationCues = new HashSet<string>
        {
            "not", "never", "no", "dont", "don't", "didnt", "didn't",
            "wont", "won't", "wouldnt", "wouldn't", "cant", "can't",
            "cannot", "without", "avoid", "hate", "dislike", "refuse", "neither", "nor"
        };
        private static readonly HashSet<string> ContrastResets = new HashSet<string>
        {
            "but", "however", "instead", "though", "although", "yet"
        };

        private static readonly Dictionary<string, string> RoleExplanations = new Dictionary<string, string>
        {
            { "software_developer", "Your responses showed systematic problem-solving and interest in how software and tools behave when building or fixing features." },
            { "cybersecurity_analyst", "Your responses reflected careful attention to risks, verifying suspicious signs, and explaining safe actions calmly." },
            { "data_analyst", "Your responses highlighted checking information carefully, looking for patterns, and explaining findings clearly." },
            { "cloud_support_associate", "Your responses showed patience with users, calm troubleshooting, and clear status communication during service issues." },
            { "it_project_coordinator", "Your responses repeatedly showed practical teamwork, organizing tasks, balancing priorities, and keeping people aligned." }
        };

        private readonly CareerContentRepository _content;

        public LocalAssessmentEngine(CareerContentRepository content)
        {
            _content = content;
        }

        public InterviewAssessmentResult Evaluate(
            string interviewId,
            string sessionId,
            string originalRoleId,
            string providerMode,
            List<InterviewResponseRecord> responses)
        {
            var rubric = _content.RubricCatalog;
            var bank = _content.GetInterviewBank(originalRoleId);
            int minSubstantive = Math.Max(1, rubric.minSubstantiveAnswersForMatch);
            int minWords = Math.Max(1, rubric.minWordsForSubstantiveAnswer);

            int answeredMain = 0;
            int skippedMain = 0;
            int followUpsAnswered = 0;
            int substantiveCount = 0;

            var tokenized = new List<(InterviewResponseRecord rec, string lowered, HashSet<string> words, int count)>();

            foreach (var r in responses)
            {
                if (!r.isFollowUp)
                {
                    if (r.isSkipped) skippedMain++;
                    else answeredMain++;
                }
                else if (!r.isSkipped)
                {
                    followUpsAnswered++;
                }

                if (r.isSkipped || string.IsNullOrWhiteSpace(r.answerText)) continue;

                string lowered = r.answerText.ToLowerInvariant();
                var wordSet = new HashSet<string>();
                int count = 0;
                foreach (Match m in WordRegex.Matches(lowered))
                {
                    wordSet.Add(m.Value);
                    count++;
                }
                if (count >= minWords) substantiveCount++;
                tokenized.Add((r, lowered, wordSet, count));
            }

            var allSkills = new List<SkillAssessmentItem>();
            var skillScores = new Dictionary<string, int>();
            var skillRespIds = new Dictionary<string, List<string>>();
            var skillNames = new Dictionary<string, string>();

            foreach (var def in rubric.skills)
            {
                skillNames[def.id] = def.name;
                var evidenceList = new List<SkillEvidence>();
                int totalHits = 0;

                foreach (var entry in tokenized)
                {
                    if (entry.count < 2) continue;
                    var hits = MatchKeywords(entry.lowered, entry.words, def.keywords);
                    if (hits.Count > 0)
                    {
                        totalHits += hits.Count;
                        var topHits = hits.GetRange(0, Math.Min(4, hits.Count));
                        evidenceList.Add(new SkillEvidence
                        {
                            responseId = entry.rec.responseId,
                            questionId = entry.rec.questionId,
                            questionIndex = entry.rec.mainQuestionIndex,
                            matchedIndicators = topHits,
                            answerExcerpt = MakeExcerpt(entry.rec.answerText),
                            answerSource = string.IsNullOrEmpty(entry.rec.answerSource) ? "custom" : entry.rec.answerSource
                        });
                    }
                }

                (string level, int score, string label) = ClassifyLevel(evidenceList.Count, totalHits);
                skillScores[def.id] = score;
                var rids = new List<string>();
                foreach (var ev in evidenceList) rids.Add(ev.responseId);
                skillRespIds[def.id] = rids;

                string explanation;
                if (level == "insufficient")
                {
                    explanation = "There was not enough evidence in your submitted answers to evaluate this skill yet. Missing evidence does not mean you lack this skill.";
                }
                else
                {
                    var qNums = new SortedSet<int>();
                    foreach (var ev in evidenceList) qNums.Add(ev.questionIndex);
                    var qLabels = new List<string>();
                    foreach (int q in qNums)
                    {
                        if (qLabels.Count >= 3) break;
                        qLabels.Add($"Q{q}");
                    }
                    string reason = "referenced in " + string.Join(", ", qLabels);
                    explanation = (def.evidenceSummaryTemplate ?? "Demonstrated ({reason}).").Replace("{reason}", reason);
                }

                allSkills.Add(new SkillAssessmentItem
                {
                    skillId = def.id,
                    skillName = def.name,
                    category = def.category,
                    level = level,
                    levelLabel = label,
                    explanation = explanation,
                    evidence = evidenceList
                });
            }

            int demonstratedCount = 0;
            foreach (var s in allSkills)
            {
                if (s.level != "insufficient") demonstratedCount++;
            }

            bool insufficient = substantiveCount < minSubstantive || demonstratedCount < 2;
            var recommendations = new List<CareerRecommendation>();
            string insufficientMsg = string.Empty;

            if (insufficient)
            {
                insufficientMsg =
                    "More information is needed before suggesting career matches. Several questions were skipped or had very brief answers, so CareerQuest will not guess. You can retry this interview, explore your original career, or return to the lobby.";
            }
            else
            {
                recommendations = MatchCareers(originalRoleId, skillScores, skillRespIds, skillNames);
                if (recommendations.Count == 0)
                {
                    insufficient = true;
                    insufficientMsg =
                        "Your answers did not provide enough specific skill signals to support a reliable career match yet. Try answering a few more scenarios in detail, or explore any booth directly from the lobby.";
                }
            }

            var visibleSkills = new List<SkillAssessmentItem>();
            foreach (var s in allSkills)
            {
                if (s.category == "core" || s.evidence.Count > 0)
                {
                    visibleSkills.Add(s);
                }
            }

            string sourceLabel = providerMode == "demo"
                ? "Demonstration Mode (Deterministic Local Rubric)"
                : "Fallback Mode (Offline Predefined Questions + Deterministic Rubric)";

            return new InterviewAssessmentResult
            {
                interviewId = interviewId,
                sessionId = sessionId,
                originalRoleId = originalRoleId,
                status = "completed",
                assessmentSource = providerMode,
                assessmentSourceLabel = sourceLabel,
                disclaimer = _content.InterviewsCatalog.disclaimer,
                closingDialogue = bank != null ? bank.closingDialogue : "Thank you for completing the practice interview!",
                answeredMainQuestions = answeredMain,
                skippedMainQuestions = skippedMain,
                followUpsAnswered = followUpsAnswered,
                insufficientEvidence = insufficient,
                insufficientEvidenceMessage = insufficientMsg,
                skills = visibleSkills,
                recommendations = recommendations
            };
        }

        private List<CareerRecommendation> MatchCareers(
            string originalRoleId,
            Dictionary<string, int> skillScores,
            Dictionary<string, List<string>> skillRespIds,
            Dictionary<string, string> skillNames)
        {
            var candidates = new List<(int negScore, int negSkills, int order, CareerRole role, List<string> skills, List<string> respIds)>();

            foreach (var career in _content.GetAllCareersOrdered())
            {
                int weightedTotal = 0;
                var matchedSkills = new List<string>();
                var respIds = new List<string>();
                var seenResp = new HashSet<string>();

                foreach (var sw in career.skillWeights)
                {
                    if (skillScores.TryGetValue(sw.skill, out int lvlScore) && lvlScore > 0)
                    {
                        weightedTotal += lvlScore * sw.weight;
                        matchedSkills.Add(skillNames.TryGetValue(sw.skill, out var sn) ? sn : sw.skill);
                        if (skillRespIds.TryGetValue(sw.skill, out var ids))
                        {
                            foreach (var rid in ids)
                            {
                                if (seenResp.Add(rid)) respIds.Add(rid);
                            }
                        }
                    }
                }

                if (weightedTotal >= 6 && matchedSkills.Count >= 2 && respIds.Count > 0)
                {
                    candidates.Add((-weightedTotal, -matchedSkills.Count, career.order, career, matchedSkills, respIds));
                }
            }

            candidates.Sort((a, b) =>
            {
                int cmp = a.negScore.CompareTo(b.negScore);
                if (cmp != 0) return cmp;
                cmp = a.negSkills.CompareTo(b.negSkills);
                if (cmp != 0) return cmp;
                return a.order.CompareTo(b.order);
            });

            var results = new List<CareerRecommendation>();
            var seenCareers = new HashSet<string>();

            for (int i = 0; i < candidates.Count && results.Count < 3; i++)
            {
                var c = candidates[i];
                if (!seenCareers.Add(c.role.id)) continue;

                string baseReason = RoleExplanations.TryGetValue(c.role.id, out var exp)
                    ? exp
                    : "Your practice responses showed strengths aligned with this career path.";
                int take = Math.Min(3, c.skills.Count);
                string skillSummary = string.Join(", ", c.skills.GetRange(0, take));
                int takeIds = Math.Min(6, c.respIds.Count);

                results.Add(new CareerRecommendation
                {
                    careerId = c.role.id,
                    careerName = c.role.name,
                    shortDescription = c.role.summary,
                    reason = $"{baseReason} Supported by demonstrated signals in: {skillSummary}.",
                    demonstratedSkills = c.skills,
                    supportingResponseIds = c.respIds.GetRange(0, takeIds),
                    isOriginalRole = c.role.id == originalRoleId
                });
            }

            return results;
        }

        private static List<string> MatchKeywords(string lowered, HashSet<string> words, List<string> keywords)
        {
            var clauses = new List<List<string>>();
            foreach (string rawClause in ClauseSplitRegex.Split(lowered))
            {
                var tokens = new List<string>();
                foreach (Match m in WordRegex.Matches(rawClause))
                {
                    tokens.Add(m.Value);
                }
                if (tokens.Count > 0) clauses.Add(tokens);
            }

            var matched = new List<string>();
            foreach (var kw in keywords)
            {
                var kwTokens = new List<string>();
                foreach (Match m in WordRegex.Matches(kw.ToLowerInvariant()))
                {
                    kwTokens.Add(m.Value);
                }
                if (kwTokens.Count == 0) continue;

                bool foundPositive = false;
                foreach (var clause in clauses)
                {
                    int n = kwTokens.Count;
                    for (int i = 0; i <= clause.Count - n; i++)
                    {
                        bool eq = true;
                        for (int j = 0; j < n; j++)
                        {
                            if (clause[i + j] != kwTokens[j]) { eq = false; break; }
                        }
                        if (eq && !IsNegatedInClause(clause, i))
                        {
                            foundPositive = true;
                            break;
                        }
                    }
                    if (foundPositive) break;
                }
                if (foundPositive) matched.Add(kw);
            }
            return matched;
        }

        private static bool IsNegatedInClause(List<string> tokens, int matchIdx)
        {
            bool negated = false;
            for (int i = 0; i < matchIdx; i++)
            {
                if (NegationCues.Contains(tokens[i])) negated = true;
                else if (ContrastResets.Contains(tokens[i])) negated = false;
            }
            return negated;
        }

        private static (string level, int score, string label) ClassifyLevel(int evidenceCount, int totalHits)
        {
            if (evidenceCount == 0 || totalHits == 0)
                return ("insufficient", 0, "Insufficient Evidence");
            if (evidenceCount == 1 && totalHits <= 1)
                return ("emerging", 1, "Emerging Evidence");
            if (evidenceCount >= 3 || (evidenceCount >= 2 && totalHits >= 5))
                return ("strongly_demonstrated", 3, "Strongly Demonstrated");
            return ("demonstrated", 2, "Demonstrated");
        }

        private static string MakeExcerpt(string raw, int maxLen = 110)
        {
            string clean = Regex.Replace(raw.Trim(), @"\s+", " ");
            return clean.Length <= maxLen ? clean : clean.Substring(0, maxLen - 3).TrimEnd() + "...";
        }
    }
}
