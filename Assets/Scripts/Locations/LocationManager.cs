using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class LocationManager : MonoBehaviour
{
    [Serializable]
    private sealed class LocationDefinition
    {
        public LocationId id;
        public string displayName;
        public GameObject root;
    }

    [SerializeField] private LocationDefinition[] locations;
    [SerializeField] private LocationId initialLocation = LocationId.RepairShop;
    [SerializeField] private Transform initialSpawn;
    [SerializeField] private Transform player;
    [SerializeField] private Text locationLabel;

    public LocationId CurrentLocation { get; private set; }

    private void Start()
    {
        ActivateLocation(initialLocation, initialSpawn);
    }

    public void ActivateLocation(LocationId destination, Transform destinationSpawn)
    {
        LocationDefinition selected = null;

        foreach (LocationDefinition location in locations)
        {
            bool isDestination = location.id == destination;
            if (location.root != null)
            {
                location.root.SetActive(isDestination);
            }

            if (isDestination)
            {
                selected = location;
            }
        }

        if (selected == null)
        {
            Debug.LogError($"Location {destination} is not configured.", this);
            return;
        }

        CurrentLocation = destination;

        if (player != null && destinationSpawn != null)
        {
            player.position = destinationSpawn.position;

            if (player.TryGetComponent(out Rigidbody2D body))
            {
                body.linearVelocity = Vector2.zero;
            }
        }

        if (locationLabel != null)
        {
            locationLabel.text = selected.displayName;
        }
    }
}
