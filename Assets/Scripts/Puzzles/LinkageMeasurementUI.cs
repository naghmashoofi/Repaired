using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class LinkageMeasurementUI : MonoBehaviour
{
    [SerializeField, Range(1, 30)] private int correctAnswer = 12;
    [SerializeField] private PrototypeProgress progress;
    [SerializeField] private HorizontalMovement movement;
    [SerializeField] private PlayerInteraction interaction;
    [SerializeField] private DialogueUI dialogue;
    [SerializeField] private InspectionPanelUI inspection;
    [SerializeField] private BirdDiagnosisUI diagnosis;
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private RectTransform ruler;
    [SerializeField] private Text instruction;
    [SerializeField] private Text feedback;
    [SerializeField] private InputField answer;
    [SerializeField] private GameObject entryControls;
    [SerializeField] private Button submitButton;
    [SerializeField] private Button closeButton;

    private InputAction closeAction;
    private bool submitPending;
    private RectTransform rulerDiagram;
    private int displayedAnswer;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        closeAction = new InputAction("CloseMeasurement", InputActionType.Button, "<Keyboard>/escape");
        closeAction.performed += OnEscape;
        if (submitButton != null) submitButton.onClick.AddListener(QueueSubmit);
        if (closeButton != null) closeButton.onClick.AddListener(Close);
        if (answer != null) answer.onValueChanged.AddListener(ClearFeedback);
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    private void OnEnable() => closeAction.Enable();

    public void Open()
    {
        if (!isActiveAndEnabled || IsOpen) return;
        if (progress == null || movement == null || interaction == null || dialogue == null ||
            inspection == null || diagnosis == null || panelRoot == null || ruler == null ||
            instruction == null || feedback == null || answer == null || entryControls == null ||
            submitButton == null || closeButton == null || correctAnswer < 1 || correctAnswer > 30)
        {
            Debug.LogError("Linkage measurement requires wired controls and a ruler length of 1 to 30 cm.", this);
            return;
        }

        bool solved = progress.CurrentStage == PrototypeProgress.Stage.ReturnToMara;
        if ((!solved && progress.CurrentStage != PrototypeProgress.Stage.MeasureLinkage) ||
            dialogue.IsOpen || inspection.IsOpen || diagnosis.IsOpen) return;

        if (rulerDiagram == null || (!solved && displayedAnswer != correctAnswer))
        {
            if (rulerDiagram != null)
            {
                rulerDiagram.gameObject.SetActive(false);
                Destroy(rulerDiagram.gameObject);
            }
            displayedAnswer = correctAnswer;
            BuildRuler();
        }
        answer.SetTextWithoutNotify(string.Empty);
        feedback.text = string.Empty;
        instruction.text = solved ? $"Measured: {displayedAnswer} cm" :
            "The linkage starts at zero. Read the tick at its far edge.";
        entryControls.SetActive(!solved);
        IsOpen = true;
        movement.SetInputBlocked(this, true);
        interaction.SetInputBlocked(this, true);
        panelRoot.SetActive(true);
    }

    internal static bool TryParseMeasurement(string text, out int value) =>
        int.TryParse(text?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out value) &&
        text.IndexOf('\0') < 0;

    private void QueueSubmit()
    {
        if (IsOpen && progress.CurrentStage == PrototypeProgress.Stage.MeasureLinkage)
            submitPending = true;
    }

    private void LateUpdate()
    {
        if (!submitPending) return;
        submitPending = false;
        if (!IsOpen || progress.CurrentStage != PrototypeProgress.Stage.MeasureLinkage) return;

        if (!TryParseMeasurement(answer.text, out int value))
            feedback.text = "Enter a whole number in centimetres.";
        else if (value < displayedAnswer)
            feedback.text = "Too short. Read the tick at the far edge.";
        else if (value > displayedAnswer)
            feedback.text = "Too long. Read the tick at the far edge.";
        else if (progress.TryAwardReplacementLinkage())
        {
            instruction.text = $"Measured: {displayedAnswer} cm";
            feedback.text = "Received: Replacement Linkage\nIvo: Lina did some repair work on this bird before.";
            entryControls.SetActive(false);
        }
        else
            feedback.text = "The replacement linkage could not be recorded.";
    }

    private void BuildRuler()
    {
        int scaleEnd = Mathf.Max(15, ((displayedAnswer + 5) / 5) * 5);
        float width = ruler.rect.width;
        float step = width / scaleEnd;
        float left = -width / 2;
        var cream = new Color(0.96f, 0.87f, 0.70f);
        var metal = new Color(0.63f, 0.75f, 0.77f);

        rulerDiagram = DiagramRect("Reference diagram", ruler, Vector2.zero, Vector2.zero);
        DrawBar("Scale", new Vector2(0, -19), new Vector2(width, 3), cream);
        float length = displayedAnswer * step;
        DrawBar("Reference linkage", new Vector2(left + length / 2, 47), new Vector2(length, 26), metal);
        DrawBar("Zero guide", new Vector2(left, 12), new Vector2(2, 45), metal);
        DrawBar("Far-edge guide", new Vector2(left + length, 12), new Vector2(2, 45), metal);
        for (int tick = 0; tick <= scaleEnd; tick++)
        {
            bool major = tick % 5 == 0;
            float x = left + step * tick;
            DrawBar("Tick " + tick, new Vector2(x, -9), new Vector2(2, major ? 24 : 14), cream);
            if (scaleEnd <= 15 || major)
            {
                RectTransform label = DiagramRect("Number " + tick, rulerDiagram, new Vector2(x, -42), new Vector2(42, 34));
                var text = label.gameObject.AddComponent<Text>();
                text.font = instruction.font;
                text.alignment = TextAnchor.MiddleCenter;
                text.fontSize = 23;
                text.color = cream;
                text.text = tick.ToString(CultureInfo.InvariantCulture);
                text.raycastTarget = false;
            }
        }
    }

    private void DrawBar(string name, Vector2 position, Vector2 size, Color color)
    {
        var image = DiagramRect(name, rulerDiagram, position, size).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
    }

    private static RectTransform DiagramRect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private void ClearFeedback(string _) => feedback.text = string.Empty;
    private void OnEscape(InputAction.CallbackContext _) => Close();

    private void Close()
    {
        submitPending = false;
        if (!IsOpen) return;
        IsOpen = false;
        if (answer != null)
        {
            answer.DeactivateInputField();
            answer.SetTextWithoutNotify(string.Empty);
        }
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
        if (submitButton != null) submitButton.onClick.RemoveListener(QueueSubmit);
        if (closeButton != null) closeButton.onClick.RemoveListener(Close);
        if (answer != null) answer.onValueChanged.RemoveListener(ClearFeedback);
        closeAction?.Dispose();
    }
}
