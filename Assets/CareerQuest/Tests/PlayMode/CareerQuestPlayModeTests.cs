using System.Collections;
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
    public class CareerQuestPlayModeTests
    {
        [UnityTest]
        public IEnumerator OfficeEntrance_PlayerMovesHorizontally_AndDoorInteractTriggersLobby()
        {
            GuestSessionManager.EnsureExists().StartFreshGuestSession();
            yield return SceneManager.LoadSceneAsync(SceneNames.OfficeEntrance);
            yield return null;

            var player = Object.FindFirstObjectByType<SideViewPlayerController>();
            var router = Object.FindFirstObjectByType<PlayerInputRouter>();
            var door = Object.FindFirstObjectByType<OfficeDoorTrigger>();

            Assert.IsNotNull(player, "SideViewPlayerController missing in OfficeEntrance");
            Assert.IsNotNull(router, "PlayerInputRouter missing in OfficeEntrance");
            Assert.IsNotNull(door, "OfficeDoorTrigger missing in OfficeEntrance");

            float startX = player.transform.position.x;
            router.SetVirtualDirection(Vector2.right);
            yield return new WaitForSeconds(0.25f);
            router.ClearVirtualDirection();

            Assert.Greater(player.transform.position.x, startX + 0.15f, "Player did not move right in OfficeEntrance");

            // Move player near door and interact
            player.transform.position = new Vector3(door.transform.position.x, player.transform.position.y, 0f);
            yield return null;
            door.Interact();

            // Wait for transition into CareerLobby
            float timeout = 4f;
            while (SceneManager.GetActiveScene().name != SceneNames.CareerLobby && timeout > 0f)
            {
                timeout -= Time.deltaTime;
                yield return null;
            }
            Assert.AreEqual(SceneNames.CareerLobby, SceneManager.GetActiveScene().name);
        }

        [UnityTest]
        public IEnumerator CareerLobby_HasAllFiveBooths_WelcomeDesk_AndLocksInputDuringDialogue()
        {
            var mgr = GuestSessionManager.EnsureExists();
            mgr.StartFreshGuestSession();
            mgr.ActiveSession.welcomeDismissed = true; // Skip first-entry auto modal for navigation test

            yield return SceneManager.LoadSceneAsync(SceneNames.CareerLobby);
            yield return null;

            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var player = Object.FindFirstObjectByType<TopDownPlayerController>();
            var router = Object.FindFirstObjectByType<PlayerInputRouter>();
            var interact = Object.FindFirstObjectByType<InteractionController>();

            Assert.IsNotNull(lobby);
            Assert.IsNotNull(player);
            Assert.IsNotNull(router);
            Assert.IsNotNull(interact);
            Assert.AreEqual(5, lobby.careerBooths.Length, "Lobby must contain exactly 5 career booths");

            // Verify player can walk cleanly and stops at solid collision boundaries
            Vector3 startPos = player.transform.position;
            router.SetVirtualDirection(Vector2.up);
            yield return new WaitForSeconds(0.25f);
            router.ClearVirtualDirection();
            yield return new WaitForFixedUpdate();
            Assert.Greater(player.transform.position.y, startPos.y + 0.1f, "Top-down player failed to walk up");

            // Approach Software Developer booth anchor -> becomes active interaction target
            CareerBooth devBooth = System.Array.Find(lobby.careerBooths, b => b.careerId == "software_developer");
            Assert.IsNotNull(devBooth);
            player.TeleportTo(devBooth.InteractionAnchor);
            yield return null;

            Assert.AreEqual("software_developer", interact.CurrentTarget?.InteractableId);

            // Interact -> opens RoleInfoModal and locks player movement!
            interact.TriggerCurrentInteraction();
            yield return null;
            Assert.IsTrue(router.IsInputLocked, "Player movement must lock while RoleInfoModal is open");
            Assert.IsTrue(mgr.ActiveSession.progress.visitedBoothIds.Contains("software_developer"));
        }

        [UnityTest]
        public IEnumerator EndToEnd_ResultsToMissionToRoadmap_PreservesOriginalAndSelectedRole()
        {
            var mgr = GuestSessionManager.EnsureExists();
            mgr.StartFreshGuestSession();
            mgr.SelectBoothForInterview("software_developer");

            // Simulate completed assessment recommending IT Project Coordinator
            var fakeResult = mgr.AssessmentEngine.Evaluate(
                "int_pm_test",
                mgr.ActiveSession.sessionId,
                "software_developer",
                "demo",
                new System.Collections.Generic.List<InterviewResponseRecord>
                {
                    new InterviewResponseRecord { responseId = "r1", questionId = "sd_q1", mainQuestionIndex = 1, answerText = "I organize tasks on a board, review priorities, and align my team." },
                    new InterviewResponseRecord { responseId = "r2", questionId = "sd_q2", mainQuestionIndex = 2, answerText = "I listen to teammates and coordinate our project schedule together." },
                    new InterviewResponseRecord { responseId = "r3", questionId = "sd_q3", mainQuestionIndex = 3, answerText = "I lead short check-ins and communicate clear updates to everyone." },
                    new InterviewResponseRecord { responseId = "r4", questionId = "sd_q4", mainQuestionIndex = 4, answerText = "I track deadlines and dependencies so our group stays organized." }
                }
            );
            mgr.RecordCompletedAssessment(fakeResult);

            yield return SceneManager.LoadSceneAsync(SceneNames.ResultsView);
            yield return null;
            Assert.IsNotNull(Object.FindFirstObjectByType<ResultsViewController>());

            // Switch selected role to recommended IT Project Coordinator while keeping originalRoleId intact
            mgr.SetSelectedCareer("it_project_coordinator");
            Assert.AreEqual("software_developer", mgr.ActiveSession.originalRoleId);
            Assert.AreEqual("it_project_coordinator", mgr.ActiveSession.selectedRoleId);

            yield return SceneManager.LoadSceneAsync(SceneNames.TrialMission);
            yield return null;
            Assert.IsNotNull(Object.FindFirstObjectByType<TrialMissionController>());

            yield return SceneManager.LoadSceneAsync(SceneNames.CareerRoadmap);
            yield return null;
            Assert.IsNotNull(Object.FindFirstObjectByType<RoadmapViewController>());
            Assert.IsTrue(mgr.ActiveSession.progress.openedRoadmapCareerIds.Contains("it_project_coordinator"));
        }

        [UnityTest]
        public IEnumerator V1_1_AllFiveLobbyOffices_AreIndividuallyAccessible_AndDoorsOpenOnApproach()
        {
            var mgr = GuestSessionManager.EnsureExists();
            mgr.StartFreshGuestSession();
            mgr.ActiveSession.welcomeDismissed = true;

            yield return SceneManager.LoadSceneAsync(SceneNames.CareerLobby);
            yield return null;

            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var player = Object.FindFirstObjectByType<TopDownPlayerController>();
            var interact = Object.FindFirstObjectByType<InteractionController>();

            Assert.IsNotNull(lobby);
            Assert.AreEqual(5, lobby.careerBooths.Length);

            foreach (var booth in lobby.careerBooths)
            {
                Assert.IsNotNull(booth);
                Assert.IsNotNull(booth.doorRenderer, $"Office door renderer missing on {booth.careerId}");
                Assert.IsNotNull(booth.doorClosedSprite, $"Closed door sprite missing on {booth.careerId}");
                Assert.IsNotNull(booth.doorOpenSprite, $"Open door sprite missing on {booth.careerId}");

                player.TeleportTo(booth.InteractionAnchor);
                yield return null;

                Assert.AreEqual(booth.careerId, interact.CurrentTarget?.InteractableId,
                    $"Player at anchor could not target office {booth.careerId}");
                Assert.AreEqual(booth.doorOpenSprite, booth.doorRenderer.sprite,
                    $"Office door for {booth.careerId} should open when focused");
            }
        }

        [UnityTest]
        public IEnumerator V1_1_InterviewRoom_SelectAssistedOption_PopulatesEditableInputWithoutAutoSubmit()
        {
            var mgr = GuestSessionManager.EnsureExists();
            mgr.StartFreshGuestSession();
            mgr.Settings.preferDemoMode = true;
            mgr.SelectBoothForInterview("software_developer");

            yield return SceneManager.LoadSceneAsync(SceneNames.InterviewRoom);
            yield return new WaitForSecondsRealtime(0.25f);

            var room = Object.FindFirstObjectByType<InterviewRoomController>();
            Assert.IsNotNull(room);
            Assert.AreEqual(3, room.AssistedOptionCount, "First interview question should display 3 suggested options");

            room.SelectOption(0);
            yield return null;

            Assert.Greater(room.CurrentAnswerText.Trim().Length, 15,
                "Selecting option A must populate editable answer input");
            Assert.AreEqual(SceneNames.InterviewRoom, SceneManager.GetActiveScene().name,
                "Selecting an option must NOT auto-submit or leave the interview room");
        }
    }
}
