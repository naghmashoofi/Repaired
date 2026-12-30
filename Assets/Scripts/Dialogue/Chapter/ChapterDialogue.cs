using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public sealed class ChapterDialogue : MonoBehaviour
{
    [SerializeField] private RectTransform bubble;
    [SerializeField] private RectTransform pointer;
    [SerializeField] private Text lineText;
    [SerializeField] private ChapterContinue next;
    [SerializeField] private ChapterCharacterReveal reveal;
    [SerializeField] private AudioSource speech;
    private double lastTick;

    private HorizontalMovement movement;
    private PlayerInteraction interaction;
    private Camera view;
    private ChapterLine[] lines;
    private int index;
    private Action finish;
    private ChapterPuzzleHandoff handoff;

    public bool IsOpen => lines != null;

    public bool TryOpenForPuzzle(ChapterLine[] conversation, HorizontalMovement walker,
        PlayerInteraction player, Camera camera, ChapterPuzzleHandoff request)
    {
        if (request == null || !request.IsCurrent || !TryOpen(conversation, walker, player, camera))
            return false;
        handoff = request;
        return true;
    }

    public bool TryOpen(ChapterLine[] conversation, HorizontalMovement walker,
        PlayerInteraction player, Camera camera, Action onFinish = null)
    {
        if (IsOpen) return false;
        if (!Ready())
            return Invalid(lineText && !RevealReady()
                ? "assign an enabled ChapterCharacterReveal on the line Text's GameObject to the presenter's Reveal field"
                : "check the presenter, bubble, pointer, text and Continue references");
        if (InputFault() is string fault) return Invalid(fault);
        if (!walker || !walker.isActiveAndEnabled) return Invalid("missing or disabled movement");
        if (!player || !player.isActiveAndEnabled) return Invalid("missing or disabled interaction");
        if (!camera || !camera.isActiveAndEnabled) return Invalid("missing or disabled camera");
        if (conversation == null || conversation.Length == 0)
            return Invalid("no lines");

        var size = lineText.rectTransform.rect.size;
        var settings = lineText.GetGenerationSettings(size);
        for (int i = 0; i < conversation.Length; i++)
        {
            var line = conversation[i];
            if (!Available(line)) return Invalid($"missing or inactive speaker on line {i + 1}");
            if (string.IsNullOrWhiteSpace(line.Text)) return Invalid($"empty text on line {i + 1}");
            float height = lineText.cachedTextGeneratorForLayout.GetPreferredHeight(line.Text, settings);
            if (height > size.y * lineText.pixelsPerUnit)
                return Invalid($"line {i + 1} does not fit, split it into shorter lines");
        }

        lines = (ChapterLine[])conversation.Clone();
        index = 0;
        finish = onFinish;
        movement = walker;
        interaction = player;
        view = camera;
        movement.SetInputBlocked(this, true);
        interaction.SetInputBlocked(this, true);
        bubble.gameObject.SetActive(true);
        next.gameObject.SetActive(true);
        ShowLine();
        return true;
    }

    private bool Invalid(string reason)
    {
        Debug.LogError($"Chapter dialogue: {reason}.", this);
        return false;
    }

    private static bool Available(ChapterLine line) =>
        line.Speaker && line.Speaker.gameObject.activeInHierarchy;

    private static string InputFault()
    {
        if (!Application.isPlaying) return null; // Preview scenes dispatch events directly.
        var system = EventSystem.current;
        if (!system || !system.isActiveAndEnabled ||
            system.currentInputModule is not InputSystemUIInputModule module || !module.isActiveAndEnabled)
            return "requires an active EventSystem with InputSystemUIInputModule";

        return MouseActionFault(module.point ? module.point.action : null,
            module.leftClick ? module.leftClick.action : null);
    }

    // The first path is required. Unity's other default UI bindings may coexist with the mouse.
    private static readonly string[] PointPaths = { "<Mouse>/position", "<Pen>/position", "<Touchscreen>/touch*/position" };
    private static readonly string[] ClickPaths = { "<Mouse>/leftButton", "<Pen>/tip", "<Touchscreen>/touch*/press", "<XRController>/trigger" };

    private static string MouseActionFault(InputAction point, InputAction click)
    {
        if (point == null || !point.enabled) return "missing or disabled UI Point action";
        if (click == null || !click.enabled) return "missing or disabled UI Left Click action";

        // Resolved controls alone do not show how the UI module will process their values.
        var buttons = click.controls;
        foreach (var position in point.controls)
        {
            if (position.device is not Mouse mouse || !mouse.enabled || position != mouse.position) continue;
            foreach (var button in buttons)
                if (button == mouse.leftButton)
                    return ActionFault(point, "Point", "Vector2", PointPaths)
                        ?? ActionFault(click, "Left Click", "Button", ClickPaths);
        }
        return "UI Point and Left Click must bind position and left button on the same enabled mouse";
    }

    private static string ActionFault(InputAction action, string label, string layout, string[] paths)
    {
        if (action.type != InputActionType.PassThrough)
            return $"UI {label} must be PassThrough";
        if (!string.IsNullOrEmpty(action.expectedControlType) && action.expectedControlType != layout)
            return $"UI {label} requires {layout} controls";
        if (!string.IsNullOrEmpty(action.processors)) return $"UI {label} action processors are unsupported";
        if (!string.IsNullOrEmpty(action.interactions)) return $"UI {label} action interactions are unsupported";

        // Recheck overrides even if the action object and its resolved mouse have not changed.
        int seen = 0;
        foreach (var binding in action.bindings)
        {
            if (binding.isComposite || binding.isPartOfComposite)
                return $"UI {label} composite bindings are unsupported";
            if (!string.IsNullOrEmpty(binding.effectiveProcessors))
                return $"UI {label} binding processors are unsupported";
            if (!string.IsNullOrEmpty(binding.effectiveInteractions))
                return $"UI {label} binding interactions are unsupported";

            int index = Array.IndexOf(paths, binding.effectivePath);
            if (index < 0) return $"UI {label} has an unsupported binding '{binding.effectivePath}'";
            // One bit per allowed path avoids building a set on each active frame.
            int bit = 1 << index;
            if ((seen & bit) != 0) return $"UI {label} has a duplicate binding '{binding.effectivePath}'";
            seen |= bit;
        }
        return (seen & 1) == 0 ? $"UI {label} requires {paths[0]}" : null;
    }

    private bool RevealReady() => reveal && reveal.enabled && reveal.gameObject == lineText.gameObject;

    // The bubble and Continue start hidden. Validate their components before taking either lock.
    private bool Ready() => isActiveAndEnabled &&
        GetComponent<Canvas>() is { isActiveAndEnabled: true } &&
        GetComponent<GraphicRaycaster>() is { isActiveAndEnabled: true } &&
        bubble && pointer && pointer.gameObject.activeSelf &&
        lineText && lineText.enabled && lineText.font && lineText.gameObject.activeSelf &&
        RevealReady() &&
        next && next.enabled && next.IsInteractable() && next.targetGraphic &&
        next.targetGraphic.enabled && next.targetGraphic.raycastTarget;

    private void ShowLine()
    {
        StopSpeech();
        var line = lines[index];
        if (speech)
            speech.pitch = line.Speaker.TryGetComponent<ChapterSpeakerVoice>(out var voice) ? voice.Pitch : 1f;
        reveal.Begin(line.Text);
        lastTick = Time.unscaledTimeAsDouble;
        var opening = lines;
        int turn = index;
        next.Bind(reveal, completeAtPress =>
        {
            if (lines != opening || index != turn || !CheckActive()) return;
            if (!completeAtPress || !reveal.Complete)
            {
                StopSpeech();
                reveal.ClearReveal();
                return;
            }
            if (++index < lines.Length)
            {
                ShowLine();
                return;
            }

            var completed = finish;
            // Keep both blockers until the destination has its own pair.
            StopSpeech();
            try
            {
                handoff?.Transfer(movement, interaction);
            }
            finally
            {
                Close();
            }
            completed?.Invoke();
        });
        PlaceBubble();
    }

    private bool CheckActive()
    {
        if ((handoff == null || handoff.IsCurrent) &&
            view && view.isActiveAndEnabled && movement && movement.isActiveAndEnabled &&
            interaction && interaction.isActiveAndEnabled && Ready() && InputFault() == null &&
            bubble.gameObject.activeInHierarchy && next.isActiveAndEnabled && Array.TrueForAll(lines, Available))
            return true;

        Close();
        return false;
    }

    private void LateUpdate()
    {
        if (!IsOpen || !CheckActive()) return;
        double now = Time.unscaledTimeAsDouble;
        if (reveal.Tick(now - lastTick) && speech && speech.isActiveAndEnabled && speech.clip)
            speech.Play();
        lastTick = now;
        PlaceBubble();
    }

    private void StopSpeech()
    {
        if (speech && speech.isActiveAndEnabled) speech.Stop();
    }

    private void PlaceBubble()
    {
        // Overlay coordinates, with the bubble pivot at its lower center.
        var canvas = (RectTransform)transform;
        Vector2 screen = view.WorldToScreenPoint(lines[index].Speaker.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, screen, null, out var anchor);
        var bounds = canvas.rect;
        float halfWidth = bubble.rect.width / 2;
        float inset = halfWidth + 16;
        float x = Mathf.Clamp(anchor.x, bounds.xMin + inset, bounds.xMax - inset);
        float y = Mathf.Clamp(anchor.y + 24, bounds.yMin + 124, bounds.yMax - bubble.rect.height - 72);
        bubble.anchoredPosition = new Vector2(x, y);
        float reach = halfWidth - pointer.rect.width;
        pointer.anchoredPosition = new Vector2(Mathf.Clamp(anchor.x - x, -reach, reach), 0);
    }

    private void OnDisable() => Close();

    private void Close()
    {
        if (!IsOpen) return;
        lines = null;
        finish = null;
        handoff = null;
        StopSpeech();
        if (reveal) reveal.ClearReveal();
        if (next)
        {
            next.Bind(null, null);
            next.gameObject.SetActive(false);
        }
        if (bubble) bubble.gameObject.SetActive(false);
        if (movement) movement.SetInputBlocked(this, false);
        if (interaction) interaction.SetInputBlocked(this, false);
        movement = null;
        interaction = null;
        view = null;
    }
}
