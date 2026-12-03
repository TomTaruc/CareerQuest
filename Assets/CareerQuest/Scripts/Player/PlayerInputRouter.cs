using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CareerQuest.Player
{
    /// <summary>
    /// Routes keyboard (Unity Input System) and virtual touch controls cleanly,
    /// locking world movement during modals/interviews and zeroing input on focus loss.
    /// </summary>
    public class PlayerInputRouter : MonoBehaviour
    {
        public bool IsInputLocked { get; private set; }
        public Vector2 MoveInput { get; private set; }

        public event Action OnInteractPressed;
        public event Action OnCancelPressed;

        private Vector2 _virtualMove;
        private bool _virtualInteractQueued;

        public void SetInputLocked(bool locked)
        {
            IsInputLocked = locked;
            if (locked)
            {
                MoveInput = Vector2.zero;
                _virtualMove = Vector2.zero;
                _virtualInteractQueued = false;
            }
        }

        public void SetVirtualDirection(Vector2 dir)
        {
            if (IsInputLocked)
            {
                _virtualMove = Vector2.zero;
                return;
            }
            _virtualMove = dir.sqrMagnitude > 1f ? dir.normalized : dir;
        }

        public void ClearVirtualDirection()
        {
            _virtualMove = Vector2.zero;
        }

        public void TriggerVirtualInteract()
        {
            if (IsInputLocked) return;
            _virtualInteractQueued = true;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                MoveInput = Vector2.zero;
                _virtualMove = Vector2.zero;
                _virtualInteractQueued = false;
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                MoveInput = Vector2.zero;
                _virtualMove = Vector2.zero;
                _virtualInteractQueued = false;
            }
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;

            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                OnCancelPressed?.Invoke();
            }

            if (IsInputLocked)
            {
                MoveInput = Vector2.zero;
                return;
            }

            Vector2 kbMove = Vector2.zero;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) kbMove.x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) kbMove.x += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) kbMove.y -= 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) kbMove.y += 1f;
            }

            Vector2 combined = kbMove.sqrMagnitude > 0.01f ? kbMove : _virtualMove;
            MoveInput = combined.sqrMagnitude > 1f ? combined.normalized : combined;

            bool interactKey = kb != null && (kb.eKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame);
            if (interactKey || _virtualInteractQueued)
            {
                _virtualInteractQueued = false;
                OnInteractPressed?.Invoke();
            }
        }
    }
}
