using UnityEngine;

namespace CareerQuest.Interaction
{
    public interface IInteractable
    {
        string InteractableId { get; }
        string PromptLabel { get; }
        Vector3 InteractionAnchor { get; }
        bool CanInteract { get; }
        void SetHighlighted(bool highlighted);
        void Interact();
    }
}
