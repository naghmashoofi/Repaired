using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class NotebookUI : MonoBehaviour, INotebookInput
{
    [SerializeField] private PrototypeProgress progress;
    [SerializeField] private HorizontalMovement movement;
    [SerializeField] private PlayerInteraction interaction;
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Text objective;
    [SerializeField] private Text clues;
    [SerializeField] private Button closeButton;

    private InputAction toggleAction;
    private InputAction closeAction;
    private bool waitForToggleRelease;
    private bool isOpen;
    private int lastInputFrame = -1;

    private void Awake()
    {
        toggleAction = new InputAction("Toggle notebook", InputActionType.Button, "<Keyboard>/n");
        closeAction = new InputAction("Close notebook", InputActionType.Button, "<Keyboard>/escape");
        closeButton.onClick.AddListener(Close);
        panelRoot.SetActive(false);
    }

    private void OnEnable()
    {
        waitForToggleRelease = Keyboard.current?.nKey.isPressed == true;
        toggleAction.Enable();
        closeAction.Enable();
        interaction.Notebook = this;
    }

    private void Update() => ProcessInput();

    void INotebookInput.ProcessNotebookInput() => ProcessInput();

    internal void ProcessInput()
    {
        // Either Update can reach this first. Handle a press only once per frame.
        if (lastInputFrame == Time.frameCount) return;
        lastInputFrame = Time.frameCount;
        bool toggle = !waitForToggleRelease && toggleAction.WasPressedThisFrame();
        if (Keyboard.current?.nKey.isPressed != true) waitForToggleRelease = false;
        bool escape = closeAction.WasPressedThisFrame();

        if (isOpen)
        {
            if (toggle || escape) Close();
            return;
        }

        if (!toggle || escape || !interaction.CanOpenNotebook) return;
        objective.text = progress.CurrentObjective;
        clues.text = progress.HasClue(PrototypeProgress.Clue.LinasEarlierRepairs)
            ? "Lina’s earlier repairs\nIvo said Lina had repaired the mechanical bird before."
            : "No clues collected yet.";
        isOpen = true;
        movement.SetInputBlocked(this, true);
        interaction.SetInputBlocked(this, true);
        panelRoot.SetActive(true);
    }

    private void Close()
    {
        if (!isOpen) return;
        isOpen = false;
        panelRoot.SetActive(false);
        movement.SetInputBlocked(this, false);
        interaction.SetInputBlocked(this, false);
    }

    private void OnDisable()
    {
        if (interaction != null) interaction.Notebook = null;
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
