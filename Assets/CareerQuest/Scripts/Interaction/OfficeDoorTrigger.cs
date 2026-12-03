using System;
using UnityEngine;

namespace CareerQuest.Interaction
{
    public class OfficeDoorTrigger : MonoBehaviour, IInteractable
    {
        public GameObject doorOpenVisual;
        public SpriteRenderer highlightRenderer;
        public event Action OnDoorEntered;

        private bool _entered;

        public string InteractableId => "office_entrance_door";
        public string PromptLabel => "[E] Enter Office";
        public Vector3 InteractionAnchor => transform.position;
        public bool CanInteract => !_entered;

        public void SetHighlighted(bool highlighted)
        {
            if (highlightRenderer != null)
            {
                highlightRenderer.enabled = highlighted && !_entered;
            }
        }

        public void Interact()
        {
            if (_entered) return;
            _entered = true;
            if (doorOpenVisual != null) doorOpenVisual.SetActive(true);
            if (highlightRenderer != null) highlightRenderer.enabled = false;
            OnDoorEntered?.Invoke();
        }
    }
}
