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
    /// Batchmode-safe Play Mode visual render test: loads every scene & key state,
    /// renders Camera.main into a 1280x720 RenderTexture (no WaitForEndOfFrame hang),
    /// and writes crisp PNG snapshots to qa/screenshots/unity/.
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

            // 1. Main Menu
            yield return SceneManager.LoadSceneAsync(SceneNames.MainMenu);
            yield return null;
            RenderCameraToPng("01_main_menu.png");

            // 2. Side-View Office Entrance
            yield return SceneManager.LoadSceneAsync(SceneNames.OfficeEntrance);
            yield return null;
            RenderCameraToPng("02_office_entrance.png");

            // 3. Enter Office Interaction prompt visible
            var svPlayer = Object.FindFirstObjectByType<SideViewPlayerController>();
            var door = Object.FindFirstObjectByType<OfficeDoorTrigger>();
            if (svPlayer != null && door != null)
            {
                svPlayer.transform.position = new Vector3(door.transform.position.x, svPlayer.transform.position.y, 0f);
                yield return null;
                RenderCameraToPng("03_enter_office_interaction.png");
            }

            // 4. Full Top-Down Career Fair Lobby (Welcome dismissed so full map is visible)
            mgr.ActiveSession.welcomeDismissed = true;
            yield return SceneManager.LoadSceneAsync(SceneNames.CareerLobby);
            yield return null;
            RenderCameraToPng("04_topdown_career_lobby.png");

            // 5. Welcome Desk Modal
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            lobby.OpenWelcomeGuide();
            yield return null;
            RenderCameraToPng("05_welcome_desk_modal.png");

            // 6. Role Info Modal (Software Developer)
            yield return SceneManager.LoadSceneAsync(SceneNames.CareerLobby);
            yield return null;
            lobby = Object.FindFirstObjectByType<LobbySceneController>();
            lobby.OpenBoothRoleInfo("software_developer");
            yield return null;
            RenderCameraToPng("06_role_info_software_developer.png");

            // 7. Interview Room
            mgr.SelectBoothForInterview("software_developer");
            yield return SceneManager.LoadSceneAsync(SceneNames.InterviewRoom);
            yield return new WaitForSecondsRealtime(0.2f);
            RenderCameraToPng("07_interview_room.png");

            // 8. Results View (Skill Assessment + Career Matching — Scenario 1)
            var result = mgr.AssessmentEngine.Evaluate(
                "int_qa_01",
                mgr.ActiveSession.sessionId,
                "software_developer",
                "demo",
                new List<InterviewResponseRecord>
                {
                    new InterviewResponseRecord { responseId = "r1", questionId = "sd_q1", mainQuestionIndex = 1, answerText = "I would organize our tasks on a board, check deadlines, and align teammates on priorities." },
                    new InterviewResponseRecord { responseId = "r2", questionId = "sd_q2", mainQuestionIndex = 2, answerText = "I listen to every classmate, facilitate discussion, and help the team agree on a fair plan." },
                    new InterviewResponseRecord { responseId = "r3", questionId = "sd_q3", mainQuestionIndex = 3, answerText = "I divide the learning checklist with teammates and schedule short progress updates." },
                    new InterviewResponseRecord { responseId = "r4", questionId = "sd_q4", mainQuestionIndex = 4, answerText = "I review task dependencies, reassign blocked work fairly, and communicate status clearly." },
                    new InterviewResponseRecord { responseId = "r5", questionId = "sd_q5", mainQuestionIndex = 5, answerText = "I explain concepts in plain language using a relatable everyday example." }
                }
            );
            mgr.RecordCompletedAssessment(result);
            yield return SceneManager.LoadSceneAsync(SceneNames.ResultsView);
            yield return null;
            RenderCameraToPng("08_results_assessment_and_matching.png");

            // 9. Playable Pilot Trial Mission (IT Project Coordinator Task Board)
            mgr.SetSelectedCareer("it_project_coordinator");
            yield return SceneManager.LoadSceneAsync(SceneNames.TrialMission);
            yield return null;
            RenderCameraToPng("09_trial_mission_project_coordinator.png");

            // 10. Honest Mission Preview (Software Developer)
            mgr.SetSelectedCareer("software_developer");
            yield return SceneManager.LoadSceneAsync(SceneNames.TrialMission);
            yield return null;
            RenderCameraToPng("10_mission_preview_software_dev.png");

            // 11. Personalized Career Roadmap (IT Project Coordinator)
            mgr.SetSelectedCareer("it_project_coordinator");
            yield return SceneManager.LoadSceneAsync(SceneNames.CareerRoadmap);
            yield return null;
            RenderCameraToPng("11_personalized_roadmap.png");

            // 12. Mobile portrait render of Lobby (390x844)
            yield return SceneManager.LoadSceneAsync(SceneNames.CareerLobby);
            yield return null;
            RenderCameraToPng("12_mobile_lobby_390x844.png", 390, 844);

            // 13. Career Journal Modal
            var hud = Object.FindFirstObjectByType<PersistentHudController>();
            CareerQuestModals.ShowCareerJournalModal(hud.Canvas.transform, null);
            yield return null;
            RenderCameraToPng("13_career_journal.png");

            // 14. Settings & Privacy Modal
            yield return SceneManager.LoadSceneAsync(SceneNames.CareerLobby);
            yield return null;
            hud = Object.FindFirstObjectByType<PersistentHudController>();
            CareerQuestModals.ShowSettingsModal(hud.Canvas.transform, null);
            yield return null;
            RenderCameraToPng("14_settings_privacy.png");

            // 15. Insufficient Evidence Results View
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
            RenderCameraToPng("15_results_insufficient_evidence.png");

            // 16. Mobile Interview Room (390x844)
            mgr.SelectBoothForInterview("data_analyst");
            yield return SceneManager.LoadSceneAsync(SceneNames.InterviewRoom);
            yield return new WaitForSecondsRealtime(0.2f);
            RenderCameraToPng("16_mobile_interview_390x844.png", 390, 844);

            // 17. Mobile Roadmap (390x844)
            mgr.SetSelectedCareer("it_project_coordinator");
            yield return SceneManager.LoadSceneAsync(SceneNames.CareerRoadmap);
            yield return null;
            RenderCameraToPng("17_mobile_roadmap_390x844.png", 390, 844);

            Assert.IsTrue(File.Exists(Path.Combine(ShotDir, "04_topdown_career_lobby.png")),
                "Top-down lobby screenshot was not written.");
        }
    }
}
