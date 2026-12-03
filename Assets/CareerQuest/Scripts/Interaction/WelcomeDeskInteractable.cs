using System;
using UnityEngine;

namespace CareerQuest.Interaction
{
    public class WelcomeDeskInteractable : MonoBehaviour, IInteractable
    {
        public Transform interactionAnchor;
        public SpriteRenderer highlightBorder;
        public event Action OnWelcomeDeskInteracted;

        public string InteractableId => "welcome_desk";
        public string PromptLabel => "[E] Welcome Desk Guide";
        public Vector3 InteractionAnchor => interactionAnchor != null ? interactionAnchor.position : transform.position;
        public bool CanInteract => true;

        public void SetHighlighted(bool highlighted)
        {
            if (highlightBorder != null)
            {
                highlightBorder.enabled = highlighted;
            }
        }

        public void Interact()
        {
            OnWelcomeDeskInteracted?.Invoke();
        }
    }
}
