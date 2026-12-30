using System.Collections;
using System.Linq;
using Repaired.RunState;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Owns only the Chapter opening; ChapterRunState remains the progression authority.
public sealed class ChapterOpening : MonoBehaviour
{
    [SerializeField] private ChapterWorld world;
    [SerializeField] private ChapterDialogue dialogue;
    [SerializeField] private HorizontalMovement movement;
    [SerializeField] private PlayerInteraction interaction;
    [SerializeField] private Camera view;
    [SerializeField] private Transform mara;
    [SerializeField] private Transform bakery;
    [SerializeField] private Transform maraAnchor;
    [SerializeField] private Transform celestiaAnchor;
    [SerializeField] private string[] openingText;
    [SerializeField] private bool[] maraSpeaking;
    [SerializeField] private int singingAt;
    [SerializeField] private GameObject vocalPlaceholder;
    [SerializeField, Min(.1f)] private float placeholderSeconds = 2;
    [SerializeField] private GameObject inspectionPanel;
    [SerializeField] private GameObject cover;
    [SerializeField] private GameObject mechanism;
    [SerializeField] private RectTransform windingVisual;
    [SerializeField] private Button[] screws;
    [SerializeField] private Button winding;
    [SerializeField] private Button[] components;
    [SerializeField] private Button close;
    [SerializeField] private Text observation;
    [SerializeField] private Text objective;
    private ChapterRunState openingRun;
    private bool opening;
    private bool inspecting;
    private int openedFrame;
    private float windingUntil;

    public bool IsBusy => opening || inspecting || dialogue.IsOpen;
    public bool CanTalk => !IsBusy && world.Run.CurrentMilestone == ChapterRunState.Milestone.AwaitingMaraIntroduction;
    public bool CanInspect => !IsBusy && (world.Run.IsPuzzleEligible(ChapterRunState.Puzzle.BirdInspection) || world.Run.IsPuzzleComplete(ChapterRunState.Puzzle.BirdInspection));

    private void Awake()
    {
        for (int i = 0; i < screws.Length; i++) { int index = i; screws[i].onClick.AddListener(() => RemoveScrew(index)); }
        winding.onClick.AddListener(TestWinding);
        for (int i = 0; i < components.Length; i++) { int index = i; components[i].onClick.AddListener(() => SelectComponent(index)); }
        close.onClick.AddListener(CloseInspection);
    }

    public void Talk()
    {
        if (!CanTalk) return;
        openingRun = world.Run;
        opening = true;
        Lock(true);
        if (!Conversation(0, singingAt, () => StartCoroutine(SingingPlaceholder()))) EndOpening(false);
    }

    private bool Conversation(int from, int until, System.Action finished)
    {
        var lines = Enumerable.Range(from, until - from)
            .Select(i => new ChapterLine(maraSpeaking[i] ? maraAnchor : celestiaAnchor, openingText[i])).ToArray();
        return dialogue.TryOpen(lines, movement, interaction, view, finished);
    }

    private IEnumerator SingingPlaceholder()
    {
        // Explicit silent timing stand-in, never presented as a finished vocal asset.
        vocalPlaceholder.SetActive(true);
        yield return new WaitForSecondsRealtime(placeholderSeconds);
        vocalPlaceholder.SetActive(false);
        if (world.Run != openingRun || !Conversation(singingAt, openingText.Length, () => EndOpening(true))) EndOpening(false);
    }

    private void EndOpening(bool completed)
    {
        if (completed && world.Run == openingRun && openingRun.TryFinishMaraIntroduction())
        {
            mara.SetParent(bakery, false);
            mara.localPosition = new Vector3(2.5f, .85f, 0);
        }
        opening = false;
        openingRun = null;
        vocalPlaceholder.SetActive(false);
        Lock(false);
    }

    private int[] Draft() => world.Run.GetDraft(ChapterRunState.Puzzle.BirdInspection)?.CopyValues() ?? new int[2];
    private bool Record(int[] state) => world.Run.TryRecordDraft(ChapterRunState.Puzzle.BirdInspection,
        world.Run.GetDraft(ChapterRunState.Puzzle.BirdInspection), state);
    private bool CanEdit => inspecting && Time.frameCount != openedFrame && world.Run.IsPuzzleEligible(ChapterRunState.Puzzle.BirdInspection);

    public void Inspect()
    {
        if (!CanInspect) return;
        inspecting = true;
        openedFrame = Time.frameCount;
        Lock(true);
        inspectionPanel.SetActive(true);
        observation.text = world.Run.IsPuzzleComplete(ChapterRunState.Puzzle.BirdInspection)
            ? "Someone's worked on this recently. There's a gear missing.\nI recognize Ivo's work. He might know what fits here."
            : "Mechanical bird — side access panel";
        RefreshInspection();
    }

    private void RemoveScrew(int index)
    {
        if (!CanEdit) return;
        var state = Draft();
        state[0] |= 1 << index;
        if (Record(state)) RefreshInspection();
    }

    private void TestWinding()
    {
        if (!CanEdit) return;
        var state = Draft();
        if (state[0] != 7) return;
        state[1] = 1;
        if (!Record(state)) return;
        windingUntil = Time.unscaledTime + 1;
        observation.text = "The winding input turns. The wings remain still.";
        RefreshInspection();
    }

    private void SelectComponent(int index)
    {
        if (!CanEdit || Draft()[0] != 7) return;
        if (index != 2)
        {
            observation.text = index == 0 ? "The winding spring is in place." : "These gears are intact.";
            return;
        }
        if (Draft()[1] == 0) { observation.text = "Test the winding key before completing the inspection."; return; }
        var run = world.Run;
        var expected = run.GetDraft(ChapterRunState.Puzzle.BirdInspection);
        var lines = new[] {
            new ChapterLine(celestiaAnchor, "Someone's worked on this recently. There's a gear missing."),
            new ChapterLine(celestiaAnchor, "I recognize Ivo's work. He might know what fits here.")
        };
        // Acquire dialogue's locks before releasing the inspection's own pair.
        if (dialogue.TryOpen(lines, movement, interaction, view, () => {
            if (world.Run == run) run.TryCompleteBirdInspection(expected);
        })) CloseInspection();
    }

    private void RefreshInspection()
    {
        var state = Draft();
        bool solved = world.Run.IsPuzzleComplete(ChapterRunState.Puzzle.BirdInspection);
        cover.SetActive(!solved && state[0] != 7);
        mechanism.SetActive(solved || state[0] == 7);
        for (int i = 0; i < screws.Length; i++) screws[i].interactable = !solved && (state[0] & (1 << i)) == 0;
        winding.interactable = !solved && state[0] == 7;
        foreach (var button in components) button.interactable = !solved && state[0] == 7;
    }

    private void Update()
    {
        objective.text = ChapterNotebookUI.ObjectiveText(world.Run.CurrentObjective);
        if (inspecting && Time.frameCount != openedFrame && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) CloseInspection();
        if (inspecting && Time.unscaledTime < windingUntil) windingVisual.Rotate(0, 0, -180 * Time.unscaledDeltaTime);
        // An interrupted presenter must not leave the opening owner's locks behind.
        if (opening && !dialogue.IsOpen && !vocalPlaceholder.activeSelf) EndOpening(false);
    }

    public void CloseInspection()
    {
        if (!inspecting) return;
        inspecting = false;
        windingUntil = 0;
        inspectionPanel.SetActive(false);
        Lock(false);
    }

    private void Lock(bool value) { movement.SetInputBlocked(this, value); interaction.SetInputBlocked(this, value); }
    private void OnDisable()
    {
        StopAllCoroutines();
        if (vocalPlaceholder) vocalPlaceholder.SetActive(false);
        if (inspectionPanel) inspectionPanel.SetActive(false);
        opening = inspecting = false;
        if (movement) movement.SetInputBlocked(this, false);
        if (interaction) interaction.SetInputBlocked(this, false);
    }
}