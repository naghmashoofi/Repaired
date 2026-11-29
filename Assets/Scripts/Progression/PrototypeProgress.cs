using UnityEngine;
using UnityEngine.UI;

public sealed class PrototypeProgress : MonoBehaviour
{
    public enum Stage { AwaitingRequest, InspectBird, VisitIvo }

    [SerializeField] private Text objectiveLabel;

    public Stage CurrentStage { get; private set; }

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

    private void SetStage(Stage stage)
    {
        CurrentStage = stage;
        if (objectiveLabel != null)
            objectiveLabel.text = stage switch
            {
                Stage.AwaitingRequest => "Talk to Mara",
                Stage.InspectBird => "Inspect the bird",
                Stage.VisitIvo => "Visit Ivo's Workshop",
                _ => string.Empty
            };
    }
}
