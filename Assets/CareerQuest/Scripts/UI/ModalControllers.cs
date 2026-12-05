using System;
using System.Collections.Generic;
using CareerQuest.Core;
using CareerQuest.Progression;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CareerQuest.UI
{
    /// <summary>
    /// V1.1 Reusable Pixel-Art Modals (Sections 8, 9, 20, 21, 22):
    /// ConfirmDialog, streamlined 3-step Welcome Desk Guide, concise Role Information screen,
    /// Achievement-driven Career Journal, and Grouped Toggle Settings & Privacy panel.
    /// </summary>
    public static class CareerQuestModals
    {
        public static GameObject ShowConfirmDialog(
            Transform canvasParent,
            string title,
            string body,
            string confirmLabel,
            string cancelLabel,
            Action onConfirm,
            Action onCancel = null,
            bool destructive = false)
        {
            var overlay = CreateOverlay(canvasParent, "ConfirmDialogOverlay");
            var card = PixelUITheme.CreatePanel(overlay.transform, "ConfirmCard", dark: false);
            var crt = card.rectTransform;
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = PixelUITheme.FitModalSize(540f, 270f);
            PixelUITheme.AddVerticalLayout(card.gameObject, PixelUITheme.Space16, 24);

            PixelUITheme.CreateLabel(card.transform, "Title", title, PixelUITheme.TypeHeading, PixelUITheme.Navy, FontStyles.Bold);
            var bodyLbl = PixelUITheme.CreateLabel(card.transform, "Body", body, PixelUITheme.TypeBody, PixelUITheme.TextDark);
            bodyLbl.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            var row = new GameObject("Buttons", typeof(RectTransform));
            row.transform.SetParent(card.transform, false);
            PixelUITheme.AddHorizontalLayout(row, PixelUITheme.Space12, 0, TextAnchor.MiddleRight);

            var cancelBtn = PixelUITheme.CreateButton(row.transform, "CancelBtn", cancelLabel, () =>
            {
                UnityEngine.Object.Destroy(overlay);
                onCancel?.Invoke();
            }, variant: "cream", minHeight: PixelUITheme.MinTouchHeight);
            cancelBtn.gameObject.AddComponent<LayoutElement>().minWidth = 140f;

            var okBtn = PixelUITheme.CreateButton(row.transform, "ConfirmBtn", confirmLabel, () =>
            {
                UnityEngine.Object.Destroy(overlay);
                onConfirm?.Invoke();
            }, variant: destructive ? "danger" : "teal", minHeight: PixelUITheme.MinTouchHeight);
            okBtn.gameObject.AddComponent<LayoutElement>().minWidth = 175f;

            return overlay;
        }

        // ---------- Section 8: Streamlined 3-Step Welcome Desk Onboarding ----------
        public static GameObject ShowWelcomeDeskModal(Transform canvasParent, Action onClosed)
        {
            var overlay = CreateOverlay(canvasParent, "WelcomeModalOverlay");
            var card = PixelUITheme.CreatePanel(overlay.transform, "WelcomeCard", dark: false);
            var crt = card.rectTransform;
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = PixelUITheme.FitModalSize(680f, 500f);
            PixelUITheme.AddVerticalLayout(card.gameObject, PixelUITheme.Space12, 22);

            var header = PixelUITheme.CreateSolidBox(card.transform, "Header", PixelUITheme.Navy);
            var hle = header.gameObject.AddComponent<LayoutElement>();
            hle.minHeight = 54f;
            hle.preferredHeight = 54f;
            var hLbl = PixelUITheme.CreateLabel(header.transform, "Title", "WELCOME TO CAREERQUEST", 22f, PixelUITheme.TextLight, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.Stretch(hLbl.rectTransform, 12, 4, 12, 4);

            var (_, content) = PixelUITheme.CreateScrollView(card.transform, "WelcomeScroll", 10f, 4);
            content.transform.parent.parent.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            AddOnboardingStep(content, "1. Explore", "Walk around the lobby and choose an IT career office.", PixelUITheme.Catalog?.badgeCareerExplorer);
            AddOnboardingStep(content, "2. Interview", "Answer workplace questions and discover demonstrated skills.", PixelUITheme.Catalog?.badgeFirstInterview);
            AddOnboardingStep(content, "3. Discover", "Try a workplace challenge and review your career roadmap.", PixelUITheme.Catalog?.badgeProblemSolver);

            // Compact controls strip
            var ctrlBox = PixelUITheme.CreateSolidBox(content, "ControlsBox", PixelUITheme.SelectedBg);
            PixelUITheme.AddVerticalLayout(ctrlBox.gameObject, 4f, 12);
            PixelUITheme.CreateLabel(ctrlBox.transform, "CtrlHdr", "Controls", 15f, PixelUITheme.Navy, FontStyles.Bold);
            PixelUITheme.CreateLabel(ctrlBox.transform, "CtrlRow",
                "[WASD / Arrows] Move   ·   [E] Enter Door / Talk   ·   [Touch D-Pad / Tap Office / Offices Menu] Mobile",
                14f, PixelUITheme.TextDark);

            PixelUITheme.CreateLabel(content, "FictionalNote",
                "All employers and scenarios are fictional simulations for student career practice.",
                13f, PixelUITheme.TextMuted, FontStyles.Italic);

            PixelUITheme.CreateButton(card.transform, "StartExploringBtn", "Start Exploring", () =>
            {
                if (GuestSessionManager.Instance != null)
                {
                    GuestSessionManager.Instance.ActiveSession.welcomeDismissed = true;
                }
                UnityEngine.Object.Destroy(overlay);
                onClosed?.Invoke();
            }, variant: "teal", minHeight: 50f, fontSize: 18f);

            return overlay;
        }

        private static void AddOnboardingStep(Transform parent, string title, string desc, Sprite icon)
        {
            var row = PixelUITheme.CreateSolidBox(parent, "Step_" + title, PixelUITheme.CreamHi);
            PixelUITheme.AddHorizontalLayout(row.gameObject, 12f, 12, TextAnchor.MiddleLeft);
            PixelUITheme.CreateIcon(row.transform, "Icon", icon, 36f);

            var col = new GameObject("Text", typeof(RectTransform));
            col.transform.SetParent(row.transform, false);
            col.AddComponent<LayoutElement>().flexibleWidth = 1f;
            PixelUITheme.AddVerticalLayout(col, 2f, 0);
            PixelUITheme.CreateLabel(col.transform, "T", title, 17f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(col.transform, "D", desc, 15f, PixelUITheme.TextDark);
        }

        // ---------- Section 9: Concise Character-Based Career Information Screen ----------
        public static GameObject ShowRoleInfoModal(
            Transform canvasParent,
            CareerRole role,
            Action onStartInterview,
            Action onViewRoadmap,
            Action onBackToLobby)
        {
            var overlay = CreateOverlay(canvasParent, "RoleInfoOverlay");
            var card = PixelUITheme.CreatePanel(overlay.transform, "RoleInfoCard", dark: false);
            var crt = card.rectTransform;
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = PixelUITheme.FitModalSize(720f, 520f);
            PixelUITheme.AddVerticalLayout(card.gameObject, PixelUITheme.Space12, 20);

            // Character-led header banner with prominent portrait & role icon
            var banner = PixelUITheme.CreateSolidBox(card.transform, "RoleBanner", PixelUITheme.Hex(role.accentHex));
            var ble = banner.gameObject.AddComponent<LayoutElement>();
            ble.minHeight = 96f;
            ble.preferredHeight = 96f;
            PixelUITheme.AddHorizontalLayout(banner.gameObject, 14f, 12, TextAnchor.MiddleLeft);

            PixelUITheme.CreateIcon(banner.transform, "Portrait", PixelUITheme.Catalog?.GetLargeInterviewPortrait(role.id), 72f);

            var titleCol = new GameObject("TitleCol", typeof(RectTransform));
            titleCol.transform.SetParent(banner.transform, false);
            titleCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
            PixelUITheme.AddVerticalLayout(titleCol, 3f, 0);
            PixelUITheme.CreateLabel(titleCol.transform, "RoleName", role.name, 24f, PixelUITheme.TextLight, FontStyles.Bold);
            PixelUITheme.CreateLabel(titleCol.transform, "NpcMeta",
                $"{role.npc.name}  ·  {role.npc.title} at {role.npc.company}  ·  Fictional employer",
                14f, PixelUITheme.CreamHi);

            PixelUITheme.CreateIcon(banner.transform, "RoleBadge", PixelUITheme.Catalog?.GetRoleIcon(role.id), 36f);

            // Clean concise body (no redundant greetings or long paragraphs)
            var (_, content) = PixelUITheme.CreateScrollView(card.transform, "RoleScroll", 10f, 4);
            content.transform.parent.parent.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            PixelUITheme.CreateLabel(content, "Summary", role.summary, PixelUITheme.TypeBody, PixelUITheme.TextDark);

            var respBox = PixelUITheme.CreateSolidBox(content, "RespBox", PixelUITheme.CreamHi);
            PixelUITheme.AddVerticalLayout(respBox.gameObject, 4f, 12);
            PixelUITheme.CreateLabel(respBox.transform, "RespHdr", "Typical Responsibilities", 16f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(respBox.transform, "RespList", "• " + string.Join("\n• ", role.responsibilities), 15f, PixelUITheme.TextDark);

            var skillBox = PixelUITheme.CreateSolidBox(content, "SkillBox", PixelUITheme.SelectedBg);
            PixelUITheme.AddVerticalLayout(skillBox.gameObject, 4f, 12);
            PixelUITheme.CreateLabel(skillBox.transform, "SkillHdr", "Relevant Skills", 15f, PixelUITheme.Navy, FontStyles.Bold);
            PixelUITheme.CreateLabel(skillBox.transform, "SkillTags", string.Join("  ·  ", role.skillExamples), 15f, PixelUITheme.TextDark);

            PixelUITheme.CreateLabel(content, "PracticeNote",
                "7 situational questions · Answer with suggested approaches or your own words · Skip anytime.",
                13f, PixelUITheme.TextMuted);

            // Exact 3 clear actions: Start Interview, View Roadmap, Back to Lobby
            var btnRow = new GameObject("Actions", typeof(RectTransform));
            btnRow.transform.SetParent(card.transform, false);
            PixelUITheme.AddHorizontalLayout(btnRow, 10f, 0, TextAnchor.MiddleRight);

            bool portrait = PixelUITheme.IsPortraitViewport;
            var backBtn = PixelUITheme.CreateButton(btnRow.transform, "BackLobbyBtn", "Back to Lobby", () =>
            {
                UnityEngine.Object.Destroy(overlay);
                onBackToLobby?.Invoke();
            }, variant: "cream", minHeight: PixelUITheme.MinTouchHeight, fontSize: portrait ? 14f : 15f);
            backBtn.gameObject.AddComponent<LayoutElement>().minWidth = portrait ? 128f : 150f;

            var mapBtn = PixelUITheme.CreateButton(btnRow.transform, "ViewRoadmapBtn", "View Roadmap", () =>
            {
                UnityEngine.Object.Destroy(overlay);
                onViewRoadmap?.Invoke();
            }, variant: "dark", minHeight: PixelUITheme.MinTouchHeight, fontSize: portrait ? 14f : 15f);
            mapBtn.gameObject.AddComponent<LayoutElement>().minWidth = portrait ? 132f : 160f;

            var startBtn = PixelUITheme.CreateButton(btnRow.transform, "StartInterviewBtn", "Start Interview", () =>
            {
                UnityEngine.Object.Destroy(overlay);
                onStartInterview?.Invoke();
            }, variant: "teal", minHeight: PixelUITheme.MinTouchHeight, fontSize: 17f);
            startBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            return overlay;
        }

        // ---------- Section 20: Graphical Career Journal & Progression ----------
        public static GameObject ShowCareerJournalModal(Transform canvasParent, Action onClosed)
        {
            var mgr = GuestSessionManager.Instance;
            var sess = mgr.ActiveSession;
            var prog = sess.progress;

            var overlay = CreateOverlay(canvasParent, "JournalOverlay");
            var card = PixelUITheme.CreatePanel(overlay.transform, "JournalCard", dark: false);
            var crt = card.rectTransform;
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = PixelUITheme.FitModalSize(780f, 580f);
            PixelUITheme.AddVerticalLayout(card.gameObject, PixelUITheme.Space12, 20);

            // Header bar with XP & Saving status pill
            var header = PixelUITheme.CreateSolidBox(card.transform, "Header", PixelUITheme.Navy);
            var hle = header.gameObject.AddComponent<LayoutElement>();
            hle.minHeight = 60f;
            hle.preferredHeight = 60f;
            PixelUITheme.AddHorizontalLayout(header.gameObject, 12f, 12, TextAnchor.MiddleLeft);
            PixelUITheme.CreateIcon(header.transform, "JournalIco", PixelUITheme.Catalog?.iconJournal, 30f);

            var titleLbl = PixelUITheme.CreateLabel(header.transform, "Title", $"Career Journal   ·   {prog.explorationXp} XP", 20f, PixelUITheme.CreamHi, FontStyles.Bold);
            titleLbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            bool saved = sess.isSavedSession && mgr.Settings.optInLocalSave;
            PixelUITheme.CreateStatusPill(header.transform, "SaveStatus", saved ? "Saved on Device" : "Guest Session", saved ? PixelUITheme.Teal : PixelUITheme.NavyMid, minWidth: 150f);

            var (_, content) = PixelUITheme.CreateScrollView(card.transform, "JournalScroll", 12f, 6);
            content.transform.parent.parent.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // Exploration Overview Bar
            var overviewBox = PixelUITheme.CreateSolidBox(content, "OverviewBox", PixelUITheme.CreamHi);
            PixelUITheme.AddVerticalLayout(overviewBox.gameObject, 6f, 12);
            PixelUITheme.CreateLabel(overviewBox.transform, "ExploredTxt",
                $"Careers Explored: {prog.visitedBoothIds.Count} / 5   ·   Interviews Completed: {prog.completedInterviews.Count}   ·   Roadmaps Opened: {prog.openedRoadmapCareerIds.Count} / 5",
                15f, PixelUITheme.Navy, FontStyles.Bold);
            PixelUITheme.CreateProgressBar(overviewBox.transform, "ExploredBar", prog.visitedBoothIds.Count / 5f, PixelUITheme.Teal, 12f);

            // Graphical Achievement Cards with progress bars (Section 20)
            PixelUITheme.CreateLabel(content, "AchHdr", $"Badges & Milestones ({prog.unlockedBadgeIds.Count} / {ProgressionService.AllBadges.Count})", 18f, PixelUITheme.Teal, FontStyles.Bold);

            foreach (var b in ProgressionService.AllBadges)
            {
                bool earned = prog.unlockedBadgeIds.Contains(b.id);
                var bCard = PixelUITheme.CreateSolidBox(content, "Badge_" + b.id, earned ? PixelUITheme.SelectedBg : PixelUITheme.CreamHi);
                PixelUITheme.AddHorizontalLayout(bCard.gameObject, 12f, 10, TextAnchor.MiddleLeft);

                PixelUITheme.CreateIcon(bCard.transform, "Ico", PixelUITheme.Catalog?.GetBadgeIcon(b.id), 40f);

                var bCol = new GameObject("Info", typeof(RectTransform));
                bCol.transform.SetParent(bCard.transform, false);
                bCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
                PixelUITheme.AddVerticalLayout(bCol, 4f, 0);

                string progressText = b.id switch
                {
                    ProgressionService.BadgeFirstInterview => earned ? "1 / 1 Completed" : "0 / 1 Completed",
                    ProgressionService.BadgeCareerExplorer => $"{Mathf.Min(3, prog.visitedBoothIds.Count)} / 3 Careers Explored",
                    ProgressionService.BadgeProblemSolver => earned ? "1 / 1 Mission Completed" : "0 / 1 Mission Completed",
                    _ => ""
                };
                float ratio = b.id switch
                {
                    ProgressionService.BadgeFirstInterview => earned ? 1f : 0f,
                    ProgressionService.BadgeCareerExplorer => Mathf.Clamp01(prog.visitedBoothIds.Count / 3f),
                    ProgressionService.BadgeProblemSolver => earned ? 1f : 0f,
                    _ => 0f
                };

                PixelUITheme.CreateLabel(bCol.transform, "Name", $"{b.name}  ({progressText})", 15f, PixelUITheme.Navy, FontStyles.Bold);
                PixelUITheme.CreateLabel(bCol.transform, "Desc", b.description, 13f, PixelUITheme.TextMuted);
                PixelUITheme.CreateProgressBar(bCol.transform, "Bar", ratio, earned ? PixelUITheme.Teal : PixelUITheme.Wood, 8f);

                PixelUITheme.CreateStatusPill(bCard.transform, "State", earned ? "Earned" : "In Progress", earned ? PixelUITheme.Teal : PixelUITheme.Gray, earned ? PixelUITheme.TextLight : PixelUITheme.Navy, minWidth: 105f);
            }

            // Completed Interviews & Suggestions
            PixelUITheme.CreateLabel(content, "IntHdr", $"Completed Interviews ({prog.completedInterviews.Count})", 17f, PixelUITheme.Teal, FontStyles.Bold);
            if (prog.completedInterviews.Count == 0)
            {
                PixelUITheme.CreateLabel(content, "NoInt", "No interviews completed yet. Enter any career office to begin.", 14f, PixelUITheme.TextMuted);
            }
            else
            {
                foreach (var item in prog.completedInterviews)
                {
                    var orig = mgr.Content.GetCareer(item.originalRoleId);
                    var recNames = new List<string>();
                    foreach (var rid in item.recommendedCareerIds)
                    {
                        var rr = mgr.Content.GetCareer(rid);
                        recNames.Add(rr != null ? rr.name : rid);
                    }
                    string recsText = item.insufficientEvidence
                        ? "More practice needed"
                        : (recNames.Count > 0 ? string.Join(", ", recNames) : "None");
                    var row = PixelUITheme.CreateSolidBox(content, "Int_" + item.interviewId, PixelUITheme.CreamHi);
                    PixelUITheme.AddVerticalLayout(row.gameObject, 2f, 10);
                    PixelUITheme.CreateLabel(row.transform, "Line",
                        $"{orig?.name ?? item.originalRoleId}  ·  Suggested: {recsText}",
                        14f, PixelUITheme.TextDark, FontStyles.Bold);
                }
            }

            // Mission Activity
            PixelUITheme.CreateLabel(content, "MisHdr", $"Workplace Challenges ({prog.missionResults.Count})", 17f, PixelUITheme.Teal, FontStyles.Bold);
            if (prog.missionResults.Count == 0)
            {
                PixelUITheme.CreateLabel(content, "NoMis", "Complete the IT Project Coordinator challenge to record your attempts here.", 14f, PixelUITheme.TextMuted);
            }
            else
            {
                foreach (var m in prog.missionResults)
                {
                    var def = mgr.Content.GetMissionById(m.missionId);
                    PixelUITheme.CreateLabel(content, "Mis_" + m.missionId,
                        $"• {def?.title ?? m.missionId}: {m.selectedChoiceTag} (Attempts: {m.attemptCount})",
                        14f, PixelUITheme.TextDark);
                }
            }

            PixelUITheme.CreateButton(card.transform, "CloseBtn", "Close", () =>
            {
                UnityEngine.Object.Destroy(overlay);
                onClosed?.Invoke();
            }, variant: "teal", minHeight: PixelUITheme.MinTouchHeight);

            return overlay;
        }

        // ---------- Section 21: Grouped Settings & Privacy Panel ----------
        public static GameObject ShowSettingsModal(Transform canvasParent, Action onClosed, Action onProgressReset = null)
        {
            var mgr = GuestSessionManager.Instance;
            var copy = JsonUtility.FromJson<UserSettingsData>(JsonUtility.ToJson(mgr.Settings));

            var overlay = CreateOverlay(canvasParent, "SettingsOverlay");
            var card = PixelUITheme.CreatePanel(overlay.transform, "SettingsCard", dark: false);
            var crt = card.rectTransform;
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = PixelUITheme.FitModalSize(660f, 560f);
            PixelUITheme.AddVerticalLayout(card.gameObject, PixelUITheme.Space12, 20);

            var header = PixelUITheme.CreateSolidBox(card.transform, "Header", PixelUITheme.Navy);
            var hle = header.gameObject.AddComponent<LayoutElement>();
            hle.minHeight = 52f;
            hle.preferredHeight = 52f;
            var hTxt = PixelUITheme.CreateLabel(header.transform, "Title", "SETTINGS & PRIVACY", 20f, PixelUITheme.TextLight, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.Stretch(hTxt.rectTransform, 8, 4, 8, 4);

            var (_, content) = PixelUITheme.CreateScrollView(card.transform, "SettingsScroll", 10f, 4);
            content.transform.parent.parent.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // Group 1: Audio
            PixelUITheme.CreateLabel(content, "GrpAudio", "AUDIO", 14f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateToggleRow(content, "SoundToggle", "Sound", "Background office music and interaction sound effects.", !copy.muted, isOn =>
            {
                copy.muted = !isOn;
                mgr.ApplySettings(copy);
            });

            // Group 2: Accessibility
            PixelUITheme.CreateLabel(content, "GrpAccess", "ACCESSIBILITY", 14f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateToggleRow(content, "ReducedMotionToggle", "Reduced Motion", "Minimize transitions and ambient movement.", copy.reducedMotion, isOn =>
            {
                copy.reducedMotion = isOn;
                mgr.ApplySettings(copy);
            });

            // Group 3: Interview Mode
            PixelUITheme.CreateLabel(content, "GrpAi", "INTERVIEW MODE", 14f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateToggleRow(content, "DemoModeToggle", "Demonstration Mode (Local Only)", "Stay strictly offline on your device without sending answers to an external AI service.", copy.preferDemoMode, isOn =>
            {
                copy.preferDemoMode = isOn;
                mgr.ApplySettings(copy);
            });

            // Group 4: Progress
            PixelUITheme.CreateLabel(content, "GrpProg", "PROGRESS", 14f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateToggleRow(content, "SaveDeviceToggle", "Save Progress on This Device", "Store XP, badges, and visited career summaries locally.", copy.optInLocalSave, isOn =>
            {
                copy.optInLocalSave = isOn;
                if (!isOn) mgr.SaveService.DeleteSavedProgress();
                mgr.ApplySettings(copy);
            });

            // Collapsible Privacy & Simulation Notice
            var (_, privBody) = PixelUITheme.CreateCollapsibleSection(content, "PrivacyDetails", "Privacy & Simulation Details", startExpanded: false);
            PixelUITheme.CreateLabel(privBody.transform, "PrivText",
                "• CareerQuest requires no account, name, email, or school ID.\n" +
                "• Auto AI mode sends interview answers to the CareerQuest server for practice follow-ups; server interview state expires after 30 minutes of inactivity and raw answers are not logged.\n" +
                "• Local device saves store only XP, badges, and activity summaries — never API keys.\n" +
                "• All employers and feedback are fictional educational practice, not hiring evaluations.",
                13f, PixelUITheme.TextMuted);

            PixelUITheme.CreateButton(content, "ResetProgressBtn", "Reset Progress...", () =>
            {
                ShowConfirmDialog(
                    canvasParent,
                    "Reset Progress?",
                    "This removes your XP, badges, visited booths, and any saved device progress, then starts a fresh guest session.",
                    "Reset Progress",
                    "Cancel",
                    onConfirm: () =>
                    {
                        mgr.ResetAllProgressAndStartFresh();
                        UnityEngine.Object.Destroy(overlay);
                        onProgressReset?.Invoke();
                        onClosed?.Invoke();
                    },
                    destructive: true
                );
            }, variant: "danger", minHeight: 44f, fontSize: 15f);

            // Footer
            var footer = new GameObject("Footer", typeof(RectTransform));
            footer.transform.SetParent(card.transform, false);
            PixelUITheme.AddHorizontalLayout(footer, 10f, 0, TextAnchor.MiddleRight);

            var menuBtn = PixelUITheme.CreateButton(footer.transform, "MainMenuBtn", "Main Menu", () =>
            {
                UnityEngine.Object.Destroy(overlay);
                onClosed?.Invoke();
                mgr.NavigateTo(SceneNames.MainMenu);
            }, variant: "dark", minHeight: PixelUITheme.MinTouchHeight);
            menuBtn.gameObject.AddComponent<LayoutElement>().minWidth = 150f;

            var closeBtn = PixelUITheme.CreateButton(footer.transform, "CloseBtn", "Done", () =>
            {
                mgr.ApplySettings(copy);
                UnityEngine.Object.Destroy(overlay);
                onClosed?.Invoke();
            }, variant: "teal", minHeight: PixelUITheme.MinTouchHeight);
            closeBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            return overlay;
        }

        private static GameObject CreateOverlay(Transform parent, string name)
        {
            var overlay = PixelUITheme.CreateSolidBox(parent, name, PixelUITheme.Overlay).gameObject;
            PixelUITheme.Stretch(overlay.GetComponent<RectTransform>());
            return overlay;
        }
    }
}
