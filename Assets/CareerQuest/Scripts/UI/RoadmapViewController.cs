using CareerQuest.Core;
using CareerQuest.Roadmaps;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CareerQuest.UI
{
    /// <summary>
    /// Core Feature 5 — Personalized Career Roadmap.
    /// Single reusable exploration-journal view personalized from selectedRoleId
    /// and validated skill tags from the student's latest interview.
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
            var bg = PixelUITheme.CreateSolidBox(_canvas.transform, "Bg", PixelUITheme.Navy);
            PixelUITheme.Stretch(bg.rectTransform);

            var frame = PixelUITheme.CreatePanel(_canvas.transform, "RoadmapFrame", dark: false);
            PixelUITheme.Stretch(frame.rectTransform, 24f, 16f, 24f, 66f);
            PixelUITheme.AddVerticalLayout(frame.gameObject, 10f, 18);

            if (vm == null)
            {
                PixelUITheme.CreateLabel(frame.transform, "Err", "Roadmap unavailable.", 18f, PixelUITheme.Danger, FontStyles.Bold);
                return;
            }

            // Screenshot-friendly header banner
            var header = PixelUITheme.CreateSolidBox(frame.transform, "Header", PixelUITheme.Hex(vm.AccentHex));
            header.gameObject.AddComponent<LayoutElement>().minHeight = 76f;
            PixelUITheme.AddVerticalLayout(header.gameObject, 3f, 12);
            PixelUITheme.CreateLabel(header.transform, "Title",
                $"PERSONALIZED CAREER ROADMAP — {vm.CareerName.ToUpperInvariant()}",
                21f, PixelUITheme.TextLight, FontStyles.Bold);
            string tag = vm.PersonalizedFromInterview
                ? "Personalized using demonstrated skill signals from your practice interview"
                : "Beginner career exploration guide — take a practice interview to personalize further";
            PixelUITheme.CreateLabel(header.transform, "Sub", tag, 14f, PixelUITheme.CreamHi);

            // Scrollable journal body
            var (scroll, content) = PixelUITheme.CreateScrollView(frame.transform, "RoadmapScroll", 10f, 6);
            scroll.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            AddSection(content, "About This Career", vm.Overview);
            AddBulletSection(content, "Demonstrated Strengths Connected to This Role", vm.DemonstratedStrengths, highlight: true);
            AddBulletSection(content, "Skills Worth Developing", vm.SkillsToDevelop);
            AddBulletSection(content, "Beginner Practice Activities", vm.PracticeActivities);
            AddBulletSection(content, "Suggested Personal or Academic Projects", vm.SuggestedProjects);
            AddBulletSection(content, "Possible Entry-Level Roles to Explore", vm.EntryLevelRoles);
            AddSection(content, "Longer-Term Career Direction", vm.LongTermDirection);
            AddBulletSection(content, "Clear Next Steps", vm.NextSteps);

            PixelUITheme.CreateLabel(content, "Disclaimer", vm.Disclaimer, 13f, PixelUITheme.TextMuted, FontStyles.Italic);

            // Footer actions
            var footer = new GameObject("Footer", typeof(RectTransform));
            footer.transform.SetParent(frame.transform, false);
            PixelUITheme.AddHorizontalLayout(footer, 10f, 0, TextAnchor.MiddleRight);

            var missionBtn = PixelUITheme.CreateButton(footer.transform, "MissionBtn", "View Role Mission", () =>
            {
                mgr.NavigateTo(SceneNames.TrialMission);
            }, "dark", 46f, 15f);
            missionBtn.gameObject.AddComponent<LayoutElement>().minWidth = 185f;

            var lobbyBtn = PixelUITheme.CreateButton(footer.transform, "ReturnLobbyBtn", "Return to Career Lobby", () =>
            {
                mgr.NavigateTo(SceneNames.CareerLobby);
            }, "teal", 46f, 16f);
            lobbyBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        }

        private static void AddSection(Transform parent, string heading, string body)
        {
            var card = PixelUITheme.CreateSolidBox(parent, "Sec_" + heading, PixelUITheme.CreamHi);
            PixelUITheme.AddVerticalLayout(card.gameObject, 4f, 12);
            PixelUITheme.CreateLabel(card.transform, "Hdr", heading, 16f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(card.transform, "Body", body, 14f, PixelUITheme.TextDark);
        }

        private static void AddBulletSection(Transform parent, string heading, System.Collections.Generic.List<string> items, bool highlight = false)
        {
            Color bg = highlight ? new Color(0.86f, 0.94f, 0.91f, 1f) : PixelUITheme.CreamHi;
            var card = PixelUITheme.CreateSolidBox(parent, "Sec_" + heading, bg);
            PixelUITheme.AddVerticalLayout(card.gameObject, 4f, 12);
            PixelUITheme.CreateLabel(card.transform, "Hdr", heading, 16f, highlight ? PixelUITheme.Navy : PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(card.transform, "Body", "• " + string.Join("\n• ", items), 14f, PixelUITheme.TextDark);
        }
    }
}
