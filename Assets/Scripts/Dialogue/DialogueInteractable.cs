using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public sealed class DialogueInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string speaker = "Mara";
    [SerializeField, TextArea] private string[] openingLines =
    {
        "This mechanical bird is very dear to me, but its wing no longer moves.",
        "Could you take a look and find out what is wrong?",
        "I've left it here in the shop for you to inspect."
    };
    [SerializeField, TextArea] private string[] reminderLines =
    {
        "The bird is here in the shop whenever you're ready to take a look."
    };
    [SerializeField] private DialogueUI dialogue;
    [SerializeField] private PrototypeProgress progress;

    private string Speaker => string.IsNullOrWhiteSpace(speaker) ? "Mara" : speaker;

    public Transform InteractionTransform => transform;
    public bool IsAvailable => dialogue == null || !dialogue.IsOpen;
    public string Prompt => $"Talk to {Speaker}";

    public void Interact(PlayerInteraction player)
    {
        if (dialogue == null || progress == null)
        {
            Debug.LogError("Mara requires Dialogue UI and Prototype Progress references.", this);
            return;
        }

        bool opening = progress.CurrentStage == PrototypeProgress.Stage.AwaitingRequest;
        if (opening)
            dialogue.Open(Speaker, openingLines, () => progress.TryAcceptRequest(), "Accept request");
        else
            dialogue.Open(Speaker, reminderLines);
    }
}
