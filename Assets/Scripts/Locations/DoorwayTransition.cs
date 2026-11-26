using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public sealed class DoorwayTransition : MonoBehaviour, IInteractable
{
    [SerializeField] private LocationManager locationManager;
    [SerializeField] private LocationId destination;
    [SerializeField] private Transform destinationSpawn;
    [SerializeField] private string destinationName;

    public Transform InteractionTransform => transform;
    public bool IsAvailable => locationManager != null && destinationSpawn != null;
    public string Prompt => $"Enter {destinationName}";

    private void Reset()
    {
        Collider2D trigger = GetComponent<Collider2D>();
        trigger.isTrigger = true;
    }

    public void Interact(PlayerInteraction player)
    {
        locationManager.ActivateLocation(destination, destinationSpawn);
    }
}
