using Repaired.RunState;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class ChapterNotebookUI : MonoBehaviour, INotebookInput
{
    [SerializeField] private ChapterWorld world;
    [SerializeField] private HorizontalMovement movement;
    [SerializeField] private PlayerInteraction interaction;
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Text objective;
    [SerializeField] private Text clues;
    [SerializeField] private Button closeButton;

    private InputAction toggleAction;
    private InputAction closeAction;
    private ChapterRunState observedRun;
    private bool waitForToggleRelease;
    private int lastInputFrame = -1;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        toggleAction = new InputAction("Toggle chapter notebook", InputActionType.Button, "<Keyboard>/n");
        closeAction = new InputAction("Close chapter notebook", InputActionType.Button, "<Keyboard>/escape");
        closeButton.onClick.AddListener(Close);
        panelRoot.SetActive(false);
    }

    private void OnEnable()
    {
        observedRun = world.Run;
        waitForToggleRelease = Keyboard.current?.nKey.isPressed == true;
        toggleAction.Enable();
        closeAction.Enable();
        interaction.Notebook = this;
    }

    private void Update() => ProcessInput();
    void INotebookInput.ProcessNotebookInput() => ProcessInput();

    internal void ProcessInput()
    {
        if (lastInputFrame == Time.frameCount) return;
        lastInputFrame = Time.frameCount;
        if (!world || !world.isActiveAndEnabled || observedRun != world.Run)
        {
            Close();
            observedRun = world ? world.Run : null;
            waitForToggleRelease = true;
            return;
        }

        bool toggle = !waitForToggleRelease && toggleAction.WasPressedThisFrame();
        if (Keyboard.current?.nKey.isPressed != true) waitForToggleRelease = false;
        bool escape = closeAction.WasPressedThisFrame();
        if (observedRun.CurrentMilestone == ChapterRunState.Milestone.Complete)
        {
            Close();
            return;
        }
        if (IsOpen)
        {
            if (toggle || escape) Close();
            return;
        }
        if (!toggle || escape || !interaction.CanOpenNotebook) return;

        objective.text = ObjectiveText(observedRun.CurrentObjective);
        clues.text = ClueText(observedRun);
        IsOpen = true;
        movement.SetInputBlocked(this, true);
        interaction.SetInputBlocked(this, true);
        panelRoot.SetActive(true);
    }

    public static string ClueText(ChapterRunState run) =>
        run != null && run.IsPuzzleComplete(ChapterRunState.Puzzle.GearTest)
            ? "Lina’s earlier repairs\nIvo said Lina had repaired the mechanical bird before."
            : "No clues collected yet.";
    public static string ObjectiveText(ChapterRunState.ObjectiveId id) => id switch
    {
        ChapterRunState.ObjectiveId.TalkToMara => "Talk to Mara",
        ChapterRunState.ObjectiveId.InspectBird => "Inspect the mechanical bird",
        ChapterRunState.ObjectiveId.VisitIvo => "Visit Ivo's workshop",
        ChapterRunState.ObjectiveId.TestGearTrain => "Test the gear train",
        ChapterRunState.ObjectiveId.VisitMaraAtBakery => "Ask Mara at the bakery about the missing part",
        ChapterRunState.ObjectiveId.WaitForGearAssembly => "Wait for the gear assembly",
        ChapterRunState.ObjectiveId.InstallGearAssembly => "Install the gear assembly",
        ChapterRunState.ObjectiveId.VisitElin => "Visit Elin's flower shop",
        ChapterRunState.ObjectiveId.OpenClockLock => "Open Elin's box",
        ChapterRunState.ObjectiveId.ReceiveConnectorsFromElin => "Receive connectors from Elin",
        ChapterRunState.ObjectiveId.RepairCircuit => "Repair the circuit",
        ChapterRunState.ObjectiveId.InstallRepairedBoard => "Install the repaired board",
        ChapterRunState.ObjectiveId.TalkToMaraAboutBox => "Talk to Mara about the box",
        ChapterRunState.ObjectiveId.UnlockLinasBox => "Unlock Lina's box",
        ChapterRunState.ObjectiveId.InstallFinalModule => "Install the final module",
        _ => string.Empty
    };

    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        panelRoot.SetActive(false);
        movement.SetInputBlocked(this, false);
        interaction.SetInputBlocked(this, false);
    }

    private void OnDisable()
    {
        if (interaction != null) interaction.UnregisterNotebook(this);
        toggleAction?.Disable();
        closeAction?.Disable();
        Close();
    }

    private void OnDestroy()
    {
        if (closeButton != null) closeButton.onClick.RemoveListener(Close);
        toggleAction?.Dispose();
        closeAction?.Dispose();
    }
}
