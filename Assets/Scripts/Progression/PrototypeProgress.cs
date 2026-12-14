using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class PrototypeProgress : MonoBehaviour
{
    public enum Stage { AwaitingRequest, InspectBird, VisitIvo, MeasureLinkage, ReturnToMara, Complete }
    public enum Clue { LinasEarlierRepairs }

    [SerializeField] private Text objectiveLabel;
    [SerializeField] private Inventory inventory;

    private readonly HashSet<Clue> clues = new();

    public Stage CurrentStage { get; private set; }
    public string CurrentObjective => CurrentStage switch
    {
        Stage.AwaitingRequest => "Talk to Mara",
        Stage.InspectBird => "Inspect the bird",
        Stage.VisitIvo => "Visit Ivo's Workshop",
        Stage.MeasureLinkage => "Measure the reference linkage",
        Stage.ReturnToMara => "Return to Mara",
        _ => string.Empty
    };
    public bool HasClue(Clue clue) => clues.Contains(clue);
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

        clues.Add(Clue.LinasEarlierRepairs);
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
        if (objectiveLabel != null) objectiveLabel.text = CurrentObjective;
    }
}
