using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class InspectionPanelUI : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Text titleText;
    [SerializeField] private Text observationText;
    [SerializeField] private Button closeButton;
    [SerializeField] private HorizontalMovement movement;
    [SerializeField] private PlayerInteraction interaction;
    private InputAction closeAction;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        closeAction = new InputAction("CloseInspection", InputActionType.Button, "<Keyboard>/escape");
        closeAction.performed += OnClosePerformed;
        closeButton.onClick.AddListener(Close);
        panelRoot.SetActive(false);
    }

    private void OnEnable() => closeAction.Enable();

    private void OnClosePerformed(InputAction.CallbackContext context)
    {
        if (IsOpen) Close();
    }

    public void Open(string title, string observation)
    {
        if (IsOpen || !isActiveAndEnabled) return;
        titleText.text = string.IsNullOrWhiteSpace(title) ? "Object" : title;
        observationText.text = string.IsNullOrWhiteSpace(observation)
            ? "There is nothing more to observe here yet." : observation;
        IsOpen = true;
        movement.SetInputBlocked(this, true);
        interaction.SetInputBlocked(this, true);
        panelRoot.SetActive(true);
    }

    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        panelRoot.SetActive(false);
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
        if (closeButton != null) closeButton.onClick.RemoveListener(Close);
        closeAction?.Dispose();
    }
}
