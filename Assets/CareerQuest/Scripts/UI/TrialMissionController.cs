using CareerQuest.Core;
using CareerQuest.Missions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CareerQuest.UI
{
    /// <summary>
    /// Core Feature 4 — Career Trial Missions.
    /// Renders the fully playable IT Project Coordinator pilot mission (interactive task board,
    /// team members, priorities, deadlines, dependencies, 3 choices, consequence trade-off feedback,
    /// retry, completion XP/badge) AND clearly labeled Mission Previews for the other 4 roles
    /// without false completion XP or misleading Play buttons.
    /// </summary>
    public class TrialMissionController : MonoBehaviour
    {
        private Canvas _canvas;
        private TrialMission _mission;
        private CareerRole _role;
        private GameObject _choicesContainer;
        private GameObject _feedbackContainer;
        private Transform _scrollContent;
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
            var bg = PixelUITheme.CreateSolidBox(_canvas.transform, "Bg", PixelUITheme.Navy);
            PixelUITheme.Stretch(bg.rectTransform);

            var frame = PixelUITheme.CreatePanel(_canvas.transform, "MissionFrame", dark: false);
            PixelUITheme.Stretch(frame.rectTransform, 24f, 16f, 24f, 66f);
            PixelUITheme.AddVerticalLayout(frame.gameObject, 10f, 18);

            // Role-colored banner header
            var header = PixelUITheme.CreateSolidBox(frame.transform, "Header", PixelUITheme.Hex(_role.accentHex));
            var hle = header.gameObject.AddComponent<LayoutElement>();
            hle.minHeight = 74f;
            hle.preferredHeight = 74f;
            PixelUITheme.AddHorizontalLayout(header.gameObject, 14f, 10, TextAnchor.MiddleLeft);

            var pGo = new GameObject("Portrait", typeof(RectTransform));
            pGo.transform.SetParent(header.transform, false);
            var pImg = pGo.AddComponent<Image>();
            pImg.sprite = PixelUITheme.Catalog?.GetPortraitForCareer(_role.id);
            pImg.preserveAspect = true;
            var ple = pGo.AddComponent<LayoutElement>();
            ple.minWidth = 54f;
            ple.minHeight = 54f;
            ple.preferredWidth = 54f;
            ple.preferredHeight = 54f;
            ple.flexibleWidth = 0f;
            ple.flexibleHeight = 0f;

            var hCol = new GameObject("TitleCol", typeof(RectTransform));
            hCol.transform.SetParent(header.transform, false);
            hCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
            PixelUITheme.AddVerticalLayout(hCol, 2f, 0);
            PixelUITheme.CreateLabel(hCol.transform, "Title", _mission.title, 20f, PixelUITheme.TextLight, FontStyles.Bold);
            PixelUITheme.CreateLabel(hCol.transform, "Status",
                $"{_role.name}  |  {_mission.statusLabel}  |  Host: {_mission.npcName}",
                14f, PixelUITheme.CreamHi);

            var (scroll, content) = PixelUITheme.CreateScrollView(frame.transform, "MissionScroll", 12f, 6);
            _scrollRect = scroll;
            _scrollContent = content;
            scroll.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // Intro Dialogue + Objective + Scenario
            var introBox = PixelUITheme.CreateSolidBox(content, "IntroBox", PixelUITheme.CreamHi);
            PixelUITheme.AddVerticalLayout(introBox.gameObject, 6f, 12);
            PixelUITheme.CreateLabel(introBox.transform, "NpcLine", $"{_mission.npcName}: \"{_mission.introDialogue}\"", 15f, PixelUITheme.Navy, FontStyles.Italic);
            PixelUITheme.CreateLabel(introBox.transform, "Obj", "Objective: " + _mission.objective, 15f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(introBox.transform, "Scen", _mission.scenarioSummary, 14f, PixelUITheme.TextDark);

            if (_mission.isPlayable)
            {
                BuildPlayableTaskBoardAndChoices(mgr, content);
            }
            else
            {
                BuildHonestMissionPreview(content);
            }

            // Bottom persistent navigation bar (all 5 roles have a clear path to their roadmap & lobby)
            var footer = new GameObject("Footer", typeof(RectTransform));
            footer.transform.SetParent(frame.transform, false);
            PixelUITheme.AddHorizontalLayout(footer, 10f, 0, TextAnchor.MiddleRight);

            var lobbyBtn = PixelUITheme.CreateButton(footer.transform, "LobbyBtn", "Return to Lobby", () =>
            {
                mgr.NavigateTo(SceneNames.CareerLobby);
            }, "cream", 46f, 15f);
            lobbyBtn.gameObject.AddComponent<LayoutElement>().minWidth = 175f;

            var roadmapBtn = PixelUITheme.CreateButton(footer.transform, "RoadmapBtn", $"Open {_role.name} Roadmap", () =>
            {
                mgr.SetSelectedCareer(_role.id);
                mgr.NavigateTo(SceneNames.CareerRoadmap);
            }, "teal", 46f, 16f);
            roadmapBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        }

        private void BuildPlayableTaskBoardAndChoices(GuestSessionManager mgr, Transform content)
        {
            // Interactive Fictional Task Board
            PixelUITheme.CreateLabel(content, "BoardHdr", "PROJECT TASK BOARD — CAMPUS LIBRARY APP (DEMO: FRIDAY)", 16f, PixelUITheme.Navy, FontStyles.Bold);

            foreach (var task in _mission.taskBoard)
            {
                bool delayed = task.status == "DELAYED";
                bool blocked = task.status == "BLOCKED";
                Color cardCol = delayed
                    ? new Color(0.96f, 0.87f, 0.84f, 1f)
                    : (blocked ? new Color(0.95f, 0.92f, 0.82f, 1f) : new Color(0.86f, 0.94f, 0.90f, 1f));

                var card = PixelUITheme.CreateSolidBox(content, "Task_" + task.taskId, cardCol);
                PixelUITheme.AddVerticalLayout(card.gameObject, 3f, 10);

                var top = new GameObject("Top", typeof(RectTransform));
                top.transform.SetParent(card.transform, false);
                PixelUITheme.AddHorizontalLayout(top, 8f, 0, TextAnchor.MiddleLeft);

                var tTitle = PixelUITheme.CreateLabel(top.transform, "Title", $"[{task.taskId}] {task.title}", 15f, PixelUITheme.Navy, FontStyles.Bold);
                tTitle.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

                Color stCol = delayed ? PixelUITheme.Danger : (blocked ? PixelUITheme.Wood : PixelUITheme.Teal);
                var pill = PixelUITheme.CreateSolidBox(top.transform, "StatusPill", stCol);
                var ple = pill.gameObject.AddComponent<LayoutElement>();
                ple.minWidth = 118f;
                ple.minHeight = 24f;
                var pTxt = PixelUITheme.CreateLabel(pill.transform, "Txt", task.status, 12f, PixelUITheme.TextLight, FontStyles.Bold, TextAlignmentOptions.Center);
                PixelUITheme.Stretch(pTxt.rectTransform, 4, 2, 4, 2);

                PixelUITheme.CreateLabel(card.transform, "Meta",
                    $"Owner: {task.owner}   |   Priority: {task.priority}   |   Deadline: {task.deadline}",
                    13f, PixelUITheme.TextDark, FontStyles.Bold);
                PixelUITheme.CreateLabel(card.transform, "Dep",
                    $"Dependency: {task.dependency}   —   Note: {task.note}",
                    13f, PixelUITheme.TextMuted);
            }

            // Choices container
            _choicesContainer = new GameObject("ChoicesSection", typeof(RectTransform));
            _choicesContainer.transform.SetParent(content, false);
            PixelUITheme.AddVerticalLayout(_choicesContainer, 8f, 4);

            PixelUITheme.CreateLabel(_choicesContainer.transform, "ChooseHdr", "CHOOSE YOUR RESPONSE AS IT PROJECT COORDINATOR:", 16f, PixelUITheme.Teal, FontStyles.Bold);

            foreach (var choice in _mission.choices)
            {
                var captured = choice;
                PixelUITheme.CreateButton(_choicesContainer.transform, "Choice_" + captured.id, captured.label, () =>
                {
                    HandleChoiceSelected(mgr, captured);
                }, "dark", 52f, 15f);
            }

            // Feedback container (populated after choice)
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
            hdr.gameObject.AddComponent<LayoutElement>().minHeight = 40f;
            string xpNote = outcome.XpNewlyAwarded ? $"  (+{_mission.xpReward} XP Awarded!)" : "  (Mission Complete)";
            var hTxt = PixelUITheme.CreateLabel(hdr.transform, "Txt", $"DECISION OUTCOME: {choice.shortTag.ToUpperInvariant()}{xpNote}", 15f, PixelUITheme.TextLight, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.Stretch(hTxt.rectTransform, 8, 2, 8, 2);

            PixelUITheme.CreateLabel(fbCard.transform, "NpcReact", $"{_mission.npcName}: \"{choice.npcReaction}\"", 15f, PixelUITheme.Navy, FontStyles.Italic);
            PixelUITheme.CreateLabel(fbCard.transform, "Summary", choice.outcomeSummary, 14f, PixelUITheme.TextDark);

            PixelUITheme.CreateLabel(fbCard.transform, "StrHdr", "What Worked Well", 15f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(fbCard.transform, "StrList", "• " + string.Join("\n• ", choice.strengthsShown), 14f, PixelUITheme.TextDark);

            PixelUITheme.CreateLabel(fbCard.transform, "TrdHdr", "Trade-Offs & Risks to Watch", 15f, PixelUITheme.Wood, FontStyles.Bold);
            PixelUITheme.CreateLabel(fbCard.transform, "TrdList", "• " + string.Join("\n• ", choice.tradeOffs), 14f, PixelUITheme.TextDark);

            PixelUITheme.CreateLabel(fbCard.transform, "Takeaway", "Key Takeaway: " + choice.takeaway, 14f, PixelUITheme.Navy, FontStyles.Bold);

            // Retry button so students can explore how other choices compare!
            PixelUITheme.CreateButton(fbCard.transform, "RetryMissionBtn", "Try Another Choice (Compare Trade-Offs)", () =>
            {
                _feedbackContainer.SetActive(false);
                _choicesContainer.SetActive(true);
            }, "cream", 44f, 14f);

            Canvas.ForceUpdateCanvases();
            if (_scrollRect != null) _scrollRect.verticalNormalizedPosition = 0f;
        }

        private void BuildHonestMissionPreview(Transform content)
        {
            var previewCard = PixelUITheme.CreateSolidBox(content, "PreviewNoticeCard", new Color(0.95f, 0.92f, 0.84f, 1f));
            PixelUITheme.AddVerticalLayout(previewCard.gameObject, 8f, 14);

            PixelUITheme.CreateLabel(previewCard.transform, "Badge", "MISSION PREVIEW — NOT YET PLAYABLE IN v1.0 PILOT", 15f, PixelUITheme.Wood, FontStyles.Bold);
            PixelUITheme.CreateLabel(previewCard.transform, "Explain",
                "In CareerQuest v1.0, the IT Project Coordinator trial mission is fully playable, while the other four roles include realistic scenario previews so you can see what the work feels like. Viewing a preview does not award mission-completion XP.",
                14f, PixelUITheme.TextDark);

            if (_mission.previewChoices != null && _mission.previewChoices.Count > 0)
            {
                PixelUITheme.CreateLabel(previewCard.transform, "PlannedHdr", "Sample Decisions Explored in This Role:", 15f, PixelUITheme.Teal, FontStyles.Bold);
                PixelUITheme.CreateLabel(previewCard.transform, "PlannedList", "• " + string.Join("\n• ", _mission.previewChoices), 14f, PixelUITheme.TextDark);
            }

            PixelUITheme.CreateButton(previewCard.transform, "TryPilotBtn", "Want to Try the Playable Pilot Mission? (IT Project Coordinator)", () =>
            {
                GuestSessionManager.Instance?.SetSelectedCareer("it_project_coordinator");
                GuestSessionManager.Instance?.NavigateTo(SceneNames.TrialMission);
            }, "dark", 44f, 14f);
        }
    }
}
