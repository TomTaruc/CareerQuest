using System;
using UnityEngine;

namespace CareerQuest.Interaction
{
    public class CareerBooth : MonoBehaviour, IInteractable
    {
        public string careerId;
        public string displayName;
        public Transform interactionAnchor;
        public SpriteRenderer highlightBorder;
        public GameObject visitedCheckIndicator;

        public event Action<string> OnBoothInteracted;

        public string InteractableId => careerId;
        public string PromptLabel => $"[E] Talk — {displayName}";
        public Vector3 InteractionAnchor => interactionAnchor != null ? interactionAnchor.position : transform.position;
        public bool CanInteract => true;

        public void SetHighlighted(bool highlighted)
        {
            if (highlightBorder != null)
            {
                highlightBorder.enabled = highlighted;
            }
        }

        public void SetVisited(bool visited)
        {
            if (visitedCheckIndicator != null)
            {
                visitedCheckIndicator.SetActive(visited);
            }
        }

        public void Interact()
        {
            OnBoothInteracted?.Invoke(careerId);
        }
    }
}
