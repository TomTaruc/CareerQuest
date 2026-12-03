using System.Collections;
using CareerQuest.Core;
using CareerQuest.Interaction;
using CareerQuest.Player;
using UnityEngine;

namespace CareerQuest.UI
{
    /// <summary>
    /// Controls Scene A — Side-View Office Entrance (CareerQuest HQ).
    /// Supports walking horizontally toward the doors, pressing E or clicking Enter Office,
    /// playing a short door-open animation, and transitioning into the Top-Down Career Lobby.
    /// </summary>
    public class OfficeEntranceController : MonoBehaviour
    {
        public PlayerInputRouter inputRouter;
        public SideViewPlayerController playerController;
        public InteractionController interactionController;
        public OfficeDoorTrigger doorTrigger;
        public GameObject letsGoBubble;

        private PersistentHudController _hud;
        private bool _entering;

        private void Start()
        {
            var mgr = GuestSessionManager.EnsureExists();
            mgr.Audio?.PlayLobbyMusic();

            if (interactionController != null && doorTrigger != null)
            {
                interactionController.Register(doorTrigger);
                interactionController.OnTargetChanged += HandleTargetChanged;
                doorTrigger.OnDoorEntered += HandleDoorEntered;
            }

            if (inputRouter != null)
            {
                inputRouter.SetInputLocked(false);
            }

            var hudGo = new GameObject("EntranceHUD");
            _hud = hudGo.AddComponent<PersistentHudController>();
            _hud.BuildHud(
                SceneNames.OfficeEntrance,
                inputRouter: inputRouter,
                showTouchPad: true,
                includeQuickBooths: false,
                onActionButtonClicked: () =>
                {
                    if (doorTrigger != null && doorTrigger.CanInteract)
                    {
                        doorTrigger.Interact();
                    }
                }
            );
        }

        private void OnDestroy()
        {
            if (interactionController != null)
            {
                interactionController.OnTargetChanged -= HandleTargetChanged;
            }
            if (doorTrigger != null)
            {
                doorTrigger.OnDoorEntered -= HandleDoorEntered;
            }
        }

        private void Update()
        {
            // Hide the playful "LET'S GO!" intro bubble once the player starts walking right
            if (letsGoBubble != null && letsGoBubble.activeSelf && playerController != null)
            {
                if (playerController.transform.position.x > -3.5f)
                {
                    letsGoBubble.SetActive(false);
                }
            }
        }

        private void HandleTargetChanged(IInteractable target)
        {
            if (_hud == null || _entering) return;
            if (target != null)
            {
                _hud.SetActionPrompt(true, "[E] Enter Office");
            }
            else
            {
                _hud.SetActionPrompt(false);
            }
        }

        private void HandleDoorEntered()
        {
            if (_entering) return;
            _entering = true;
            inputRouter?.SetInputLocked(true);
            _hud?.SetActionPrompt(false);

            var mgr = GuestSessionManager.Instance;
            if (mgr != null)
            {
                mgr.ActiveSession.hasEnteredOffice = true;
                mgr.AutoSaveIfOptedIn();
                mgr.Audio?.PlaySfx("sfx_door_open", 0.9f);
            }

            StartCoroutine(EnterOfficeRoutine());
        }

        private IEnumerator EnterOfficeRoutine()
        {
            bool reduced = GuestSessionManager.Instance?.Settings?.reducedMotion ?? false;
            yield return new WaitForSeconds(reduced ? 0.08f : 0.32f);
            GuestSessionManager.Instance?.NavigateTo(SceneNames.CareerLobby);
        }
    }
}
