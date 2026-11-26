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
    private Func<bool> acceptRequest;
    private bool acceptancePending;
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

    public void Open(string speaker, string[] conversation, Func<bool> accept)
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
        acceptRequest = accept;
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
            advanceLabel.text = acceptRequest != null ? "Accept request" : "Finish";
    }

    private void Advance()
    {
        if (!IsOpen) return;
        if (lineIndex < lines.Length - 1)
        {
            lineIndex++;
            ShowLine();
        }
        else if (acceptRequest != null)
        {
            acceptancePending = true;
        }
        else
        {
            Close();
        }
    }

    private void LateUpdate()
    {
        // UI clicks and Esc are processed before this point, so cancellation can clear the request.
        if (!acceptancePending) return;
        acceptancePending = false;
        acceptRequest();
        Close();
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
        acceptancePending = false;
        acceptRequest = null;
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
