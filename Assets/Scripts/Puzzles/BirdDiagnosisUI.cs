using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class BirdDiagnosisUI : MonoBehaviour
{
    private enum Area { Casing, Spring, WingLinkage }

    private static readonly string[] AreaNames = { "Casing", "Spring", "Wing linkage" };
    private static readonly string[] Observations =
    {
        "The casing has no visible crack or obstruction.",
        "The spring returns normally when tested.",
        "The linkage rod is bent. The wing stops before it can complete its motion."
    };
    private const string NextStep = "Visit Ivo's Workshop to measure a reference linkage.";

    [SerializeField] private PrototypeProgress progress;
    [SerializeField] private HorizontalMovement movement;
    [SerializeField] private PlayerInteraction interaction;
    [SerializeField] private InspectionPanelUI inspection;
    [SerializeField] private DialogueUI dialogue;
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private GameObject choicesRoot;
    [SerializeField] private Text clue;
    [SerializeField] private Text feedback;
    [SerializeField] private Button[] examineButtons;
    [SerializeField] private Text[] examineLabels;
    [SerializeField] private Button[] faultButtons;
    [SerializeField] private Text[] faultLabels;
    [SerializeField] private Button submitButton;
    [SerializeField] private Button closeButton;

    private readonly bool[] examined = new bool[AreaNames.Length];
    private Area? selectedFault;
    private InputAction closeAction;
    private Button[] boundExamineButtons;
    private Button[] boundFaultButtons;
    private Button boundSubmit;
    private Button boundClose;
    private readonly UnityAction[] examineActions = new UnityAction[AreaNames.Length];
    private readonly UnityAction[] faultActions = new UnityAction[AreaNames.Length];

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        closeAction = new InputAction("CloseBirdDiagnosis", InputActionType.Button, "<Keyboard>/escape");
        closeAction.performed += OnEscape;
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    private void BindControls()
    {
        if (boundSubmit != null) return;
        boundExamineButtons = (Button[])examineButtons.Clone();
        boundFaultButtons = (Button[])faultButtons.Clone();
        boundSubmit = submitButton;
        boundClose = closeButton;
        for (int index = 0; index < AreaNames.Length; index++)
        {
            Area area = (Area)index;
            examineActions[index] = () => Examine(area);
            faultActions[index] = () => SelectFault(area);
            boundExamineButtons[index].onClick.AddListener(examineActions[index]);
            boundFaultButtons[index].onClick.AddListener(faultActions[index]);
        }
        boundSubmit.onClick.AddListener(Submit);
        boundClose.onClick.AddListener(Close);
    }

    private void OnEnable() => closeAction.Enable();

    public void OpenForBird(InspectionPanelUI observationPanel, string title, string observation)
    {
        if (!isActiveAndEnabled || IsOpen || (dialogue != null && dialogue.IsOpen) ||
            (inspection != null && inspection.IsOpen)) return;

        if (!HasRequiredReferences() || observationPanel == null)
        {
            Debug.LogError("Bird diagnosis requires its panel, controls and Prototype references.", this);
            return;
        }

        if (progress.CurrentStage == PrototypeProgress.Stage.AwaitingRequest)
        {
            observationPanel.Open(title, observation + "\n\nTalk to Mara before beginning the diagnosis.");
            return;
        }

        BindControls();
        feedback.text = string.Empty;
        if (progress.CurrentStage == PrototypeProgress.Stage.InspectBird)
        {
            choicesRoot.SetActive(true);
            clue.text = "Examine the bird, then choose the faulty part.";
            RefreshChoices();
        }
        else
        {
            choicesRoot.SetActive(false);
            clue.text = "Diagnosed: the wing linkage is bent. " + (progress.CurrentStage switch
            {
                PrototypeProgress.Stage.MeasureLinkage => "Measure the reference linkage with Ivo.",
                PrototypeProgress.Stage.ReturnToMara => "Return to Mara with the replacement linkage.",
                _ => NextStep
            });
        }

        IsOpen = true;
        movement.SetInputBlocked(this, true);
        interaction.SetInputBlocked(this, true);
        panelRoot.SetActive(true);
    }

    private bool HasRequiredReferences() =>
        progress != null && movement != null && interaction != null && inspection != null &&
        dialogue != null && panelRoot != null && choicesRoot != null && clue != null && feedback != null &&
        submitButton != null && closeButton != null &&
        HasAreaReferences(examineButtons) && HasAreaReferences(examineLabels) &&
        HasAreaReferences(faultButtons) && HasAreaReferences(faultLabels);

    private static bool HasAreaReferences<T>(T[] references) where T : UnityEngine.Object =>
        references != null && references.Length == AreaNames.Length && Array.TrueForAll(references, item => item != null);

    private bool CanEdit => IsOpen && progress.CurrentStage == PrototypeProgress.Stage.InspectBird;

    private void Examine(Area area)
    {
        if (!CanEdit) return;
        examined[(int)area] = true;
        clue.text = Observations[(int)area];
        feedback.text = string.Empty;
        RefreshChoices();
    }

    private void SelectFault(Area area)
    {
        if (!CanEdit || selectedFault == area) return;
        selectedFault = area;
        feedback.text = string.Empty;
        RefreshChoices();
    }

    private void RefreshChoices()
    {
        for (int index = 0; index < AreaNames.Length; index++)
        {
            examineLabels[index].text = examined[index] ? AreaNames[index] + " (Examined)" : "Examine " + AreaNames[index];
            faultLabels[index].text = selectedFault == (Area)index ? AreaNames[index] + " (Selected)" : AreaNames[index];
        }
        submitButton.interactable = selectedFault.HasValue;
    }

    private void Submit()
    {
        if (!CanEdit || !selectedFault.HasValue) return;
        if (!Array.TrueForAll(examined, area => area))
        {
            feedback.text = "Examine all three areas before submitting.";
            return;
        }

        switch (selectedFault.Value)
        {
            case Area.Casing:
                feedback.text = "Incorrect: The casing is intact and clear. Compare how the moving parts behave.";
                break;
            case Area.Spring:
                feedback.text = "Incorrect: The spring returns normally. Compare that with where the wing stops.";
                break;
            case Area.WingLinkage:
                if (!progress.TryCompleteBirdDiagnosis()) return;
                choicesRoot.SetActive(false);
                submitButton.interactable = false;
                clue.text = "Diagnosis confirmed: The bent linkage stops the wing from moving. " + NextStep;
                feedback.text = string.Empty;
                break;
        }
    }

    private void OnEscape(InputAction.CallbackContext context) => Close();

    private void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        selectedFault = null;
        if (clue != null) clue.text = string.Empty;
        if (feedback != null) feedback.text = string.Empty;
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
        closeAction?.Dispose();
        if (boundExamineButtons == null) return;
        for (int index = 0; index < AreaNames.Length; index++)
        {
            if (boundExamineButtons[index] != null)
                boundExamineButtons[index].onClick.RemoveListener(examineActions[index]);
            if (boundFaultButtons[index] != null)
                boundFaultButtons[index].onClick.RemoveListener(faultActions[index]);
        }
        if (boundSubmit != null) boundSubmit.onClick.RemoveListener(Submit);
        if (boundClose != null) boundClose.onClick.RemoveListener(Close);
    }
}
