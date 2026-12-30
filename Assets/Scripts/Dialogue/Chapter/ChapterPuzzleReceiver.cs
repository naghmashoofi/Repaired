using System;
using Repaired.RunState;
using UnityEngine;
using UnityEngine.InputSystem.Controls;

// Put this on the panel controller. Hide the surface until the open callback succeeds.
// Close or disable this component when the puzzle is dismissed.
public sealed class ChapterPuzzleReceiver : MonoBehaviour
{
    private ChapterRunState.Puzzle puzzle;
    private Func<ChapterRunState.Draft, bool> open;
    private HorizontalMovement movement;
    private PlayerInteraction interaction;
    private int openedFrame;

    public bool IsOpen => movement && interaction;
    public bool CanAcceptInput => IsOpen && Time.frameCount != openedFrame;

    // Poll an edge, never the level of a key held while Continue was clicked.
    public bool FreshPress(ButtonControl button) =>
        CanAcceptInput && button != null && button.wasPressedThisFrame;

    public void Bind(ChapterRunState.Puzzle target, Func<ChapterRunState.Draft, bool> tryOpen)
    {
        if (IsOpen) throw new InvalidOperationException("Close the current puzzle before rebinding.");
        puzzle = target;
        open = tryOpen;
    }

    internal bool Accepts(ChapterRunState.Puzzle target) =>
        isActiveAndEnabled && !IsOpen && open != null && puzzle == target;

    internal bool TryReceive(HorizontalMovement walker, PlayerInteraction player, ChapterRunState.Draft draft)
    {
        bool accepted = false;
        try
        {
            openedFrame = Time.frameCount;
            movement = walker;
            movement.SetInputBlocked(this, true);
            if (!player || !player.isActiveAndEnabled) return false;
            interaction = player;
            interaction.SetInputBlocked(this, true);
            accepted = open(draft) && this && isActiveAndEnabled && IsOpen;
            return accepted;
        }
        finally
        {
            if (!accepted) Close();
        }
    }

    public void Close()
    {
        if (movement) movement.SetInputBlocked(this, false);
        if (interaction) interaction.SetInputBlocked(this, false);
        movement = null;
        interaction = null;
    }

    private void OnDisable() => Close();
}
