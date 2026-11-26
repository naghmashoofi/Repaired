using UnityEngine;
using UnityEngine.UI;

public sealed class PrototypeProgress : MonoBehaviour
{
    public enum Stage { AwaitingRequest, InspectBird }

    [SerializeField] private Text objectiveLabel;

    public Stage CurrentStage { get; private set; }

    private void Awake() => SetStage(Stage.AwaitingRequest);

    public bool TryAcceptRequest()
    {
        if (CurrentStage != Stage.AwaitingRequest) return false;
        SetStage(Stage.InspectBird);
        return true;
    }

    private void SetStage(Stage stage)
    {
        CurrentStage = stage;
        if (objectiveLabel != null)
            objectiveLabel.text = stage == Stage.AwaitingRequest ? "Talk to Mara" : "Inspect the bird";
    }
}
