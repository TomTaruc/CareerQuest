using System.Collections;
using System.Collections.Generic;
using System.IO;
using CareerQuest.Core;
using CareerQuest.Interaction;
using CareerQuest.Player;
using CareerQuest.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace CareerQuest.Tests.PlayMode
{
    /// <summary>
    /// Batchmode-safe Play Mode visual render test for CareerQuest V1.1:
    /// captures desktop (1280x720, 1366x768, 1920x1080) and mobile (390x844, 360x800)
    /// RenderTexture snapshots across every screen and interactive state.
    /// </summary>
    public class CareerQuestVisualCaptureTests
    {
        private static string ShotDir => Path.GetFullPath("qa/screenshots/unity");

        private static void RenderCameraToPng(string fileName, int width = 1280, int height = 720)
        {
            Directory.CreateDirectory(ShotDir);
            Camera cam = Camera.main;
            if (cam == null) return;

            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var prevTarget = cam.targetTexture;
            var prevActive = RenderTexture.active;

            // Temporarily switch overlay canvases to ScreenSpaceCamera so UI renders into the RenderTexture too
            var canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            var prevModes = new RenderMode[canvases.Length];
            var prevCams = new Camera[canvases.Length];
            for (int i = 0; i < canvases.Length; i++)
            {
                prevModes[i] = canvases[i].renderMode;
                prevCams[i] = canvases[i].worldCamera;
                if (canvases[i].renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    canvases[i].renderMode = RenderMode.ScreenSpaceCamera;
                    canvases[i].worldCamera = cam;
                    canvases[i].planeDistance = 1f;
                }
            }
            Canvas.ForceUpdateCanvases();

            cam.targetTexture = rt;
            cam.Render();

            RenderTexture.active = rt;
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();

            File.WriteAllBytes(Path.Combine(ShotDir, fileName), tex.EncodeToPNG());

            // Restore canvases and camera cleanly
            for (int i = 0; i < canvases.Length; i++)
            {
                canvases[i].renderMode = prevModes[i];
                canvases[i].worldCamera = prevCams[i];
            }
            cam.targetTexture = prevTarget;
            RenderTexture.active = prevActive;
            Object.Destroy(tex);
            rt.Release();
            Object.Destroy(rt);
        }

        [UnityTest]
        public IEnumerator Capture_CoreScenesAndModals_ForVisualQA()
        {
            var mgr = GuestSessionManager.EnsureExists();
            mgr.StartFreshGuestSession();
            mgr.Settings.preferDemoMode = true;
            mgr.Settings.reducedMotion = true;
            PixelUITheme.ViewportOverride = null;

            // 1. Main Menu (1280x720)
            yield return SceneManager.LoadSceneAsync(SceneNames.MainMenu);
            yield return null;
            RenderCameraToPng("01_main_menu.png", 1280, 720);

            // 2. Side-View Office Entrance
            yield return SceneManager.LoadSceneAsync(SceneNames.OfficeEntrance);
            yield return null;
            RenderCameraToPng("02_office_entrance.png", 1280, 720);

            // 3. Enter Office Interaction prompt visible
            var svPlayer = Object.FindFirstObjectByType<SideViewPlayerController>();
            var door = Object.FindFirstObjectByType<OfficeDoorTrigger>();
            if (svPlayer != null && door != null)
            {
                svPlayer.transform.position = new Vector3(door.transform.position.x, svPlayer.transform.position.y, 0f);
                yield return null;
                RenderCameraToPng("03_enter_office_interaction.png", 1280, 720);
            }

            // 4. Full Top-Down Career Lobby with 5 Mini-Offices & Doors
            mgr.ActiveSession.welcomeDismissed = true;
            yield return SceneManager.LoadSceneAsync(SceneNames.CareerLobby);
            yield return null;
            RenderCameraToPng("04_topdown_career_lobby.png", 1280, 720);
            RenderCameraToPng("19_desktop_lobby_1920x1080.png", 1920, 1080);

            // 4b. Office Door Open + Prompt Highlight (Software Developer Office)
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var tdPlayer = Object.FindFirstObjectByType<TopDownPlayerController>();
            var devBooth = System.Array.Find(lobby.careerBooths, b => b.careerId == "software_developer");
            if (tdPlayer != null && devBooth != null)
            {
                tdPlayer.TeleportTo(devBooth.InteractionAnchor);
                yield return null;
                RenderCameraToPng("04b_lobby_office_door_focused.png", 1280, 720);
            }

            // 5. Streamlined 3-Step Welcome Desk Modal
            lobby.OpenWelcomeGuide();
            yield return null;
            RenderCameraToPng("05_welcome_desk_modal.png", 1280, 720);

            // 6. Concise Role Info Modal (Software Developer)
            yield return SceneManager.LoadSceneAsync(SceneNames.CareerLobby);
            yield return null;
            lobby = Object.FindFirstObjectByType<LobbySceneController>();
            lobby.OpenBoothRoleInfo("software_developer");
            yield return null;
            RenderCameraToPng("06_role_info_software_developer.png", 1280, 720);

            // 7. Interview Room — Opposing Portraits & A/B/C/D Assisted Choices
            mgr.SelectBoothForInterview("software_developer");
            yield return SceneManager.LoadSceneAsync(SceneNames.InterviewRoom);
            yield return new WaitForSecondsRealtime(0.25f);
            RenderCameraToPng("07_interview_room.png", 1280, 720);
            RenderCameraToPng("20_desktop_interview_1366x768.png", 1366, 768);

            // 7b. Interview Room — Option A selected & loaded into editable box
            var room = Object.FindFirstObjectByType<InterviewRoomController>();
            if (room != null)
            {
                room.SelectOption(0);
                yield return null;
                RenderCameraToPng("07b_interview_room_option_selected.png", 1280, 720);

                // 7c. Expandable Conversation History Drawer
                room.ToggleHistoryDrawer();
                yield return null;
                RenderCameraToPng("07c_interview_history_drawer.png", 1280, 720);
                room.ToggleHistoryDrawer();
            }

            // 8. Results View (Your Skills + Careers to Explore + Next Steps)
            var result = mgr.AssessmentEngine.Evaluate(
                "int_qa_01",
                mgr.ActiveSession.sessionId,
                "software_developer",
                "demo",
                new List<InterviewResponseRecord>
                {
                    new InterviewResponseRecord { responseId = "r1", questionId = "sd_q1", mainQuestionIndex = 1, answerSource = "preset", answerText = "I would organize our tasks on a board, check deadlines, and align teammates on priorities." },
                    new InterviewResponseRecord { responseId = "r2", questionId = "sd_q2", mainQuestionIndex = 2, answerSource = "preset_edited", answerText = "I listen to every classmate, facilitate discussion, and help the team agree on a fair plan." },
                    new InterviewResponseRecord { responseId = "r3", questionId = "sd_q3", mainQuestionIndex = 3, answerSource = "custom", answerText = "I divide the learning checklist with teammates and schedule short progress updates." },
                    new InterviewResponseRecord { responseId = "r4", questionId = "sd_q4", mainQuestionIndex = 4, answerSource = "preset", answerText = "I review task dependencies, reassign blocked work fairly, and communicate status clearly." },
                    new InterviewResponseRecord { responseId = "r5", questionId = "sd_q5", mainQuestionIndex = 5, answerSource = "custom", answerText = "I explain concepts in plain language using a relatable everyday example." }
                }
            );
            mgr.RecordCompletedAssessment(result);
            yield return SceneManager.LoadSceneAsync(SceneNames.ResultsView);
            yield return null;
            RenderCameraToPng("08_results_assessment_and_matching.png", 1280, 720);

            // 9. Playable Pilot Trial Mission (IT Project Coordinator Task Board)
            mgr.SetSelectedCareer("it_project_coordinator");
            yield return SceneManager.LoadSceneAsync(SceneNames.TrialMission);
            yield return null;
            RenderCameraToPng("09_trial_mission_project_coordinator.png", 1280, 720);

            // 10. Honest Mission Preview (Software Developer)
            mgr.SetSelectedCareer("software_developer");
            yield return SceneManager.LoadSceneAsync(SceneNames.TrialMission);
            yield return null;
            RenderCameraToPng("10_mission_preview_software_dev.png", 1280, 720);

            // 11. Personalized 4-Stage Career Roadmap (IT Project Coordinator)
            mgr.SetSelectedCareer("it_project_coordinator");
            yield return SceneManager.LoadSceneAsync(SceneNames.CareerRoadmap);
            yield return null;
            RenderCameraToPng("11_personalized_roadmap.png", 1280, 720);

            // 13. Graphical Career Journal Modal (1280x720)
            yield return SceneManager.LoadSceneAsync(SceneNames.CareerLobby);
            yield return null;
            var hud = Object.FindFirstObjectByType<PersistentHudController>();
            CareerQuestModals.ShowCareerJournalModal(hud.Canvas.transform, null);
            yield return null;
            RenderCameraToPng("13_career_journal.png", 1280, 720);

            // 14. Grouped Settings & Privacy Modal (1280x720)
            yield return SceneManager.LoadSceneAsync(SceneNames.CareerLobby);
            yield return null;
            hud = Object.FindFirstObjectByType<PersistentHudController>();
            CareerQuestModals.ShowSettingsModal(hud.Canvas.transform, null);
            yield return null;
            RenderCameraToPng("14_settings_privacy.png", 1280, 720);

            // 15. Insufficient Evidence Results View (More Practice Needed)
            var sparse = mgr.AssessmentEngine.Evaluate(
                "int_qa_sparse",
                mgr.ActiveSession.sessionId,
                "cybersecurity_analyst",
                "fallback",
                new List<InterviewResponseRecord>
                {
                    new InterviewResponseRecord { responseId = "s1", questionId = "cs_q1", mainQuestionIndex = 1, isSkipped = true },
                    new InterviewResponseRecord { responseId = "s2", questionId = "cs_q2", mainQuestionIndex = 2, isSkipped = true }
                }
            );
            mgr.RecordCompletedAssessment(sparse);
            yield return SceneManager.LoadSceneAsync(SceneNames.ResultsView);
            yield return null;
            RenderCameraToPng("15_results_insufficient_evidence.png", 1280, 720);

            // ---------- Mobile Portrait Captures (with true portrait layout enabled) ----------
            try
            {
                // 12. Mobile Lobby (390x844)
                PixelUITheme.ViewportOverride = new Vector2Int(390, 844);
                yield return SceneManager.LoadSceneAsync(SceneNames.CareerLobby);
                yield return null;
                RenderCameraToPng("12_mobile_lobby_390x844.png", 390, 844);

                // 16. Mobile Interview Room (390x844) with Option A selected
                mgr.SelectBoothForInterview("data_analyst");
                yield return SceneManager.LoadSceneAsync(SceneNames.InterviewRoom);
                yield return new WaitForSecondsRealtime(0.25f);
                var mobRoom = Object.FindFirstObjectByType<InterviewRoomController>();
                mobRoom?.SelectOption(0);
                yield return null;
                RenderCameraToPng("16_mobile_interview_390x844.png", 390, 844);

                // 17. Mobile Roadmap (390x844)
                mgr.SetSelectedCareer("it_project_coordinator");
                yield return SceneManager.LoadSceneAsync(SceneNames.CareerRoadmap);
                yield return null;
                RenderCameraToPng("17_mobile_roadmap_390x844.png", 390, 844);

                // 18. Narrow Mobile Main Menu (360x800)
                PixelUITheme.ViewportOverride = new Vector2Int(360, 800);
                yield return SceneManager.LoadSceneAsync(SceneNames.MainMenu);
                yield return null;
                RenderCameraToPng("18_mobile_main_menu_360x800.png", 360, 800);
            }
            finally
            {
                PixelUITheme.ViewportOverride = null;
            }

            Assert.IsTrue(File.Exists(Path.Combine(ShotDir, "04_topdown_career_lobby.png")),
                "Top-down lobby screenshot was not written.");
            Assert.IsTrue(File.Exists(Path.Combine(ShotDir, "07b_interview_room_option_selected.png")),
                "Interview room option-selected screenshot was not written.");
        }
    }
}
