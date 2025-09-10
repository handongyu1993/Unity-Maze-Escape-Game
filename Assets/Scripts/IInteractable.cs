using UnityEngine;

namespace CreativeGame
{
    public interface IInteractable
    {
        void Interact(MazeEscape.PlayerController player);
        bool CanInteract(MazeEscape.PlayerController player);
        string GetInteractionText();
    }
}