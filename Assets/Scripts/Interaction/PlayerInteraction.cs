using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private InteractionPromptUI promptUI;

    private readonly List<MonoBehaviour> candidates = new();
    private InputAction interactAction;
    private IInteractable current;
    private bool inputBlocked;
    private bool wasInteractPressed;
    private bool waitForInteractRelease;
    private readonly HashSet<Object> inputBlockers = new();
    private int lastUnlockFrame = -1;

    internal INotebookInput Notebook { private get; set; }

    internal void UnregisterNotebook(INotebookInput owner)
    {
        if (ReferenceEquals(Notebook, owner)) Notebook = null;
    }
    internal bool CanOpenNotebook
    {
        get
        {
            inputBlockers.RemoveWhere(owner => owner == null);
            return !inputBlocked && inputBlockers.Count == 0 && lastUnlockFrame != Time.frameCount;
        }
    }

    private void Awake()
    {
        interactAction = new InputAction("Interact", InputActionType.Button, "<Keyboard>/e");
    }

    private void OnEnable()
    {
        interactAction.Enable();
        waitForInteractRelease = Keyboard.current != null && Keyboard.current.eKey.isPressed;
    }

    private void Update()
    {
        // Give the notebook first refusal before dispatching a world interaction.
        if (Notebook != null) Notebook.ProcessNotebookInput();
        SelectNearestAvailable();
        inputBlockers.RemoveWhere(owner => owner == null);
        if (waitForInteractRelease && (Keyboard.current == null || !Keyboard.current.eKey.isPressed))
            waitForInteractRelease = false;
        bool isInteractPressed = !waitForInteractRelease && interactAction.IsPressed();

        if (inputBlocked || inputBlockers.Count > 0 || current == null)
        {
            promptUI?.Hide();
            wasInteractPressed = isInteractPressed;
            return;
        }

        promptUI?.Show($"[E] {current.Prompt}");

        if (isInteractPressed && !wasInteractPressed)
        {
            current.Interact(this);
        }

        wasInteractPressed = isInteractPressed;
    }

    private void OnDisable()
    {
        interactAction.Disable();
        current = null;
        wasInteractPressed = false;
        promptUI?.Hide();
    }

    private void OnDestroy()
    {
        interactAction.Dispose();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        IInteractable interactable = other.GetComponentInParent<IInteractable>();

        if (interactable is MonoBehaviour interactableBehaviour && !candidates.Contains(interactableBehaviour))
        {
            candidates.Add(interactableBehaviour);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        IInteractable interactable = other.GetComponentInParent<IInteractable>();
        if (interactable is MonoBehaviour interactableBehaviour)
        {
            candidates.Remove(interactableBehaviour);
        }
    }

    public void SetInputBlocked(bool blocked)
    {
        if (inputBlocked && !blocked) lastUnlockFrame = Time.frameCount;
        inputBlocked = blocked;
        if (blocked)
        {
            promptUI?.Hide();
        }
    }

    public void SetInputBlocked(Object owner, bool blocked)
    {
        if (blocked) inputBlockers.Add(owner);
        else if (inputBlockers.Remove(owner)) lastUnlockFrame = Time.frameCount;
        // Closing UI must not treat an already held E as a fresh press.
        wasInteractPressed = interactAction != null && interactAction.IsPressed();
        if (blocked) promptUI?.Hide();
    }

    private void SelectNearestAvailable()
    {
        current = null;
        float closestDistance = float.PositiveInfinity;

        for (int index = candidates.Count - 1; index >= 0; index--)
        {
            MonoBehaviour candidate = candidates[index];
            if (candidate == null || !candidate.isActiveAndEnabled || candidate is not IInteractable interactable)
            {
                candidates.RemoveAt(index);
                continue;
            }

            if (!interactable.IsAvailable)
            {
                continue;
            }

            float distance = (interactable.InteractionTransform.position - transform.position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                current = interactable;
            }
        }
    }
}
