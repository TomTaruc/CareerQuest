using System.Collections.Generic;
using CareerQuest.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CareerQuest.UI
{
    /// <summary>
    /// Displays Core Feature 2 (Evidence-Based Skill Assessment) and
    /// Core Feature 3 (Explainable Career Matching) with honest source labeling,
    /// responseId-referenced excerpts, insufficient-evidence handling, and separate
    /// originalRoleId vs selectedRoleId navigation.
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

            var bg = PixelUITheme.CreateSolidBox(_canvas.transform, "Bg", PixelUITheme.Navy);
            PixelUITheme.Stretch(bg.rectTransform);

            var frame = PixelUITheme.CreatePanel(_canvas.transform, "ResultsFrame", dark: false);
            PixelUITheme.Stretch(frame.rectTransform, 24f, 16f, 24f, 66f);
            PixelUITheme.AddVerticalLayout(frame.gameObject, 10f, 18);

            if (result == null)
            {
                PixelUITheme.CreateLabel(frame.transform, "EmptyHdr", "No Interview Results Available", 22f, PixelUITheme.Navy, FontStyles.Bold);
                PixelUITheme.CreateLabel(frame.transform, "EmptyBody",
                    "Visit any of the five booths in the Career Fair Lobby and complete a practice interview to see your skills snapshot and career suggestions.",
                    16f, PixelUITheme.TextDark);
                PixelUITheme.CreateButton(frame.transform, "BackBtn", "Return to Lobby", () => mgr.NavigateTo(SceneNames.CareerLobby), "teal", 46f);
                return;
            }

            CareerRole origRole = mgr.Content.GetCareer(result.originalRoleId);
            string origName = origRole != null ? origRole.name : result.originalRoleId;

            // Header bar
            var header = PixelUITheme.CreateSolidBox(frame.transform, "Header", PixelUITheme.Navy);
            header.gameObject.AddComponent<LayoutElement>().minHeight = 68f;
            PixelUITheme.AddVerticalLayout(header.gameObject, 3f, 10);
            PixelUITheme.CreateLabel(header.transform, "Title",
                $"PRACTICE INTERVIEW RESULTS — {origName.ToUpperInvariant()}",
                20f, PixelUITheme.CreamHi, FontStyles.Bold);
            PixelUITheme.CreateLabel(header.transform, "SourceMeta",
                $"Assessment Source: {result.assessmentSourceLabel}   |   Answered: {result.answeredMainQuestions}/7   |   Skipped: {result.skippedMainQuestions}",
                13f, PixelUITheme.Mint);

            // Scrollable results body
            var (scroll, content) = PixelUITheme.CreateScrollView(frame.transform, "ResultsScroll", 12f, 6);
            scroll.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // Closing NPC note + Educational Disclaimer
            PixelUITheme.CreateLabel(content, "Closing", $"\"{result.closingDialogue}\"", 15f, PixelUITheme.Navy, FontStyles.Italic);
            PixelUITheme.CreateLabel(content, "Disclaimer",
                "Note: CareerQuest is a fictional career exploration experience. Its feedback is intended for practice and learning, not official hiring, psychological assessment, or professional certification.",
                13f, PixelUITheme.TextMuted);

            // ---------- Section 1: Evidence-Based Skill Assessment ----------
            PixelUITheme.CreateLabel(content, "SkillsHdr", "1. PRACTICE SKILLS SNAPSHOT (EVIDENCE-BASED)", 18f, PixelUITheme.Teal, FontStyles.Bold);

            foreach (var skill in result.skills)
            {
                var sCard = PixelUITheme.CreateSolidBox(content, "Skill_" + skill.skillId, PixelUITheme.CreamHi);
                PixelUITheme.AddVerticalLayout(sCard.gameObject, 4f, 12);

                var topRow = new GameObject("TopRow", typeof(RectTransform));
                topRow.transform.SetParent(sCard.transform, false);
                PixelUITheme.AddHorizontalLayout(topRow, 10f, 0, TextAnchor.MiddleLeft);

                var nameLbl = PixelUITheme.CreateLabel(topRow.transform, "Name", skill.skillName, 16f, PixelUITheme.Navy, FontStyles.Bold);
                nameLbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

                Color lvlColor = skill.level switch
                {
                    "strongly_demonstrated" => PixelUITheme.Teal,
                    "demonstrated" => PixelUITheme.Hex("#577F9C"),
                    "emerging" => PixelUITheme.Wood,
                    _ => PixelUITheme.TextMuted
                };
                var badgeBox = PixelUITheme.CreateSolidBox(topRow.transform, "LvlPill", lvlColor);
                var ble = badgeBox.gameObject.AddComponent<LayoutElement>();
                ble.minWidth = 175f;
                ble.minHeight = 28f;
                var bTxt = PixelUITheme.CreateLabel(badgeBox.transform, "Txt", skill.levelLabel, 13f, PixelUITheme.TextLight, FontStyles.Bold, TextAlignmentOptions.Center);
                PixelUITheme.Stretch(bTxt.rectTransform, 6, 2, 6, 2);

                PixelUITheme.CreateLabel(sCard.transform, "Exp", skill.explanation, 14f, PixelUITheme.TextDark);

                // Cite actual submitted answers (never invented quotes, richText disabled!)
                if (skill.evidence != null && skill.evidence.Count > 0)
                {
                    int showCount = Mathf.Min(2, skill.evidence.Count);
                    for (int i = 0; i < showCount; i++)
                    {
                        var ev = skill.evidence[i];
                        PixelUITheme.CreateLabel(
                            sCard.transform,
                            $"Ev_{i}",
                            $"  From Q{ev.questionIndex} ({ev.responseId}): \"{ev.answerExcerpt}\"",
                            13f,
                            PixelUITheme.TextMuted,
                            FontStyles.Italic,
                            TextAlignmentOptions.Left,
                            allowRichText: false
                        );
                    }
                }
            }

            // ---------- Section 2: Explainable Career Matching ----------
            PixelUITheme.CreateLabel(content, "MatchHdr", "2. EXPLAINED CAREER SUGGESTIONS (UP TO 3)", 18f, PixelUITheme.Teal, FontStyles.Bold);

            if (result.insufficientEvidence || result.recommendations == null || result.recommendations.Count == 0)
            {
                var warnCard = PixelUITheme.CreateSolidBox(content, "InsufficientCard", new Color(0.95f, 0.90f, 0.80f, 1f));
                PixelUITheme.AddVerticalLayout(warnCard.gameObject, 8f, 14);
                PixelUITheme.CreateLabel(warnCard.transform, "WarnTitle", "More Information Needed for Career Suggestions", 16f, PixelUITheme.Navy, FontStyles.Bold);
                PixelUITheme.CreateLabel(warnCard.transform, "WarnBody",
                    string.IsNullOrEmpty(result.insufficientEvidenceMessage)
                        ? "Not enough answers were provided to suggest career matches safely. CareerQuest will not invent unsupported recommendations."
                        : result.insufficientEvidenceMessage,
                    14f, PixelUITheme.TextDark);

                var optRow = new GameObject("InsufficientActions", typeof(RectTransform));
                optRow.transform.SetParent(warnCard.transform, false);
                PixelUITheme.AddHorizontalLayout(optRow, 10f, 0, TextAnchor.MiddleLeft);

                var retryBtn = PixelUITheme.CreateButton(optRow.transform, "RetryIntBtn", "Retry Interview", () =>
                {
                    mgr.KeepOriginalCareer();
                    mgr.NavigateTo(SceneNames.InterviewRoom);
                }, "teal", 42f, 14f);
                retryBtn.gameObject.AddComponent<LayoutElement>().minWidth = 160f;

                var origBtn = PixelUITheme.CreateButton(optRow.transform, "ExploreOrigBtn", $"Keep Exploring {origName}", () =>
                {
                    mgr.KeepOriginalCareer();
                    mgr.NavigateTo(SceneNames.TrialMission);
                }, "dark", 42f, 14f);
                origBtn.gameObject.AddComponent<LayoutElement>().minWidth = 220f;
            }
            else
            {
                foreach (var rec in result.recommendations)
                {
                    var roleDef = mgr.Content.GetCareer(rec.careerId);
                    var rCard = PixelUITheme.CreateSolidBox(content, "Rec_" + rec.careerId, PixelUITheme.CreamHi);
                    PixelUITheme.AddVerticalLayout(rCard.gameObject, 6f, 14);

                    var stripe = PixelUITheme.CreateSolidBox(rCard.transform, "Stripe",
                        roleDef != null ? PixelUITheme.Hex(roleDef.accentHex) : PixelUITheme.Teal);
                    stripe.gameObject.AddComponent<LayoutElement>().minHeight = 36f;
                    string tag = rec.isOriginalRole ? " (Your Original Booth)" : " (Recommended Discovery)";
                    var stLbl = PixelUITheme.CreateLabel(stripe.transform, "Name", rec.careerName + tag, 16f, PixelUITheme.TextLight, FontStyles.Bold, TextAlignmentOptions.Left);
                    PixelUITheme.Stretch(stLbl.rectTransform, 10, 4, 10, 4);

                    PixelUITheme.CreateLabel(rCard.transform, "Reason", "Why suggested: " + rec.reason, 14f, PixelUITheme.TextDark);
                    PixelUITheme.CreateLabel(rCard.transform, "Desc", rec.shortDescription, 13f, PixelUITheme.TextMuted);

                    if (rec.supportingResponseIds != null && rec.supportingResponseIds.Count > 0)
                    {
                        PixelUITheme.CreateLabel(rCard.transform, "Refs",
                            "Supporting response IDs: " + string.Join(", ", rec.supportingResponseIds),
                            12f, PixelUITheme.TextMuted);
                    }

                    string targetId = rec.careerId;
                    var missionDef = mgr.Content.GetMissionForCareer(targetId);
                    string tryLabel = missionDef != null && missionDef.isPlayable
                        ? $"Try This Career — Play Mission ({rec.careerName})"
                        : $"Try This Career — Preview Mission & Roadmap ({rec.careerName})";

                    var tryBtn = PixelUITheme.CreateButton(rCard.transform, "Try_" + targetId, tryLabel, () =>
                    {
                        // Updates selectedRoleId while preserving originalRoleId!
                        mgr.SetSelectedCareer(targetId);
                        mgr.NavigateTo(SceneNames.TrialMission);
                    }, "teal", 44f, 15f);
                }
            }

            // Bottom persistent choice footer
            var footer = new GameObject("FooterRow", typeof(RectTransform));
            footer.transform.SetParent(frame.transform, false);
            PixelUITheme.AddHorizontalLayout(footer, 10f, 0, TextAnchor.MiddleRight);

            var keepBtn = PixelUITheme.CreateButton(footer.transform, "KeepOriginalBtn", $"Keep Exploring My Original Role ({origName})", () =>
            {
                mgr.KeepOriginalCareer();
                mgr.NavigateTo(SceneNames.TrialMission);
            }, "dark", 46f, 15f);
            keepBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var lobbyBtn = PixelUITheme.CreateButton(footer.transform, "ReturnLobbyBtn", "Return to Lobby", () =>
            {
                mgr.NavigateTo(SceneNames.CareerLobby);
            }, "cream", 46f, 15f);
            lobbyBtn.gameObject.AddComponent<LayoutElement>().minWidth = 175f;
        }
    }
}
