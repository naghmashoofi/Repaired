using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public sealed class InspectableObject : MonoBehaviour, IInteractable
{
    [SerializeField] private InspectionPanelUI panel;
    [SerializeField] private string displayTitle = "Mechanical Bird";
    [SerializeField, TextArea(3, 6)] private string observation;
    [SerializeField] private BirdDiagnosisUI birdDiagnosis;

    public Transform InteractionTransform => transform;
    public bool IsAvailable => panel != null && !panel.IsOpen;
    public string Prompt => $"Inspect {Title}";
    private string Title => string.IsNullOrWhiteSpace(displayTitle) ? "Object" : displayTitle;

    public void Interact(PlayerInteraction player)
    {
        if (!IsAvailable) return;
        if (birdDiagnosis != null) birdDiagnosis.OpenForBird(panel, Title, observation);
        else panel.Open(Title, observation);
    }

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }
}
