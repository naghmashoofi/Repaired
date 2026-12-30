using System;
using Repaired.RunState;
using UnityEngine;
using Puzzle = Repaired.RunState.ChapterRunState.Puzzle;
using Milestone = Repaired.RunState.ChapterRunState.Milestone;

// One request per opening. The receiver stays enabled while its panel is hidden.
public sealed class ChapterPuzzleHandoff
{
    private readonly Func<ChapterRunState> current;
    private readonly ChapterRunState run;
    private readonly Milestone milestone;
    private readonly Puzzle destination;
    private readonly Func<bool> finish;
    private readonly ChapterPuzzleReceiver receiver;
    private bool consumed;

    public ChapterPuzzleHandoff(Func<ChapterRunState> currentRun, Puzzle target,
        ChapterPuzzleReceiver panel, Func<bool> guardedFinish = null)
    {
        current = currentRun;
        run = current?.Invoke();
        milestone = run?.CurrentMilestone ?? default;
        destination = target;
        receiver = panel;
        finish = guardedFinish; // Null means a short, explicitly linked revisit.
    }

    internal bool IsCurrent => !consumed && run != null && current() == run &&
        run.CurrentMilestone == milestone && receiver && receiver.Accepts(destination);

    internal void Transfer(HorizontalMovement walker, PlayerInteraction player)
    {
        if (!IsCurrent) return;
        consumed = true;
        if (finish != null)
        {
            // Reject a mismatched destination before a valid event can mutate the run.
            bool matches = milestone switch
            {
                Milestone.AwaitingIvoIntroduction => destination == Puzzle.GearTest,
                Milestone.AwaitingElinIntroduction => destination == Puzzle.ClockLock,
                Milestone.AwaitingElinConnectorHandoff => destination == Puzzle.CircuitRepair,
                Milestone.AwaitingMaraBoxConversation => destination == Puzzle.SymbolLock,
                _ => false
            };
            if (!matches || !finish()) return;
        }
        if (current() != run || !run.IsPuzzleEligible(destination) || run.IsPuzzleComplete(destination))
            return;

        if (!receiver || !receiver.Accepts(destination) ||
            !receiver.TryReceive(walker, player, run.GetDraft(destination)))
            Debug.LogError($"Chapter dialogue: unable to open {destination} after handoff.");
    }
}
