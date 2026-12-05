using System;
using UnityEngine;

namespace CareerQuest.Interaction
{
    /// <summary>
    /// Interactive Career Office in the Top-Down Career Fair Lobby (V1.1 Section 7).
    /// Displays an office door that opens/glows when approached and opens the role
    /// information modal without trapping player collisions.
    /// </summary>
    public class CareerBooth : MonoBehaviour, IInteractable
    {
        public string careerId;
        public string displayName;
        public Transform interactionAnchor;
        public SpriteRenderer highlightBorder;
        public SpriteRenderer doorRenderer;
        public Sprite doorClosedSprite;
        public Sprite doorOpenSprite;
        public GameObject visitedCheckIndicator;

        public event Action<string> OnBoothInteracted;

        public string InteractableId => careerId;
        public string PromptLabel => $"[E] Enter — {displayName}";
        public Vector3 InteractionAnchor => interactionAnchor != null ? interactionAnchor.position : transform.position;
        public bool CanInteract => true;

        public void SetHighlighted(bool highlighted)
        {
            if (highlightBorder != null)
            {
                highlightBorder.enabled = highlighted;
            }
            if (doorRenderer != null)
            {
                Sprite target = highlighted && doorOpenSprite != null ? doorOpenSprite : doorClosedSprite;
                if (target != null) doorRenderer.sprite = target;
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
