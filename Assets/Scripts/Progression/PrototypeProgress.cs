using UnityEngine;
using UnityEngine.UI;

public sealed class PrototypeProgress : MonoBehaviour
{
    public enum Stage { AwaitingRequest, InspectBird, VisitIvo, MeasureLinkage, ReturnToMara, Complete }

    [SerializeField] private Text objectiveLabel;
    [SerializeField] private Inventory inventory;

    public Stage CurrentStage { get; private set; }
    public bool CanReportBack => CurrentStage == Stage.ReturnToMara &&
        inventory != null && inventory.Contains(Inventory.Item.ReplacementLinkage);

    private void Awake() => SetStage(Stage.AwaitingRequest);

    public bool TryAcceptRequest()
    {
        if (CurrentStage != Stage.AwaitingRequest) return false;
        SetStage(Stage.InspectBird);
        return true;
    }

    public bool TryCompleteBirdDiagnosis()
    {
        if (CurrentStage != Stage.InspectBird) return false;
        SetStage(Stage.VisitIvo);
        return true;
    }

    public void EnableMeasurement()
    {
        if (CurrentStage == Stage.VisitIvo) SetStage(Stage.MeasureLinkage);
    }

    internal bool TryAwardReplacementLinkage()
    {
        if (CurrentStage != Stage.MeasureLinkage) return false;
        if (inventory == null || !inventory.TryAdd(Inventory.Item.ReplacementLinkage))
        {
            Debug.LogError("Measurement requires a configured inventory without a replacement linkage.", this);
            return false;
        }

        SetStage(Stage.ReturnToMara);
        inventory.RefreshReadout();
        return true;
    }

    internal bool TryReportBack()
    {
        if (!CanReportBack) return false;
        SetStage(Stage.Complete);
        return true;
    }

    private void SetStage(Stage stage)
    {
        CurrentStage = stage;
        if (objectiveLabel != null)
            objectiveLabel.text = stage switch
            {
                Stage.AwaitingRequest => "Talk to Mara",
                Stage.InspectBird => "Inspect the bird",
                Stage.VisitIvo => "Visit Ivo's Workshop",
                Stage.MeasureLinkage => "Measure the reference linkage",
                Stage.ReturnToMara => "Return to Mara",
                _ => string.Empty
            };
    }
}
