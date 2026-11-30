using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Text speakerText;
    [SerializeField] private Text lineText;
    [SerializeField] private Text advanceLabel;
    [SerializeField] private Button advanceButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private HorizontalMovement movement;
    [SerializeField] private PlayerInteraction interaction;
    [SerializeField] private InspectionPanelUI inspection;

    private InputAction closeAction;
    private string[] lines;
    private int lineIndex;
    private Action finishAction;
    private string finishLabel;
    private bool finishPending;
    private int cancelledFrame = -1;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        closeAction = new InputAction("CloseDialogue", InputActionType.Button, "<Keyboard>/escape");
        closeAction.performed += OnEscape;
        if (advanceButton != null) advanceButton.onClick.AddListener(Advance);
        if (closeButton != null) closeButton.onClick.AddListener(Cancel);
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    private void OnEnable() => closeAction.Enable();

    public void Open(string speaker, string[] conversation, Action onFinish = null, string finalLabel = "Finish")
    {
        if (!isActiveAndEnabled || IsOpen || cancelledFrame == Time.frameCount ||
            (inspection != null && inspection.IsOpen)) return;

        if (panelRoot == null || speakerText == null || lineText == null || advanceLabel == null ||
            advanceButton == null || closeButton == null || movement == null || interaction == null ||
            inspection == null || conversation == null || conversation.Length == 0 ||
            Array.Exists(conversation, string.IsNullOrWhiteSpace))
        {
            Debug.LogError("Dialogue requires valid lines and all panel and control references.", this);
            return;
        }

        lines = (string[])conversation.Clone();
        lineIndex = 0;
        finishAction = onFinish;
        finishLabel = finalLabel;
        speakerText.text = speaker;
        ShowLine();
        IsOpen = true;
        movement.SetInputBlocked(this, true);
        interaction.SetInputBlocked(this, true);
        panelRoot.SetActive(true);
    }

    private void ShowLine()
    {
        lineText.text = lines[lineIndex];
        if (lineIndex < lines.Length - 1)
            advanceLabel.text = "Continue";
        else
            advanceLabel.text = finishLabel;
    }

    private void Advance()
    {
        if (!IsOpen) return;
        if (lineIndex < lines.Length - 1)
        {
            lineIndex++;
            ShowLine();
        }
        else if (finishAction != null)
        {
            finishPending = true;
        }
        else
        {
            Close();
        }
    }

    private void LateUpdate()
    {
        // Let Close and Esc clear a pending final action before committing it.
        if (!finishPending) return;
        Action action = finishAction;
        Close();
        action();
    }

    private void OnEscape(InputAction.CallbackContext context) => Cancel();

    private void Cancel()
    {
        if (!IsOpen) return;
        cancelledFrame = Time.frameCount;
        Close();
    }

    private void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        finishPending = false;
        finishAction = null;
        lines = null;
        if (panelRoot != null) panelRoot.SetActive(false);
        if (movement != null) movement.SetInputBlocked(this, false);
        if (interaction != null) interaction.SetInputBlocked(this, false);
    }

    private void OnDisable()
    {
        closeAction?.Disable();
        Close();
    }

    private void OnDestroy()
    {
        if (advanceButton != null) advanceButton.onClick.RemoveListener(Advance);
        if (closeButton != null) closeButton.onClick.RemoveListener(Cancel);
        closeAction?.Dispose();
    }
}
