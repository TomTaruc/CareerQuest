using System.Collections.Generic;
using CareerQuest.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CareerQuest.UI
{
    /// <summary>
    /// CareerQuest V1.1 Results Screen (Sections 14, 15, 16, 22).
    /// Organized into three clear sections: 1. Your Skills (cards with icons & expandable View Evidence),
    /// 2. Careers to Explore (<=3 recommendation cards or constructive More Practice Needed),
    /// and 3. Next Steps.
    /// </summary>
    public class ResultsViewController : MonoBehaviour
    {
        private Canvas _canvas;

        private void Start()
        {
            var mgr = GuestSessionManager.EnsureExists();
            var result = mgr.LatestAssessment;

            var hudGo = new GameObject("ResultsHUD");
            var hud = hudGo.AddComponent<PersistentHudController>();
            hud.BuildHud(SceneNames.ResultsView, showTouchPad: false, includeQuickBooths: false);

            BuildUi(mgr, result);
        }

        private void BuildUi(GuestSessionManager mgr, InterviewAssessmentResult result)
        {
            _canvas = PixelUITheme.CreateResponsiveCanvas("ResultsCanvas", sortOrder: 15);
            bool compact = PixelUITheme.IsPortraitViewport;

            var bg = PixelUITheme.CreateSolidBox(_canvas.transform, "Bg", PixelUITheme.Navy);
            PixelUITheme.Stretch(bg.rectTransform);

            var frame = PixelUITheme.CreatePanel(_canvas.transform, "ResultsFrame", dark: false);
            PixelUITheme.Stretch(frame.rectTransform, compact ? 10f : 24f, 14f, compact ? 10f : 24f, 64f);
            PixelUITheme.AddVerticalLayout(frame.gameObject, PixelUITheme.Space12, compact ? 12 : 18);

            if (result == null)
            {
                PixelUITheme.CreateLabel(frame.transform, "EmptyHdr", "No Interview Results Yet", PixelUITheme.TypeTitle, PixelUITheme.Navy, FontStyles.Bold);
                PixelUITheme.CreateLabel(frame.transform, "EmptyBody",
                    "Enter any career office in the lobby and finish a practice interview to see your skills and career suggestions.",
                    PixelUITheme.TypeBody, PixelUITheme.TextDark);
                PixelUITheme.CreateButton(frame.transform, "BackBtn", "Back to Lobby", () => mgr.NavigateTo(SceneNames.CareerLobby), "teal", PixelUITheme.MinTouchHeight);
                return;
            }

            CareerRole origRole = mgr.Content.GetCareer(result.originalRoleId);
            string origName = origRole != null ? origRole.name : result.originalRoleId;

            // Header bar
            var header = PixelUITheme.CreateSolidBox(frame.transform, "Header", PixelUITheme.Navy);
            var hle = header.gameObject.AddComponent<LayoutElement>();
            hle.minHeight = 68f;
            hle.preferredHeight = 68f;
            PixelUITheme.AddHorizontalLayout(header.gameObject, 12f, 12, TextAnchor.MiddleLeft);

            PixelUITheme.CreateIcon(header.transform, "RoleIco", PixelUITheme.Catalog?.GetRoleIcon(result.originalRoleId), 40f);

            var hCol = new GameObject("HeaderText", typeof(RectTransform));
            hCol.transform.SetParent(header.transform, false);
            hCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
            PixelUITheme.AddVerticalLayout(hCol, 2f, 0);
            PixelUITheme.CreateLabel(hCol.transform, "Title", $"Interview Results — {origName}", compact ? 18f : 22f, PixelUITheme.CreamHi, FontStyles.Bold);
            string modeLabel = result.assessmentSource switch
            {
                "gemini" => "Live AI",
                "demo" => "Demonstration",
                _ => "Fallback"
            };
            PixelUITheme.CreateLabel(hCol.transform, "Meta",
                $"Mode: {modeLabel}   ·   Answered {result.answeredMainQuestions} of 7   ·   Practice feedback only",
                13f, PixelUITheme.Mint);

            var (scroll, content) = PixelUITheme.CreateScrollView(frame.transform, "ResultsScroll", 14f, 6);
            scroll.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // When evidence is insufficient, show the encouraging More Practice Needed guidance FIRST at the top
            if (result.insufficientEvidence)
            {
                BuildInsufficientEvidenceCard(content, mgr, origName);
            }

            // ==================== SECTION 1: YOUR SKILLS ====================
            PixelUITheme.CreateLabel(content, "SkillsSectionHdr", "1. Your Skills", PixelUITheme.TypeHeading, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(content, "SkillsNote",
                "Based on the responses you shared in this practice interview — not a formal test or employability score.",
                PixelUITheme.TypeSecondary, PixelUITheme.TextMuted);

            var coreSkills = new List<SkillAssessmentItem>();
            var supportingSkills = new List<SkillAssessmentItem>();
            foreach (var sk in result.skills)
            {
                if (sk.category == "supporting") supportingSkills.Add(sk);
                else coreSkills.Add(sk);
            }

            foreach (var skill in coreSkills)
            {
                BuildSkillCard(content, skill);
            }

            if (supportingSkills.Count > 0)
            {
                PixelUITheme.CreateLabel(content, "SuppHdr", "Additional Skills Highlighted", 17f, PixelUITheme.Navy, FontStyles.Bold);
                foreach (var skill in supportingSkills)
                {
                    BuildSkillCard(content, skill);
                }
            }

            // ==================== SECTION 2: CAREERS TO EXPLORE ====================
            if (!result.insufficientEvidence)
            {
                PixelUITheme.CreateLabel(content, "MatchSectionHdr", "2. Careers to Explore", PixelUITheme.TypeHeading, PixelUITheme.Teal, FontStyles.Bold);

                if (result.recommendations == null || result.recommendations.Count == 0)
                {
                    BuildInsufficientEvidenceCard(content, mgr, origName);
                }
                else
                {
                    foreach (var rec in result.recommendations)
                    {
                        BuildRecommendationCard(content, mgr, rec);
                    }
                }
            }

            // ==================== SECTION 3: NEXT STEPS ====================
            PixelUITheme.CreateLabel(content, "NextSectionHdr", "3. Next Steps", PixelUITheme.TypeHeading, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(content, "NextHint",
                "You can try any suggested career above, keep exploring your original choice, or return to the lobby anytime.",
                14f, PixelUITheme.TextMuted);

            var footer = new GameObject("FooterRow", typeof(RectTransform));
            footer.transform.SetParent(frame.transform, false);
            PixelUITheme.AddHorizontalLayout(footer, 10f, 0, TextAnchor.MiddleRight);

            var keepBtn = PixelUITheme.CreateButton(footer.transform, "KeepOriginalBtn", $"Keep My Original Role ({origName})", () =>
            {
                mgr.KeepOriginalCareer();
                mgr.NavigateTo(result.insufficientEvidence ? SceneNames.CareerRoadmap : SceneNames.TrialMission);
            }, "dark", PixelUITheme.MinTouchHeight, compact ? 14f : 15f);
            keepBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var lobbyBtn = PixelUITheme.CreateButton(footer.transform, "BackLobbyBtn", "Back to Lobby", () =>
            {
                mgr.NavigateTo(SceneNames.CareerLobby);
            }, "cream", PixelUITheme.MinTouchHeight, 15f);
            lobbyBtn.gameObject.AddComponent<LayoutElement>().minWidth = compact ? 130f : 165f;
        }

        private static void BuildSkillCard(Transform parent, SkillAssessmentItem skill)
        {
            bool hasEvidence = skill.level != "insufficient" && skill.evidence != null && skill.evidence.Count > 0;
            var card = PixelUITheme.CreateSolidBox(parent, "Skill_" + skill.skillId, PixelUITheme.CreamHi);
            PixelUITheme.AddVerticalLayout(card.gameObject, 6f, 12);

            var topRow = new GameObject("TopRow", typeof(RectTransform));
            topRow.transform.SetParent(card.transform, false);
            PixelUITheme.AddHorizontalLayout(topRow, 10f, 0, TextAnchor.MiddleLeft);

            PixelUITheme.CreateIcon(topRow.transform, "Icon", PixelUITheme.Catalog?.GetSkillIcon(skill.skillId), 30f);

            var nameLbl = PixelUITheme.CreateLabel(topRow.transform, "Name", skill.skillName, 17f, PixelUITheme.Navy, FontStyles.Bold);
            nameLbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            string levelText = hasEvidence ? skill.levelLabel : "Not enough evidence yet.";
            Color pillCol = skill.level switch
            {
                "strongly_demonstrated" => PixelUITheme.Teal,
                "demonstrated" => PixelUITheme.Hex("#577F9C"),
                "emerging" => PixelUITheme.Wood,
                _ => PixelUITheme.Gray
            };
            Color pillTxtCol = hasEvidence ? PixelUITheme.TextLight : PixelUITheme.Navy;
            PixelUITheme.CreateStatusPill(topRow.transform, "LevelPill", levelText, pillCol, pillTxtCol, minWidth: 195f);

            string shortExplain = hasEvidence
                ? skill.explanation
                : "Not enough evidence yet in your responses. Missing evidence does not mean you lack this skill.";
            PixelUITheme.CreateLabel(card.transform, "Explain", shortExplain, 15f, PixelUITheme.TextDark);

            // Expandable View Evidence action (Section 14 — hides internal IDs while preserving excerpts)
            if (hasEvidence)
            {
                var (_, evBody) = PixelUITheme.CreateCollapsibleSection(card.transform, "EvidenceToggle", $"View Evidence ({skill.evidence.Count})", startExpanded: false);
                foreach (var ev in skill.evidence)
                {
                    string srcTag = ev.answerSource switch
                    {
                        "preset" => "Selected approach",
                        "preset_edited" => "Edited approach",
                        _ => "Your response"
                    };
                    PixelUITheme.CreateLabel(
                        evBody.transform,
                        "Ev_" + ev.responseId,
                        $"Question {ev.questionIndex} ({srcTag}): \"{ev.answerExcerpt}\"",
                        14f,
                        PixelUITheme.TextMuted,
                        FontStyles.Italic,
                        TextAlignmentOptions.Left,
                        allowRichText: false
                    );
                }
            }
        }

        private static void BuildRecommendationCard(Transform parent, GuestSessionManager mgr, CareerRecommendation rec)
        {
            var roleDef = mgr.Content.GetCareer(rec.careerId);
            var card = PixelUITheme.CreateSolidBox(parent, "Rec_" + rec.careerId, PixelUITheme.CreamHi);
            PixelUITheme.AddVerticalLayout(card.gameObject, 8f, 14);

            var stripe = PixelUITheme.CreateSolidBox(card.transform, "Stripe",
                roleDef != null ? PixelUITheme.Hex(roleDef.accentHex) : PixelUITheme.Teal);
            var sle = stripe.gameObject.AddComponent<LayoutElement>();
            sle.minHeight = 46f;
            sle.preferredHeight = 46f;
            PixelUITheme.AddHorizontalLayout(stripe.gameObject, 10f, 8, TextAnchor.MiddleLeft);

            PixelUITheme.CreateIcon(stripe.transform, "RoleIcon", PixelUITheme.Catalog?.GetRoleIcon(rec.careerId), 28f);
            string badgeSuffix = rec.isOriginalRole ? "  (Your Original Role)" : "  (Suggested Discovery)";
            var titleLbl = PixelUITheme.CreateLabel(stripe.transform, "Title", rec.careerName + badgeSuffix, 17f, PixelUITheme.TextLight, FontStyles.Bold);
            titleLbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            PixelUITheme.CreateLabel(card.transform, "ShortDesc", rec.shortDescription, 14f, PixelUITheme.TextMuted);
            PixelUITheme.CreateLabel(card.transform, "WhyHdr", "Why explore this role?", 15f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(card.transform, "Reason", rec.reason, 15f, PixelUITheme.TextDark);

            if (rec.demonstratedSkills != null && rec.demonstratedSkills.Count > 0)
            {
                PixelUITheme.CreateLabel(card.transform, "SkillsRow",
                    "Related demonstrated skills: " + string.Join("  ·  ", rec.demonstratedSkills),
                    13f, PixelUITheme.Navy, FontStyles.Bold);
            }

            string targetId = rec.careerId;
            PixelUITheme.CreateButton(card.transform, "Try_" + targetId, $"Try This Career ({rec.careerName})", () =>
            {
                // Preserves originalRoleId while updating selectedRoleId!
                mgr.SetSelectedCareer(targetId);
                mgr.NavigateTo(SceneNames.TrialMission);
            }, "teal", PixelUITheme.MinTouchHeight, 16f);
        }

        private static void BuildInsufficientEvidenceCard(Transform parent, GuestSessionManager mgr, string origName)
        {
            var card = PixelUITheme.CreateSolidBox(parent, "MorePracticeCard", new Color(0.96f, 0.92f, 0.84f, 1f));
            PixelUITheme.AddVerticalLayout(card.gameObject, 10f, 16);

            PixelUITheme.CreateLabel(card.transform, "Hdr", "More Practice Needed", 20f, PixelUITheme.Navy, FontStyles.Bold);
            PixelUITheme.CreateLabel(card.transform, "Msg",
                "We need more information before suggesting careers. Try answering a few more scenarios in detail, or open a starter roadmap for your original career.",
                PixelUITheme.TypeBody, PixelUITheme.TextDark);

            var row = new GameObject("Actions", typeof(RectTransform));
            row.transform.SetParent(card.transform, false);
            PixelUITheme.AddHorizontalLayout(row, 10f, 0, TextAnchor.MiddleLeft);

            var retryBtn = PixelUITheme.CreateButton(row.transform, "RetryBtn", "Retry Interview", () =>
            {
                mgr.KeepOriginalCareer();
                mgr.NavigateTo(SceneNames.InterviewRoom);
            }, "teal", PixelUITheme.MinTouchHeight, 15f);
            retryBtn.gameObject.AddComponent<LayoutElement>().minWidth = 160f;

            var origBtn = PixelUITheme.CreateButton(row.transform, "ExploreOrigBtn", $"Explore Original Career ({origName})", () =>
            {
                mgr.KeepOriginalCareer();
                mgr.NavigateTo(SceneNames.CareerRoadmap);
            }, "dark", PixelUITheme.MinTouchHeight, 15f);
            origBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        }
    }
}
