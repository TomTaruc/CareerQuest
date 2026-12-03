using CareerQuest.Core;
using CareerQuest.Interaction;
using CareerQuest.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace CareerQuest.UI
{
    /// <summary>
    /// Controls Scene B — Top-Down Career Fair Lobby (highest visual & gameplay priority).
    /// Wires all 5 career booths, the central Welcome Desk, direct tap/click booth interaction,
    /// quick-booth accessibility menu, visited indicators, and smooth modal input locking.
    /// </summary>
    public class LobbySceneController : MonoBehaviour
    {
        public PlayerInputRouter inputRouter;
        public TopDownPlayerController playerController;
        public InteractionController interactionController;
        public WelcomeDeskInteractable welcomeDesk;
        public CareerBooth[] careerBooths;
        public Transform defaultSpawnPoint;

        private PersistentHudController _hud;
        private bool _modalOpen;

        private void Start()
        {
            var mgr = GuestSessionManager.EnsureExists();
            mgr.ActiveSession.hasEnteredOffice = true;
            mgr.Audio?.PlayLobbyMusic();

            if (defaultSpawnPoint != null && playerController != null)
            {
                playerController.TeleportTo(defaultSpawnPoint.position);
            }

            if (interactionController != null)
            {
                if (welcomeDesk != null)
                {
                    interactionController.Register(welcomeDesk);
                    welcomeDesk.OnWelcomeDeskInteracted += OpenWelcomeGuide;
                }

                if (careerBooths != null)
                {
                    foreach (var booth in careerBooths)
                    {
                        if (booth == null) continue;
                        interactionController.Register(booth);
                        booth.OnBoothInteracted += OpenBoothRoleInfo;
                    }
                }
                interactionController.OnTargetChanged += HandleTargetChanged;
            }

            var hudGo = new GameObject("LobbyHUD");
            _hud = hudGo.AddComponent<PersistentHudController>();
            _hud.BuildHud(
                SceneNames.CareerLobby,
                inputRouter: inputRouter,
                showTouchPad: true,
                includeQuickBooths: true,
                onQuickBoothSelected: HandleQuickBoothSelected,
                onActionButtonClicked: () => interactionController?.TriggerCurrentInteraction()
            );

            RefreshBoothVisitedMarkers();
            inputRouter?.SetInputLocked(false);

            // Show helpful welcome guide once on first lobby arrival (dismissible & re-openable at desk)
            if (!mgr.ActiveSession.welcomeDismissed)
            {
                OpenWelcomeGuide();
            }
        }

        private void OnDestroy()
        {
            if (interactionController != null)
            {
                interactionController.OnTargetChanged -= HandleTargetChanged;
            }
            if (welcomeDesk != null)
            {
                welcomeDesk.OnWelcomeDeskInteracted -= OpenWelcomeGuide;
            }
            if (careerBooths != null)
            {
                foreach (var booth in careerBooths)
                {
                    if (booth != null) booth.OnBoothInteracted -= OpenBoothRoleInfo;
                }
            }
        }

        private void Update()
        {
            // Direct tap / click on a career booth or welcome desk (mobile & accessibility support)
            if (_modalOpen || (inputRouter != null && inputRouter.IsInputLocked)) return;

            var pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            Camera cam = Camera.main;
            if (cam == null) return;

            Vector2 screenPos = pointer.position.ReadValue();
            Vector3 world = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -cam.transform.position.z));
            Collider2D hit = Physics2D.OverlapPoint(world);
            if (hit == null) return;

            var booth = hit.GetComponentInParent<CareerBooth>();
            if (booth != null)
            {
                booth.Interact();
                return;
            }

            var desk = hit.GetComponentInParent<WelcomeDeskInteractable>();
            if (desk != null)
            {
                desk.Interact();
            }
        }

        private void HandleTargetChanged(IInteractable target)
        {
            if (_hud == null || _modalOpen) return;
            if (target != null)
            {
                _hud.SetActionPrompt(true, target.PromptLabel);
            }
            else
            {
                _hud.SetActionPrompt(false);
            }
        }

        private void HandleQuickBoothSelected(string targetId)
        {
            if (targetId == "welcome_desk")
            {
                OpenWelcomeGuide();
            }
            else
            {
                OpenBoothRoleInfo(targetId);
            }
        }

        public void OpenWelcomeGuide()
        {
            if (_modalOpen || _hud == null) return;
            _modalOpen = true;
            _hud.SetActionPrompt(false);
            _hud.NotifyModalOpened();
            GuestSessionManager.Instance?.Audio?.PlaySfx("sfx_dialogue_blip", 0.7f);

            CareerQuestModals.ShowWelcomeDeskModal(_hud.Canvas.transform, () =>
            {
                _modalOpen = false;
                _hud.NotifyModalClosed();
            });
        }

        public void OpenBoothRoleInfo(string careerId)
        {
            if (_modalOpen || _hud == null) return;
            var mgr = GuestSessionManager.Instance;
            CareerRole role = mgr?.Content.GetCareer(careerId);
            if (role == null) return;

            // Visiting booth awards first-visit Exploration XP (deduplicated)
            mgr.Progression.RecordBoothVisit(mgr.ActiveSession.progress, careerId);
            mgr.AutoSaveIfOptedIn();
            RefreshBoothVisitedMarkers();

            _modalOpen = true;
            _hud.SetActionPrompt(false);
            _hud.NotifyModalOpened();
            mgr.Audio?.PlaySfx("sfx_dialogue_blip", 0.75f);

            CareerQuestModals.ShowRoleInfoModal(
                _hud.Canvas.transform,
                role,
                onApplyForInterview: () =>
                {
                    _modalOpen = false;
                    _hud.NotifyModalClosed();
                    mgr.SelectBoothForInterview(careerId);
                    mgr.NavigateTo(SceneNames.InterviewRoom);
                },
                onOpenRoadmapDirect: () =>
                {
                    _modalOpen = false;
                    _hud.NotifyModalClosed();
                    mgr.SetSelectedCareer(careerId);
                    mgr.NavigateTo(SceneNames.CareerRoadmap);
                },
                onClose: () =>
                {
                    _modalOpen = false;
                    _hud.NotifyModalClosed();
                }
            );
        }

        private void RefreshBoothVisitedMarkers()
        {
            var mgr = GuestSessionManager.Instance;
            if (mgr == null || careerBooths == null) return;
            var visited = mgr.ActiveSession.progress.visitedBoothIds;
            foreach (var booth in careerBooths)
            {
                if (booth != null)
                {
                    booth.SetVisited(visited.Contains(booth.careerId));
                }
            }
        }
    }
}
