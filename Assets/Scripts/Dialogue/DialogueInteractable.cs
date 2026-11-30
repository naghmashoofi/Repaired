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
    [SerializeField] private PrototypeCompletionUI completion;

    private static readonly string[] VisitIvoLines =
        { "A bent linkage. Could Ivo help you find a replacement? Try his workshop across the street." };
    private static readonly string[] MeasureLines =
        { "Ivo has a reference linkage. Take its measurement so he can match the replacement." };
    private static readonly string[] MissingLinkageLines =
        { "I still need the replacement linkage for your report. Check with Ivo at his workshop." };
    private static readonly string[] ReportLines =
    {
        "So the bent linkage is what stopped the wing. I see Ivo found a replacement.",
        "Thank you for checking the bird and bringing back the part. I'm glad we know what's wrong."
    };

    private string Speaker => string.IsNullOrWhiteSpace(speaker) ? "Mara" : speaker;

    public Transform InteractionTransform => transform;
    public bool IsAvailable => (dialogue == null || !dialogue.IsOpen) &&
        (progress == null || progress.CurrentStage != PrototypeProgress.Stage.Complete);
    public string Prompt => $"Talk to {Speaker}";

    public void Interact(PlayerInteraction player)
    {
        if (dialogue == null || progress == null)
        {
            Debug.LogError("Mara requires Dialogue UI and Prototype Progress references.", this);
            return;
        }

        switch (progress.CurrentStage)
        {
            case PrototypeProgress.Stage.AwaitingRequest:
                dialogue.Open(Speaker, openingLines, () => progress.TryAcceptRequest(), "Accept request");
                break;
            case PrototypeProgress.Stage.InspectBird:
                dialogue.Open(Speaker, reminderLines);
                break;
            case PrototypeProgress.Stage.VisitIvo:
                dialogue.Open(Speaker, VisitIvoLines);
                break;
            case PrototypeProgress.Stage.MeasureLinkage:
                dialogue.Open(Speaker, MeasureLines);
                break;
            case PrototypeProgress.Stage.ReturnToMara:
                if (progress.CanReportBack)
                    dialogue.Open(Speaker, ReportLines, ReportBack, "Report back");
                else
                    dialogue.Open(Speaker, MissingLinkageLines);
                break;
        }
    }

    private void ReportBack()
    {
        if (!progress.CanReportBack) return;
        if (completion == null || !completion.CanPresent)
        {
            Debug.LogError("Mara's report requires a configured completion screen.", this);
            return;
        }

        if (progress.TryReportBack())
            completion.Present();
    }
}
