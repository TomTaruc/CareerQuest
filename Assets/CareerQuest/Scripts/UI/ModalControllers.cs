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
    /// Reusable pixel-art modal controllers: ConfirmDialog, WelcomeModal, RoleInfoModal,
    /// CareerJournalModal, and SettingsModal.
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
            crt.sizeDelta = new Vector2(520f, 260f);
            PixelUITheme.AddVerticalLayout(card.gameObject, 14f, 22);

            PixelUITheme.CreateLabel(card.transform, "Title", title, 22f, PixelUITheme.Navy, FontStyles.Bold);
            var bodyLbl = PixelUITheme.CreateLabel(card.transform, "Body", body, 16f, PixelUITheme.TextDark);
            bodyLbl.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            var row = new GameObject("Buttons", typeof(RectTransform));
            row.transform.SetParent(card.transform, false);
            PixelUITheme.AddHorizontalLayout(row, 12f, 0, TextAnchor.MiddleRight);

            var cancelBtn = PixelUITheme.CreateButton(row.transform, "CancelBtn", cancelLabel, () =>
            {
                UnityEngine.Object.Destroy(overlay);
                onCancel?.Invoke();
            }, variant: "cream", minHeight: 44f);
            cancelBtn.gameObject.AddComponent<LayoutElement>().minWidth = 140f;

            var okBtn = PixelUITheme.CreateButton(row.transform, "ConfirmBtn", confirmLabel, () =>
            {
                UnityEngine.Object.Destroy(overlay);
                onConfirm?.Invoke();
            }, variant: destructive ? "danger" : "teal", minHeight: 44f);
            okBtn.gameObject.AddComponent<LayoutElement>().minWidth = 170f;

            return overlay;
        }

        public static GameObject ShowWelcomeDeskModal(Transform canvasParent, Action onClosed)
        {
            var overlay = CreateOverlay(canvasParent, "WelcomeModalOverlay");
            var card = PixelUITheme.CreatePanel(overlay.transform, "WelcomeCard", dark: false);
            var crt = card.rectTransform;
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = new Vector2(680f, 500f);
            PixelUITheme.AddVerticalLayout(card.gameObject, 12f, 22);

            // Header bar
            var header = PixelUITheme.CreateSolidBox(card.transform, "Header", PixelUITheme.Navy);
            header.gameObject.AddComponent<LayoutElement>().minHeight = 48f;
            var hLbl = PixelUITheme.CreateLabel(header.transform, "Title", "WELCOME TO CAREERQUEST HQ", 20f, PixelUITheme.TextLight, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.Stretch(hLbl.rectTransform, 12, 4, 12, 4);

            var (_, content) = PixelUITheme.CreateScrollView(card.transform, "WelcomeScroll", 10f, 6);
            content.transform.parent.parent.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            PixelUITheme.CreateLabel(content, "Intro",
                "CareerQuest lets you try five beginner-friendly IT career paths in one cozy virtual career fair — no registration or job experience required.",
                16f, PixelUITheme.TextDark);
            PixelUITheme.CreateLabel(content, "MoveTitle", "How to Move & Interact", 17f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(content, "MoveBody",
                "• Laptop / Desktop: Walk with WASD or Arrow Keys. Press E near any booth or desk to talk.\n• Mobile / Quick Access: Use the on-screen D-Pad, tap a booth, or open the Quick Booths menu in the top bar.",
                15f, PixelUITheme.TextDark);
            PixelUITheme.CreateLabel(content, "IntTitle", "How Practice Interviews Work", 17f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(content, "IntBody",
                "• Each booth has 7 short situational questions (plus up to 2 brief follow-ups).\n• Answer in your own words — school projects or what you would try both count. You can skip any question.\n• After finishing, you'll see evidence-based skill feedback, up to 3 career suggestions, a trial mission, and a personalized roadmap.",
                15f, PixelUITheme.TextDark);
            PixelUITheme.CreateLabel(content, "Notice",
                "Important Reminder: All employer NPCs, companies, and workplace scenarios are fictional simulations built for student learning and exploration, not real hiring decisions.",
                14f, PixelUITheme.TextMuted, FontStyles.Italic);

            var closeBtn = PixelUITheme.CreateButton(card.transform, "CloseBtn", "Got It — Explore the Lobby", () =>
            {
                if (GuestSessionManager.Instance != null)
                {
                    GuestSessionManager.Instance.ActiveSession.welcomeDismissed = true;
                }
                UnityEngine.Object.Destroy(overlay);
                onClosed?.Invoke();
            }, variant: "teal", minHeight: 46f);

            return overlay;
        }

        public static GameObject ShowRoleInfoModal(
            Transform canvasParent,
            CareerRole role,
            Action onApplyForInterview,
            Action onOpenRoadmapDirect,
            Action onClose)
        {
            var overlay = CreateOverlay(canvasParent, "RoleInfoOverlay");
            var card = PixelUITheme.CreatePanel(overlay.transform, "RoleInfoCard", dark: false);
            var crt = card.rectTransform;
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = new Vector2(740f, 560f);
            PixelUITheme.AddVerticalLayout(card.gameObject, 10f, 20);

            // Role accent header with NPC portrait
            var banner = PixelUITheme.CreateSolidBox(card.transform, "RoleBanner", PixelUITheme.Hex(role.accentHex));
            var bannerLe = banner.gameObject.AddComponent<LayoutElement>();
            bannerLe.minHeight = 76f;
            bannerLe.preferredHeight = 76f;
            PixelUITheme.AddHorizontalLayout(banner.gameObject, 14f, 10, TextAnchor.MiddleLeft);

            var portraitGo = new GameObject("Portrait", typeof(RectTransform));
            portraitGo.transform.SetParent(banner.transform, false);
            var pImg = portraitGo.AddComponent<Image>();
            pImg.sprite = PixelUITheme.Catalog?.GetPortraitForCareer(role.id);
            pImg.preserveAspect = true;
            var ple = portraitGo.AddComponent<LayoutElement>();
            ple.minWidth = 56f;
            ple.minHeight = 56f;
            ple.preferredWidth = 56f;
            ple.preferredHeight = 56f;
            ple.flexibleWidth = 0f;
            ple.flexibleHeight = 0f;

            var titleCol = new GameObject("TitleCol", typeof(RectTransform));
            titleCol.transform.SetParent(banner.transform, false);
            titleCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
            PixelUITheme.AddVerticalLayout(titleCol, 2f, 0);
            PixelUITheme.CreateLabel(titleCol.transform, "RoleName", role.name, 22f, PixelUITheme.TextLight, FontStyles.Bold);
            PixelUITheme.CreateLabel(titleCol.transform, "NpcMeta",
                $"{role.npc.name} — {role.npc.title} at {role.npc.company} (Fictional Employer)",
                14f, PixelUITheme.CreamHi);

            // Scrollable role body
            var (_, content) = PixelUITheme.CreateScrollView(card.transform, "RoleScroll", 8f, 6);
            content.transform.parent.parent.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            PixelUITheme.CreateLabel(content, "Greeting", $"\"{role.npc.greeting}\"", 15f, PixelUITheme.Navy, FontStyles.Italic);
            PixelUITheme.CreateLabel(content, "WhatHdr", "What This Role Involves", 16f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(content, "Summary", role.summary, 15f, PixelUITheme.TextDark);

            PixelUITheme.CreateLabel(content, "RespHdr", "Typical Responsibilities", 16f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(content, "RespList", "• " + string.Join("\n• ", role.responsibilities), 14f, PixelUITheme.TextDark);

            PixelUITheme.CreateLabel(content, "SkillHdr", "Examples of Helpful Skills", 16f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(content, "SkillList", string.Join("  |  ", role.skillExamples), 14f, PixelUITheme.TextDark);

            PixelUITheme.CreateLabel(content, "PracticeHdr", "About This Practice Activity", 16f, PixelUITheme.Teal, FontStyles.Bold);
            PixelUITheme.CreateLabel(content, "PracticeBody", role.practiceExplanation, 14f, PixelUITheme.TextMuted);

            // Action buttons
            var btnRow = new GameObject("Actions", typeof(RectTransform));
            btnRow.transform.SetParent(card.transform, false);
            PixelUITheme.AddHorizontalLayout(btnRow, 10f, 0, TextAnchor.MiddleRight);

            var backBtn = PixelUITheme.CreateButton(btnRow.transform, "ReturnBtn", "Return to Lobby", () =>
            {
                UnityEngine.Object.Destroy(overlay);
                onClose?.Invoke();
            }, variant: "cream", minHeight: 46f);
            backBtn.gameObject.AddComponent<LayoutElement>().minWidth = 155f;

            var mapBtn = PixelUITheme.CreateButton(btnRow.transform, "RoadmapBtn", "Preview Roadmap", () =>
            {
                UnityEngine.Object.Destroy(overlay);
                onOpenRoadmapDirect?.Invoke();
            }, variant: "dark", minHeight: 46f);
            mapBtn.gameObject.AddComponent<LayoutElement>().minWidth = 165f;

            var applyBtn = PixelUITheme.CreateButton(btnRow.transform, "ApplyBtn", "Apply for Practice Interview", () =>
            {
                UnityEngine.Object.Destroy(overlay);
                onApplyForInterview?.Invoke();
            }, variant: "teal", minHeight: 46f);
            applyBtn.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            return overlay;
        }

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
            crt.sizeDelta = new Vector2(760f, 560f);
            PixelUITheme.AddVerticalLayout(card.gameObject, 10f, 20);

            var header = PixelUITheme.CreateSolidBox(card.transform, "Header", PixelUITheme.Navy);
            header.gameObject.AddComponent<LayoutElement>().minHeight = 52f;
            string sessionMode = sess.isSavedSession && mgr.Settings.optInLocalSave
                ? "Saved Progress (Local Opt-In)"
                : "Temporary Guest Session";
            var hTxt = PixelUITheme.CreateLabel(header.transform, "Title",
                $"CAREER JOURNAL   |   {prog.explorationXp} XP   |   {sessionMode}",
                18f, PixelUITheme.TextLight, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.Stretch(hTxt.rectTransform, 10, 4, 10, 4);

            var (_, content) = PixelUITheme.CreateScrollView(card.transform, "JournalScroll", 10f, 8);
            content.transform.parent.parent.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // Badges
            PixelUITheme.CreateLabel(content, "BadgeHdr", $"Milestones & Badges ({prog.unlockedBadgeIds.Count}/{ProgressionService.AllBadges.Count})", 17f, PixelUITheme.Teal, FontStyles.Bold);
            foreach (var b in ProgressionService.AllBadges)
            {
                bool earned = prog.unlockedBadgeIds.Contains(b.id);
                string status = earned ? "[EARNED]" : "[Locked]";
                PixelUITheme.CreateLabel(content, "Badge_" + b.id,
                    $"{status} {b.name} — {b.description}",
                    14f, earned ? PixelUITheme.Navy : PixelUITheme.TextMuted, earned ? FontStyles.Bold : FontStyles.Normal);
            }

            // Visited booths
            PixelUITheme.CreateLabel(content, "BoothHdr", $"Visited Booths ({prog.visitedBoothIds.Count}/5)", 17f, PixelUITheme.Teal, FontStyles.Bold);
            if (prog.visitedBoothIds.Count == 0)
            {
                PixelUITheme.CreateLabel(content, "NoBooths", "No booths visited yet. Approach any career booth in the lobby!", 14f, PixelUITheme.TextMuted);
            }
            else
            {
                var names = new List<string>();
                foreach (var cid in prog.visitedBoothIds)
                {
                    var role = mgr.Content.GetCareer(cid);
                    names.Add(role != null ? role.name : cid);
                }
                PixelUITheme.CreateLabel(content, "BoothsList", string.Join("  •  ", names), 14f, PixelUITheme.TextDark);
            }

            // Completed interviews
            PixelUITheme.CreateLabel(content, "IntHdr", $"Completed Interviews ({prog.completedInterviews.Count})", 17f, PixelUITheme.Teal, FontStyles.Bold);
            if (prog.completedInterviews.Count == 0)
            {
                PixelUITheme.CreateLabel(content, "NoInt", "No practice interviews completed yet.", 14f, PixelUITheme.TextMuted);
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
                        ? "Insufficient evidence (no match invented)"
                        : (recNames.Count > 0 ? string.Join(", ", recNames) : "None");
                    PixelUITheme.CreateLabel(content, "Int_" + item.interviewId,
                        $"• {orig?.name ?? item.originalRoleId} ({item.assessmentSource} mode) -> Suggestions: {recsText}",
                        14f, PixelUITheme.TextDark);
                }
            }

            // Mission progress
            PixelUITheme.CreateLabel(content, "MisHdr", $"Trial Mission Activity ({prog.missionResults.Count})", 17f, PixelUITheme.Teal, FontStyles.Bold);
            if (prog.missionResults.Count == 0)
            {
                PixelUITheme.CreateLabel(content, "NoMis", "No playable trial mission completed yet.", 14f, PixelUITheme.TextMuted);
            }
            else
            {
                foreach (var m in prog.missionResults)
                {
                    var def = mgr.Content.GetMissionById(m.missionId);
                    PixelUITheme.CreateLabel(content, "Mis_" + m.missionId,
                        $"• {def?.title ?? m.missionId}: Completed ({m.selectedChoiceTag}, attempts: {m.attemptCount})",
                        14f, PixelUITheme.TextDark);
                }
            }

            // Opened Roadmaps
            PixelUITheme.CreateLabel(content, "MapHdr", $"Opened Career Roadmaps ({prog.openedRoadmapCareerIds.Count}/5)", 17f, PixelUITheme.Teal, FontStyles.Bold);
            if (prog.openedRoadmapCareerIds.Count == 0)
            {
                PixelUITheme.CreateLabel(content, "NoMap", "No roadmaps opened yet.", 14f, PixelUITheme.TextMuted);
            }
            else
            {
                var rNames = new List<string>();
                foreach (var cid in prog.openedRoadmapCareerIds)
                {
                    var rr = mgr.Content.GetCareer(cid);
                    rNames.Add(rr != null ? rr.name : cid);
                }
                PixelUITheme.CreateLabel(content, "MapsList", string.Join("  •  ", rNames), 14f, PixelUITheme.TextDark);
            }

            PixelUITheme.CreateButton(card.transform, "CloseBtn", "Close Journal", () =>
            {
                UnityEngine.Object.Destroy(overlay);
                onClosed?.Invoke();
            }, variant: "teal", minHeight: 46f);

            return overlay;
        }

        public static GameObject ShowSettingsModal(Transform canvasParent, Action onClosed, Action onProgressReset = null)
        {
            var mgr = GuestSessionManager.Instance;
            var copy = JsonUtility.FromJson<UserSettingsData>(JsonUtility.ToJson(mgr.Settings));

            var overlay = CreateOverlay(canvasParent, "SettingsOverlay");
            var card = PixelUITheme.CreatePanel(overlay.transform, "SettingsCard", dark: false);
            var crt = card.rectTransform;
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = new Vector2(640f, 540f);
            PixelUITheme.AddVerticalLayout(card.gameObject, 10f, 20);

            var header = PixelUITheme.CreateSolidBox(card.transform, "Header", PixelUITheme.Navy);
            header.gameObject.AddComponent<LayoutElement>().minHeight = 46f;
            var hTxt = PixelUITheme.CreateLabel(header.transform, "Title", "SETTINGS & PRIVACY", 19f, PixelUITheme.TextLight, FontStyles.Bold, TextAlignmentOptions.Center);
            PixelUITheme.Stretch(hTxt.rectTransform, 8, 4, 8, 4);

            var (_, content) = PixelUITheme.CreateScrollView(card.transform, "SettingsScroll", 12f, 6);
            content.transform.parent.parent.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // Audio toggles (accessible button toggles for clean pixel styling)
            Button muteBtn = null;
            muteBtn = PixelUITheme.CreateButton(content, "MuteToggle",
                copy.muted ? "Audio: MUTED (Click to Unmute)" : "Audio: ON (Click to Mute)",
                () =>
                {
                    copy.muted = !copy.muted;
                    muteBtn.GetComponentInChildren<TextMeshProUGUI>().text =
                        copy.muted ? "Audio: MUTED (Click to Unmute)" : "Audio: ON (Click to Mute)";
                    mgr.ApplySettings(copy);
                }, variant: "cream", minHeight: 42f);

            Button demoBtn = null;
            demoBtn = PixelUITheme.CreateButton(content, "DemoToggle",
                copy.preferDemoMode
                    ? "AI Interview Mode: Demonstration Mode (Local Only)"
                    : "AI Interview Mode: Auto (Live Backend if Available, else Fallback)",
                () =>
                {
                    copy.preferDemoMode = !copy.preferDemoMode;
                    demoBtn.GetComponentInChildren<TextMeshProUGUI>().text = copy.preferDemoMode
                        ? "AI Interview Mode: Demonstration Mode (Local Only)"
                        : "AI Interview Mode: Auto (Live Backend if Available, else Fallback)";
                    mgr.ApplySettings(copy);
                }, variant: "cream", minHeight: 42f);

            PixelUITheme.CreateLabel(content, "AiPrivacy",
                "Privacy note: Live AI mode sends your practice answers to the configured CareerQuest backend server. Choose Demonstration Mode to keep all responses strictly local on your device.",
                13f, PixelUITheme.TextMuted);

            Button motionBtn = null;
            motionBtn = PixelUITheme.CreateButton(content, "ReducedMotionToggle",
                copy.reducedMotion ? "Reduced Motion: ON" : "Reduced Motion: OFF",
                () =>
                {
                    copy.reducedMotion = !copy.reducedMotion;
                    motionBtn.GetComponentInChildren<TextMeshProUGUI>().text =
                        copy.reducedMotion ? "Reduced Motion: ON" : "Reduced Motion: OFF";
                    mgr.ApplySettings(copy);
                }, variant: "cream", minHeight: 42f);

            Button saveBtn = null;
            saveBtn = PixelUITheme.CreateButton(content, "LocalSaveToggle",
                copy.optInLocalSave
                    ? "Optional Local Progress Save: ENABLED"
                    : "Optional Local Progress Save: OFF (Temporary Guest Session)",
                () =>
                {
                    copy.optInLocalSave = !copy.optInLocalSave;
                    saveBtn.GetComponentInChildren<TextMeshProUGUI>().text = copy.optInLocalSave
                        ? "Optional Local Progress Save: ENABLED"
                        : "Optional Local Progress Save: OFF (Temporary Guest Session)";
                    if (!copy.optInLocalSave)
                    {
                        mgr.SaveService.DeleteSavedProgress();
                    }
                    mgr.ApplySettings(copy);
                }, variant: "cream", minHeight: 42f);

            PixelUITheme.CreateLabel(content, "SaveExplain",
                "Local save stores only XP, badges, visited booths, and interview/mission summaries on this browser/device — never raw personal interview answers or API keys.",
                13f, PixelUITheme.TextMuted);

            PixelUITheme.CreateButton(content, "ResetProgressBtn", "Reset Exploration Progress...", () =>
            {
                ShowConfirmDialog(
                    canvasParent,
                    "Reset All Progress?",
                    "This clears your current XP, badges, visited booths, and any saved local progress, and starts a fresh guest session. This cannot be undone.",
                    "Yes, Reset Progress",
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
            }, variant: "danger", minHeight: 44f);

            // Bottom row
            var footer = new GameObject("Footer", typeof(RectTransform));
            footer.transform.SetParent(card.transform, false);
            PixelUITheme.AddHorizontalLayout(footer, 10f, 0, TextAnchor.MiddleRight);

            var menuBtn = PixelUITheme.CreateButton(footer.transform, "MainMenuBtn", "Return to Main Menu", () =>
            {
                UnityEngine.Object.Destroy(overlay);
                onClosed?.Invoke();
                mgr.NavigateTo(SceneNames.MainMenu);
            }, variant: "dark", minHeight: 44f);
            menuBtn.gameObject.AddComponent<LayoutElement>().minWidth = 190f;

            var closeBtn = PixelUITheme.CreateButton(footer.transform, "CloseBtn", "Save & Close", () =>
            {
                mgr.ApplySettings(copy);
                UnityEngine.Object.Destroy(overlay);
                onClosed?.Invoke();
            }, variant: "teal", minHeight: 44f);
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
