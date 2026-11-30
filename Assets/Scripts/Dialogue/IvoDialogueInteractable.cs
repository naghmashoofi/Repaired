using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public sealed class IvoDialogueInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private DialogueUI dialogue;
    [SerializeField] private PrototypeProgress progress;
    [SerializeField] private LinkageMeasurementUI measurement;

    private static readonly string[] BeforeRequest =
    {
        "I need a measurement to match a linkage. Talk to Mara at the repair shop first."
    };

    private static readonly string[] BeforeDiagnosis =
    {
        "I need a measurement to match a linkage. Check the bird first so we know which part to measure."
    };

    private static readonly string[] Introduction =
    {
        "A bent wing linkage? I have a reference linkage you can measure.",
        "Finish this conversation, then interact with me again to open the reference. Read where its far end meets the ruler."
    };

    private static readonly string[] AfterMeasurement =
    {
        "You've got the replacement linkage. Take it back to Mara."
    };

    public Transform InteractionTransform => transform;
    public bool IsAvailable => dialogue != null && progress != null && measurement != null &&
        !dialogue.IsOpen && !measurement.IsOpen;

    public string Prompt => progress != null && progress.CurrentStage == PrototypeProgress.Stage.MeasureLinkage
        ? "Measure linkage"
        : "Talk to Ivo";

    public void Interact(PlayerInteraction player)
    {
        if (!IsAvailable) return;

        switch (progress.CurrentStage)
        {
            case PrototypeProgress.Stage.AwaitingRequest:
                dialogue.Open("Ivo", BeforeRequest);
                break;
            case PrototypeProgress.Stage.InspectBird:
                dialogue.Open("Ivo", BeforeDiagnosis);
                break;
            case PrototypeProgress.Stage.VisitIvo:
                dialogue.Open("Ivo", Introduction, progress.EnableMeasurement);
                break;
            case PrototypeProgress.Stage.MeasureLinkage:
                measurement.Open();
                break;
            case PrototypeProgress.Stage.ReturnToMara:
                dialogue.Open("Ivo", AfterMeasurement, measurement.Open, "View measurement");
                break;
        }
    }
}
