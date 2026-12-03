using System;
using System.Collections.Generic;
using CareerQuest.Player;
using UnityEngine;

namespace CareerQuest.Interaction
{
    /// <summary>
    /// Detects nearby interactables and consistently selects the nearest eligible target.
    /// </summary>
    public class InteractionController : MonoBehaviour
    {
        public PlayerInputRouter inputRouter;
        public float interactionRadius = 1.65f;

        public IInteractable CurrentTarget { get; private set; }
        public event Action<IInteractable> OnTargetChanged;

        private readonly List<IInteractable> _registered = new List<IInteractable>();

        public void Register(IInteractable item)
        {
            if (item != null && !_registered.Contains(item))
            {
                _registered.Add(item);
            }
        }

        public void Unregister(IInteractable item)
        {
            if (item == null) return;
            _registered.Remove(item);
            if (CurrentTarget == item)
            {
                CurrentTarget.SetHighlighted(false);
                CurrentTarget = null;
                OnTargetChanged?.Invoke(null);
            }
        }

        private void OnEnable()
        {
            if (inputRouter != null)
            {
                inputRouter.OnInteractPressed += HandleInteract;
            }
        }

        private void OnDisable()
        {
            if (inputRouter != null)
            {
                inputRouter.OnInteractPressed -= HandleInteract;
            }
        }

        public void TriggerCurrentInteraction()
        {
            HandleInteract();
        }

        private void HandleInteract()
        {
            if (inputRouter != null && inputRouter.IsInputLocked) return;
            if (CurrentTarget != null && CurrentTarget.CanInteract)
            {
                CurrentTarget.Interact();
            }
        }

        private void Update()
        {
            if (inputRouter != null && inputRouter.IsInputLocked)
            {
                SetTarget(null);
                return;
            }

            IInteractable nearest = null;
            float bestDistSq = interactionRadius * interactionRadius;
            Vector3 myPos = transform.position;

            for (int i = 0; i < _registered.Count; i++)
            {
                var candidate = _registered[i];
                if (candidate == null || !candidate.CanInteract) continue;

                float distSq = ((Vector2)(candidate.InteractionAnchor - myPos)).sqrMagnitude;
                if (distSq <= bestDistSq)
                {
                    bestDistSq = distSq;
                    nearest = candidate;
                }
            }

            SetTarget(nearest);
        }

        private void SetTarget(IInteractable next)
        {
            if (CurrentTarget == next) return;
            CurrentTarget?.SetHighlighted(false);
            CurrentTarget = next;
            CurrentTarget?.SetHighlighted(true);
            OnTargetChanged?.Invoke(CurrentTarget);
        }
    }
}
