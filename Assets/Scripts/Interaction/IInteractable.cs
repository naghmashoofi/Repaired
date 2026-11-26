using UnityEngine;

public interface IInteractable
{
    Transform InteractionTransform { get; }
    bool IsAvailable { get; }
    string Prompt { get; }
    void Interact(PlayerInteraction player);
}
