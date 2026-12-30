using UnityEngine;
using Place = ChapterWorld.Place;

public sealed class ChapterDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private ChapterWorld world;
    [SerializeField] private Place from;
    [SerializeField] private Place to;
    [SerializeField] private Transform spawn;
    [SerializeField] private string prompt;

    public Transform InteractionTransform => transform;
    public bool IsAvailable => isActiveAndEnabled && world && world.CanTravel(from, to, spawn);
    public string Prompt => prompt;
    public void Interact(PlayerInteraction player)
    {
        if (IsAvailable) world.Travel(from, to, spawn, player);
    }
}
