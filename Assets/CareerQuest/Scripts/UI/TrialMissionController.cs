using CareerQuest.Core;
using CareerQuest.Missions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CareerQuest.UI
{
    /// <summary>
    /// CareerQuest V1.1 Trial Mission & Mission Previews (Sections 17, 18, 22).
    /// - Playable IT Project Coordinator challenge (Sprint Rescue: Two Delayed Tasks) with
    ///   color+icon+label task status pills, large A/B/C decision cards, concise post-choice
    ///   trade-off feedback, and replay without XP duplication.
    /// - Clean, concise Mission Preview screen for the remaining 4 roles ("This scenario is not yet playable.")
    ///   with zero false completion XP and direct access to Your Career Roadmap.
    /// </summary>
    public class TrialMissionController : MonoBehaviour
    {
        private Canvas _canvas;
        private TrialMission _mission;
        private CareerRole _role;
        private GameObject _choicesContainer;
        private GameObject _feedbackContainer;
        private ScrollRect _scrollRect;

        private void Start()
        {
            var mgr = GuestSessionManager.EnsureExists();
            string careerId = !string.IsNullOrEmpty(mgr.ActiveSession.selectedRoleId)
                ? mgr.ActiveSession.selectedRoleId
                : (!string.IsNullOrEmpty(mgr.ActiveSession.originalRoleId)
                    ? mgr.ActiveSession.originalRoleId
                    : "it_project_coordinator");

            _role = mgr.Content.GetCareer(careerId) ?? mgr.Content.GetCareer("it_project_coordinator");
            _mission = mgr.Missions.GetMissionForCareer(_role.id);

            var hudGo = new GameObject("MissionHUD");
            var hud = hudGo.AddComponent<PersistentHudController>();
            hud.BuildHud(SceneNames.TrialMission, showTouchPad: false, includeQuickBooths: false);

            BuildUi(mgr);
        }

        private void BuildUi(GuestSessionManager mgr)
        {
            _canvas = PixelUITheme.CreateResponsiveCanvas("TrialMissionCanvas", sortOrder: 15);
            bool compact = PixelUITheme.IsPortraitViewport;

            var bg = PixelUITheme.CreateSolidBox(_canvas.transform, "Bg", PixelUITheme.Navy);
            PixelUITheme.Stretch(bg.rectTransform);

            var frame = PixelUITheme.CreatePanel(_canvas.transform, "MissionFrame", dark: false);
            PixelUITheme.Stretch(frame.rectTransform, compact ? 10f : 24f, 14f, compact ? 10f : 24f, 64f);
            PixelUITheme.AddVerticalLayout(frame.gameObject, PixelUITheme.Space12, compact ? 12 : 18);

            // Role header with portrait + status pill
            var header = PixelUITheme.CreateSolidBox(frame.transform, "Header", PixelUITheme.Hex(_role.accentHex));
            var hle = header.gameObject.AddComponent<LayoutElement>();
            hle.minHeight = 80f;
            hle.preferredHeight = 80f;
            PixelUITheme.AddHorizontalLayout(header.gameObject, 12f, 10, TextAnchor.MiddleLeft);

            PixelUITheme.CreateIcon(header.transform, "Portrait", PixelUITheme.Catalog?.GetLargeInterviewPortrait(_role.id), 60f);

            var hCol = new GameObject("TitleCol", typeof(RectTransform));
            hCol.transform.SetParent(header.transform, false);
            hCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
            PixelUITheme.AddVerticalLayout(hCol, 2f, 0);
            PixelUITheme.CreateLabel(hCol.transform, "Title", _mission.title, compact ? 17f : 21f, PixelUITheme.TextLight, FontStyles.Bold);
            PixelUITheme.CreateLabel(hCol.transform, "RoleSub", $"{_role.name}  ·  Host: {_mission.npcName}", 14f, PixelUITheme.CreamHi);

            PixelUITheme.CreateStatusPill(
                header.transform,
                "StatusPill",
                _mission.isPlayable ? "Playable" : "Mission Preview",
                _mission.isPlayable ? PixelUITheme.Teal : PixelUITheme.Navy,
                minWidth: 135f
            );

            var (scroll, content) = PixelUITheme.CreateScrollView(frame.transform, "MissionScroll", 12f, 6);
            _scrollRect = scroll;
            scroll.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // Situation Briefing & Objective
            var briefBox = PixelUITheme.CreateSolidBox(content, "BriefingBox", PixelUITheme.CreamHi);
            PixelUITheme.AddVerticalLayout(briefBox.gameObject, 6f, 12);
            PixelUITheme.CreateLabel(briefBox.transform, "Obj", "Objective: " + _mission.objective, 16f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(briefBox.transform, "Scen", _mission.scenarioSummary, 15f, PixelUITheme.TextDark);

            if (_mission.isPlayable)
            {
                BuildPlayableTaskBoardAndChoices(mgr, content);
            }
            else
            {
                BuildMissionPreview(content);
            }

            // Footer
            var footer = new GameObject("Footer", typeof(RectTransform));
            footer.transform.SetParent(frame.transform, false);
            PixelUITheme.AddHorizontalLayout(footer, 10f, 0, TextAnchor.MiddleRight);

            var lobbyBtn = PixelUITheme.CreateButton(footer.transform, "BackLobbyBtn", "Back to Lobby", () =>
            {
                mgr.NavigateTo(SceneNames.CareerLobby);
            }, "cream", PixelUITheme.MinTouchHeight, 15f);
            lobbyBtn.gameObject.AddComponent<LayoutElement>().minWidth = compact ? 130f : 165f;

            var roadmapBtn = PixelUITheme.CreateButton(footer.transform, "RoadmapBtn", $"Your Career Roadmap ({_role.name})", () =>
            {
                mgr.SetSelectedCareer(_role.id);
                mgr.NavigateTo(SceneNames.CareerRoadmap);
            }, "teal", PixelUITheme.MinTouchHeight, compact ? 14f : 16f);
            roadmapBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        }

        private void BuildPlayableTaskBoardAndChoices(GuestSessionManager mgr, Transform content)
        {
            PixelUITheme.CreateLabel(content, "BoardHdr", "Project Task Board — Campus Library App (Friday Demo)", 17f, PixelUITheme.Navy, FontStyles.Bold);

            foreach (var task in _mission.taskBoard)
            {
                string stLower = (task.status ?? "").ToLowerInvariant();
                bool delayed = stLower.Contains("delay");
                bool blocked = stLower.Contains("block");
                bool complete = stLower.Contains("complete");

                Color cardBg = delayed
                    ? new Color(0.97f, 0.89f, 0.87f, 1f)
                    : (blocked ? new Color(0.96f, 0.93f, 0.84f, 1f) : new Color(0.87f, 0.95f, 0.91f, 1f));
                Color pillCol = delayed ? PixelUITheme.Danger : (blocked ? PixelUITheme.Wood : PixelUITheme.Success);
                string statusWithSymbol = delayed ? "[!] Delayed" : (blocked ? "[X] Blocked" : (complete ? "[OK] Complete" : "[OK] On Track"));

                var card = PixelUITheme.CreateSolidBox(content, "Task_" + task.taskId, cardBg);
                PixelUITheme.AddVerticalLayout(card.gameObject, 4f, 12);

                var top = new GameObject("Top", typeof(RectTransform));
                top.transform.SetParent(card.transform, false);
                PixelUITheme.AddHorizontalLayout(top, 8f, 0, TextAnchor.MiddleLeft);

                var tTitle = PixelUITheme.CreateLabel(top.transform, "Title", $"{task.taskId}  ·  {task.title}", 16f, PixelUITheme.Navy, FontStyles.Bold);
                tTitle.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

                PixelUITheme.CreateStatusPill(top.transform, "StatusPill", statusWithSymbol, pillCol, minWidth: 128f);

                PixelUITheme.CreateLabel(card.transform, "Meta",
                    $"Assigned: {task.owner}   ·   Priority: {task.priority}   ·   Deadline: {task.deadline}",
                    14f, PixelUITheme.TextDark, FontStyles.Bold);
                PixelUITheme.CreateLabel(card.transform, "Dep",
                    $"Dependency: {task.dependency}   ·   {task.note}",
                    14f, PixelUITheme.TextMuted);
            }

            // Large accessible decision cards (A, B, C)
            _choicesContainer = new GameObject("ChoicesSection", typeof(RectTransform));
            _choicesContainer.transform.SetParent(content, false);
            PixelUITheme.AddVerticalLayout(_choicesContainer, 10f, 2);

            PixelUITheme.CreateLabel(_choicesContainer.transform, "ChooseHdr", "Choose Your Action", 17f, PixelUITheme.Teal, FontStyles.Bold);

            foreach (var choice in _mission.choices)
            {
                var captured = choice;
                var btn = PixelUITheme.CreateButton(_choicesContainer.transform, "Choice_" + captured.id, captured.label, () =>
                {
                    HandleChoiceSelected(mgr, captured);
                }, "dark", 54f, 15f);
                btn.GetComponentInChildren<TextMeshProUGUI>().alignment = TextAlignmentOptions.Left;
            }

            _feedbackContainer = new GameObject("FeedbackSection", typeof(RectTransform));
            _feedbackContainer.transform.SetParent(content, false);
            PixelUITheme.AddVerticalLayout(_feedbackContainer, 8f, 0);
            _feedbackContainer.SetActive(false);
        }

        private void HandleChoiceSelected(GuestSessionManager mgr, MissionChoice choice)
        {
            MissionChoiceOutcome outcome = mgr.Missions.SubmitChoice(mgr.ActiveSession.progress, _role.id, choice.id);
            if (!outcome.Accepted) return;

            mgr.AutoSaveIfOptedIn();
            mgr.Audio?.PlaySfx("sfx_mission_complete", 0.85f);

            _choicesContainer.SetActive(false);
            foreach (Transform child in _feedbackContainer.transform) Destroy(child.gameObject);
            _feedbackContainer.SetActive(true);

            var fbCard = PixelUITheme.CreateSolidBox(_feedbackContainer.transform, "FeedbackCard", PixelUITheme.CreamHi);
            PixelUITheme.AddVerticalLayout(fbCard.gameObject, 8f, 14);

            var hdr = PixelUITheme.CreateSolidBox(fbCard.transform, "CompleteBanner", PixelUITheme.Teal);
            hdr.gameObject.AddComponent<LayoutElement>().minHeight = 42f;
            string xpNote = outcome.XpNewlyAwarded ? $"  (+{_mission.xpReward} XP)" : "  (Challenge Complete)";
            var hTxt = PixelUITheme.CreateLabel(hdr.transform, "Txt", $"OUTCOME: {choice.shortTag.ToUpperInvariant()}{xpNote}", 15f, PixelUITheme.TextLight, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.Stretch(hTxt.rectTransform, 8, 2, 8, 2);

            PixelUITheme.CreateLabel(fbCard.transform, "NpcReact", $"{_mission.npcName}: \"{choice.npcReaction}\"", 15f, PixelUITheme.Navy, FontStyles.Italic);
            PixelUITheme.CreateLabel(fbCard.transform, "Summary", choice.outcomeSummary, 15f, PixelUITheme.TextDark);

            PixelUITheme.CreateLabel(fbCard.transform, "StrHdr", "What Worked Well", 15f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(fbCard.transform, "StrList", "• " + string.Join("\n• ", choice.strengthsShown), 14f, PixelUITheme.TextDark);

            PixelUITheme.CreateLabel(fbCard.transform, "TrdHdr", "Trade-Offs to Watch", 15f, PixelUITheme.Wood, FontStyles.Bold);
            PixelUITheme.CreateLabel(fbCard.transform, "TrdList", "• " + string.Join("\n• ", choice.tradeOffs), 14f, PixelUITheme.TextDark);

            PixelUITheme.CreateLabel(fbCard.transform, "Takeaway", "Takeaway: " + choice.takeaway, 15f, PixelUITheme.Navy, FontStyles.Bold);

            PixelUITheme.CreateButton(fbCard.transform, "RetryMissionBtn", "Try Another Choice", () =>
            {
                _feedbackContainer.SetActive(false);
                _choicesContainer.SetActive(true);
            }, "cream", PixelUITheme.MinTouchHeight, 15f);

            Canvas.ForceUpdateCanvases();
            if (_scrollRect != null) _scrollRect.verticalNormalizedPosition = 0f;
        }

        private void BuildMissionPreview(Transform content)
        {
            // Clean single notice (Section 18)
            var noticeBox = PixelUITheme.CreateSolidBox(content, "PreviewNotice", new Color(0.96f, 0.92f, 0.84f, 1f));
            PixelUITheme.AddVerticalLayout(noticeBox.gameObject, 6f, 14);
            PixelUITheme.CreateLabel(noticeBox.transform, "Hdr", "Mission Preview", 17f, PixelUITheme.Wood, FontStyles.Bold);
            PixelUITheme.CreateLabel(noticeBox.transform, "Line", "This scenario is not yet playable.", 15f, PixelUITheme.TextDark, FontStyles.Bold);

            if (_mission.responsibilities != null && _mission.responsibilities.Count > 0)
            {
                var rCard = PixelUITheme.CreateSolidBox(content, "RespCard", PixelUITheme.CreamHi);
                PixelUITheme.AddVerticalLayout(rCard.gameObject, 4f, 12);
                PixelUITheme.CreateLabel(rCard.transform, "Hdr", "Relevant Responsibilities", 16f, PixelUITheme.Teal, FontStyles.Bold);
                PixelUITheme.CreateLabel(rCard.transform, "Body", "• " + string.Join("\n• ", _mission.responsibilities), 15f, PixelUITheme.TextDark);
            }

            if (_mission.previewChoices != null && _mission.previewChoices.Count > 0)
            {
                var dCard = PixelUITheme.CreateSolidBox(content, "DecisionsCard", PixelUITheme.CreamHi);
                PixelUITheme.AddVerticalLayout(dCard.gameObject, 4f, 12);
                PixelUITheme.CreateLabel(dCard.transform, "Hdr", "Example Decisions", 16f, PixelUITheme.Teal, FontStyles.Bold);
                PixelUITheme.CreateLabel(dCard.transform, "Body", "• " + string.Join("\n• ", _mission.previewChoices), 15f, PixelUITheme.TextDark);
            }

            if (_mission.skillsInvolved != null && _mission.skillsInvolved.Count > 0)
            {
                var sCard = PixelUITheme.CreateSolidBox(content, "SkillsCard", PixelUITheme.SelectedBg);
                PixelUITheme.AddVerticalLayout(sCard.gameObject, 4f, 12);
                PixelUITheme.CreateLabel(sCard.transform, "Hdr", "Skills Involved", 15f, PixelUITheme.Navy, FontStyles.Bold);
                PixelUITheme.CreateLabel(sCard.transform, "Body", string.Join("  ·  ", _mission.skillsInvolved), 14f, PixelUITheme.TextDark);
            }

            PixelUITheme.CreateButton(content, "TryPlayableBtn", "Try the Playable IT Project Coordinator Challenge", () =>
            {
                GuestSessionManager.Instance?.SetSelectedCareer("it_project_coordinator");
                GuestSessionManager.Instance?.NavigateTo(SceneNames.TrialMission);
            }, "dark", PixelUITheme.MinTouchHeight, 15f);
        }
    }
}
