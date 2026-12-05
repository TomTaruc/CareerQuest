using CareerQuest.Core;
using CareerQuest.Roadmaps;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CareerQuest.UI
{
    /// <summary>
    /// CareerQuest V1.1 Personalized Technical Career Roadmap (Sections 19, 22, 24).
    /// Reusable vertical milestone progression timeline for all 5 roles:
    /// Overview -> Demonstrated Approaches (if interviewed) -> 4 Collapsible Technical Learning Stages
    /// (Topic, Explanation, Objective, Tools, Practice Exercise) -> Portfolio Projects ->
    /// Possible Entry-Level Roles -> Longer-Term Direction -> What to Practice Next.
    /// </summary>
    public class RoadmapViewController : MonoBehaviour
    {
        private Canvas _canvas;

        private void Start()
        {
            var mgr = GuestSessionManager.EnsureExists();
            string careerId = !string.IsNullOrEmpty(mgr.ActiveSession.selectedRoleId)
                ? mgr.ActiveSession.selectedRoleId
                : (!string.IsNullOrEmpty(mgr.ActiveSession.originalRoleId)
                    ? mgr.ActiveSession.originalRoleId
                    : "software_developer");

            mgr.RecordRoadmapOpened(careerId);
            var vm = mgr.Roadmaps.Build(careerId, mgr.LatestAssessment);

            var hudGo = new GameObject("RoadmapHUD");
            var hud = hudGo.AddComponent<PersistentHudController>();
            hud.BuildHud(SceneNames.CareerRoadmap, showTouchPad: false, includeQuickBooths: false);

            BuildUi(mgr, vm);
        }

        private void BuildUi(GuestSessionManager mgr, PersonalizedRoadmapViewModel vm)
        {
            _canvas = PixelUITheme.CreateResponsiveCanvas("RoadmapCanvas", sortOrder: 15);
            bool compact = PixelUITheme.IsPortraitViewport;

            var bg = PixelUITheme.CreateSolidBox(_canvas.transform, "Bg", PixelUITheme.Navy);
            PixelUITheme.Stretch(bg.rectTransform);

            var frame = PixelUITheme.CreatePanel(_canvas.transform, "RoadmapFrame", dark: false);
            PixelUITheme.Stretch(frame.rectTransform, compact ? 10f : 24f, 14f, compact ? 10f : 24f, 64f);
            PixelUITheme.AddVerticalLayout(frame.gameObject, PixelUITheme.Space12, compact ? 12 : 18);

            if (vm == null)
            {
                PixelUITheme.CreateLabel(frame.transform, "Err", "Roadmap unavailable.", 18f, PixelUITheme.Danger, FontStyles.Bold);
                return;
            }

            // Header Banner with Role Icon
            var header = PixelUITheme.CreateSolidBox(frame.transform, "Header", PixelUITheme.Hex(vm.AccentHex));
            var hle = header.gameObject.AddComponent<LayoutElement>();
            hle.minHeight = 80f;
            hle.preferredHeight = 80f;
            PixelUITheme.AddHorizontalLayout(header.gameObject, 12f, 12, TextAnchor.MiddleLeft);

            PixelUITheme.CreateIcon(header.transform, "RoleIcon", PixelUITheme.Catalog?.GetRoleIcon(vm.CareerId), 44f);

            var hCol = new GameObject("HeaderCol", typeof(RectTransform));
            hCol.transform.SetParent(header.transform, false);
            hCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
            PixelUITheme.AddVerticalLayout(hCol, 3f, 0);
            PixelUITheme.CreateLabel(hCol.transform, "Title", $"Your Career Roadmap — {vm.CareerName}", compact ? 17f : 22f, PixelUITheme.TextLight, FontStyles.Bold);
            string sub = vm.PersonalizedFromInterview
                ? "Includes behavioral strengths from your interview + recommended technical stages to learn"
                : "Starter learning guide — take a practice interview to highlight demonstrated approaches";
            PixelUITheme.CreateLabel(hCol.transform, "Sub", sub, 13f, PixelUITheme.CreamHi);

            var (scroll, content) = PixelUITheme.CreateScrollView(frame.transform, "RoadmapScroll", 12f, 6);
            scroll.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // 1. Career Overview
            AddInfoCard(content, "Overview", vm.Overview, PixelUITheme.CreamHi);

            // 2. Demonstrated Approaches (strictly separated from technical skills to learn!)
            if (vm.PersonalizedFromInterview)
            {
                AddBulletCard(content, "Demonstrated Behavioral Approaches (From Your Interview)", vm.DemonstratedStrengths, PixelUITheme.SelectedBg);
            }
            else
            {
                AddInfoCard(content, "Starter Roadmap Mode",
                    "No interview evidence has been recorded for personal strengths yet. Follow the technical learning stages below to begin exploring this role.",
                    new Color(0.95f, 0.92f, 0.84f, 1f));
            }

            // 3. Connected 4-Stage Technical Learning Path (Collapsible Milestone Cards)
            if (vm.Stages != null && vm.Stages.Count > 0)
            {
                PixelUITheme.CreateLabel(content, "StagesHdr", "Learning Path — Step-by-Step Milestones", PixelUITheme.TypeHeading, PixelUITheme.Teal, FontStyles.Bold);

                for (int i = 0; i < vm.Stages.Count; i++)
                {
                    var st = vm.Stages[i];
                    // Expand Stage 1 & 2 by default on desktop (Stage 1 on mobile) for instant actionable clarity without overload
                    bool startOpen = i == 0 || (!compact && i == 1);
                    var (_, body) = PixelUITheme.CreateCollapsibleSection(
                        content,
                        $"Stage_{st.stageNumber}",
                        $"Stage {st.stageNumber} — {st.title}",
                        startExpanded: startOpen
                    );

                    PixelUITheme.CreateLabel(body.transform, "Exp", st.explanation, 15f, PixelUITheme.TextDark);
                    PixelUITheme.CreateLabel(body.transform, "Obj", "Learning Goal: " + st.objective, 14f, PixelUITheme.Navy, FontStyles.Bold);
                    PixelUITheme.CreateLabel(body.transform, "Tools", "Tools & Technologies: " + st.tools, 14f, PixelUITheme.Teal, FontStyles.Bold);
                    PixelUITheme.CreateLabel(body.transform, "Ex", "Practice Exercise: " + st.exercise, 14f, PixelUITheme.TextDark);
                }
            }

            // 4. Skills to Develop & Portfolio Projects
            AddBulletCard(content, "Key Technical Skills to Develop", vm.SkillsToDevelop, PixelUITheme.CreamHi);
            AddBulletCard(content, "Portfolio Projects to Try", vm.SuggestedProjects, PixelUITheme.CreamHi);

            // 5. Possible Entry-Level Roles & Longer-Term Direction
            AddBulletCard(content, "Possible Starting Roles", vm.EntryLevelRoles, PixelUITheme.SelectedBg);
            AddInfoCard(content, "Longer-Term Career Direction", vm.LongTermDirection, PixelUITheme.CreamHi);
            AddBulletCard(content, "What to Learn & Practice Next", vm.NextSteps, PixelUITheme.CreamHi);

            PixelUITheme.CreateLabel(content, "Disclaimer", vm.Disclaimer, 13f, PixelUITheme.TextMuted, FontStyles.Italic);

            // Footer actions
            var footer = new GameObject("Footer", typeof(RectTransform));
            footer.transform.SetParent(frame.transform, false);
            PixelUITheme.AddHorizontalLayout(footer, 10f, 0, TextAnchor.MiddleRight);

            var challengeBtn = PixelUITheme.CreateButton(footer.transform, "ChallengeBtn", "View Role Challenge", () =>
            {
                mgr.NavigateTo(SceneNames.TrialMission);
            }, "dark", PixelUITheme.MinTouchHeight, compact ? 14f : 15f);
            challengeBtn.gameObject.AddComponent<LayoutElement>().minWidth = compact ? 178f : 200f;

            var lobbyBtn = PixelUITheme.CreateButton(footer.transform, "BackLobbyBtn", "Back to Lobby", () =>
            {
                mgr.NavigateTo(SceneNames.CareerLobby);
            }, "teal", PixelUITheme.MinTouchHeight, 16f);
            lobbyBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        }

        private static void AddInfoCard(Transform parent, string heading, string body, Color bg)
        {
            var card = PixelUITheme.CreateSolidBox(parent, "Sec_" + heading, bg);
            PixelUITheme.AddVerticalLayout(card.gameObject, 4f, 12);
            PixelUITheme.CreateLabel(card.transform, "Hdr", heading, 16f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(card.transform, "Body", body, 15f, PixelUITheme.TextDark);
        }

        private static void AddBulletCard(Transform parent, string heading, System.Collections.Generic.List<string> items, Color bg)
        {
            var card = PixelUITheme.CreateSolidBox(parent, "Sec_" + heading, bg);
            PixelUITheme.AddVerticalLayout(card.gameObject, 4f, 12);
            PixelUITheme.CreateLabel(card.transform, "Hdr", heading, 16f, PixelUITheme.Navy, FontStyles.Bold);
            PixelUITheme.CreateLabel(card.transform, "Body", "• " + string.Join("\n• ", items), 15f, PixelUITheme.TextDark);
        }
    }
}
