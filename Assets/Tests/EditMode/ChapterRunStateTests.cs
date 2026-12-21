using System;
using System.Linq;
using NUnit.Framework;
using Repaired.RunState;
using static Repaired.RunState.ChapterRunState;

namespace Repaired.Tests.EditMode
{
    public sealed class ChapterRunStateTests
    {
        private static readonly Func<ChapterRunState, bool>[] Commands =
        {
            run => run.TryFinishMaraIntroduction(),
            run => run.TryCompleteBirdInspection(run.GetDraft(Puzzle.BirdInspection)),
            run => run.TryFinishIvoIntroduction(),
            run => run.TryCompleteGearTest(run.GetDraft(Puzzle.GearTest)),
            run => run.TryBeginBakeryRetrieval(),
            run => run.TryFinishBakeryHandoff(),
            run => run.TryInstallGearAssembly(),
            run => run.TryFinishElinIntroduction(),
            run => run.TryCompleteClockLock(run.GetDraft(Puzzle.ClockLock)),
            run => run.TryFinishElinConnectorHandoff(),
            run => run.TryCompleteCircuitRepair(run.GetDraft(Puzzle.CircuitRepair)),
            run => run.TryInstallRepairedBoard(),
            run => run.TryFinishMaraBoxConversation(),
            run => run.TryCompleteSymbolLock(run.GetDraft(Puzzle.SymbolLock)),
            run => run.TryCompleteFinalAssembly(true)
        };

        [Test]
        public void EntireRouteExposesTheExpectedMilestonesAndObjectives()
        {
            var run = new ChapterRunState();
            AssertStep(0, Milestone.AwaitingMaraIntroduction, ObjectiveId.TalkToMara);
            AssertStep(1, Milestone.BirdInspectionAvailable, ObjectiveId.InspectBird, Puzzle.BirdInspection);
            AssertStep(2, Milestone.AwaitingIvoIntroduction, ObjectiveId.VisitIvo);
            AssertStep(3, Milestone.GearTestAvailable, ObjectiveId.TestGearTrain, Puzzle.GearTest);
            AssertStep(4, Milestone.AwaitingBakeryRetrieval, ObjectiveId.VisitMaraAtBakery);
            AssertStep(5, Milestone.BakeryRetrievalPending, ObjectiveId.WaitForGearAssembly);
            AssertStep(6, Milestone.GearAssemblyAvailable, ObjectiveId.InstallGearAssembly);
            AssertStep(7, Milestone.AwaitingElinIntroduction, ObjectiveId.VisitElin);
            AssertStep(8, Milestone.ClockLockAvailable, ObjectiveId.OpenClockLock, Puzzle.ClockLock);
            AssertStep(9, Milestone.AwaitingElinConnectorHandoff, ObjectiveId.ReceiveConnectorsFromElin);
            AssertStep(10, Milestone.CircuitRepairAvailable, ObjectiveId.RepairCircuit, Puzzle.CircuitRepair);
            AssertStep(11, Milestone.RepairedBoardAvailable, ObjectiveId.InstallRepairedBoard);
            AssertStep(12, Milestone.AwaitingMaraBoxConversation, ObjectiveId.TalkToMaraAboutBox);
            AssertStep(13, Milestone.SymbolLockAvailable, ObjectiveId.UnlockLinasBox, Puzzle.SymbolLock);
            AssertStep(14, Milestone.FinalModuleAvailable, ObjectiveId.InstallFinalModule);
            AssertStep(15, Milestone.Complete, ObjectiveId.None);

            void AssertStep(int step, Milestone milestone, ObjectiveId objective, Puzzle? eligiblePuzzle = null)
            {
                if (step > 0)
                    Assert.That(Commands[step - 1](run), Is.True, $"Enter {milestone}");

                Assert.That(run.CurrentMilestone, Is.EqualTo(milestone));
                Assert.That(run.CurrentObjective, Is.EqualTo(objective));
                Assert.That(run.IsRepairShopExitUnlocked, Is.EqualTo(step >= 2));
                Assert.That(run.IsBakeryExitUnlocked, Is.EqualTo(step != 5));
                foreach (Puzzle puzzle in Enum.GetValues(typeof(Puzzle)))
                    Assert.That(run.IsPuzzleEligible(puzzle), Is.EqualTo(puzzle == eligiblePuzzle), $"{milestone}: {puzzle}");
            }
        }

        [Test]
        public void EveryCommandOutsideItsExpectedMilestoneIsRejectedWithoutChangingRunState() =>
            CheckRejectedCommands(false);

        [Test]
        public void WrongMilestoneCommandsPreserveEachActiveDraft() => CheckRejectedCommands(true);

        private static void CheckRejectedCommands(bool withDrafts)
        {
            var run = new ChapterRunState();
            for (int step = 0; step <= Commands.Length; step++)
            {
                Milestone milestone = run.CurrentMilestone;
                AssertNoDrafts(run);
                if (withDrafts)
                {
                    foreach (Puzzle puzzle in Puzzles.Where(run.IsPuzzleEligible))
                        Assert.That(run.TryRecordDraft(puzzle, null, new[] { step, 0 }), Is.True);
                }
                for (int command = 0; command < Commands.Length; command++)
                {
                    if (command == step) continue;
                    var before = CaptureState(run);
                    var drafts = Puzzles.Select(run.GetDraft).ToArray();
                    var values = drafts.Select(d => d?.CopyValues()).ToArray();
                    string context = $"Command {command} at {milestone}";
                    Assert.That(Commands[command](run), Is.False, context);
                    var after = CaptureState(run);

                    Assert.That(after.Milestone, Is.EqualTo(before.Milestone), context);
                    Assert.That(after.Objective, Is.EqualTo(before.Objective), context);
                    Assert.That(after.ExitGates, Is.EqualTo(before.ExitGates), context);
                    Assert.That(after.FinalAssemblyEligibility, Is.EqualTo(before.FinalAssemblyEligibility), context);
                    Assert.That(after.Puzzles, Is.EqualTo(before.Puzzles), context);
                    Assert.That(after.Components, Is.EqualTo(before.Components), context);
                    Assert.That(Puzzles.Select(run.GetDraft), Is.EqualTo(drafts), context);
                    Assert.That(Puzzles.Select(p => run.GetDraft(p)?.CopyValues()), Is.EqualTo(values), context);
                }

                if (step < Commands.Length)
                    Assert.That(Commands[step](run), Is.True, $"Expected transition from {milestone}");
            }
        }

        private static readonly Puzzle[] Puzzles = (Puzzle[])Enum.GetValues(typeof(Puzzle));

        private static void AssertNoDrafts(ChapterRunState run)
        {
            foreach (var puzzle in Puzzles)
                Assert.That(run.GetDraft(puzzle), Is.Null, puzzle.ToString());
        }

        private static ChapterRunState At(Milestone target)
        {
            var run = new ChapterRunState();
            foreach (var command in Commands)
            {
                if (run.CurrentMilestone == target) break;
                Assert.That(command(run), Is.True);
            }
            Assert.That(run.CurrentMilestone, Is.EqualTo(target));
            return run;
        }

        private static void AssertSameStory(ChapterRunState actual, ChapterRunState reference)
        {
            var state = CaptureState(actual);
            var expected = CaptureState(reference);
            Assert.That(state.Milestone, Is.EqualTo(expected.Milestone));
            Assert.That(state.Objective, Is.EqualTo(expected.Objective));
            Assert.That(state.ExitGates, Is.EqualTo(expected.ExitGates));
            Assert.That(state.FinalAssemblyEligibility, Is.EqualTo(expected.FinalAssemblyEligibility));
            Assert.That(state.Puzzles, Is.EqualTo(expected.Puzzles));
            Assert.That(state.Components, Is.EqualTo(expected.Components));
        }

        [Test]
        public void DraftsAreIndependentCopiesAndSuccessMatchesTheOriginalRoute()
        {
            var run = new ChapterRunState();
            var baseline = new ChapterRunState();
            foreach (var command in Commands)
            {
                AssertNoDrafts(run);
                foreach (var puzzle in Puzzles.Where(run.IsPuzzleEligible))
                {
                    Assert.That(run.GetDraft(puzzle), Is.Null);
                    Assert.That(run.TryRecordDraft(puzzle, null, new[] { 1 }), Is.True);
                    var first = run.GetDraft(puzzle);
                    Assert.That(first.CopyValues(), Is.EqualTo(new[] { 1 }));
                    var source = new[] { 0, 3 };
                    Assert.That(run.TryRecordDraft(puzzle, first, source), Is.True);
                    source[0] = 7;
                    var copy = run.GetDraft(puzzle).CopyValues();
                    Assert.That(copy, Is.EqualTo(new[] { 0, 3 }));
                    copy[1] = 9;
                    Assert.That(run.GetDraft(puzzle).CopyValues(), Is.EqualTo(new[] { 0, 3 }));
                    AssertSameStory(run, baseline);
                }

                Assert.That(command(run), Is.True);
                Assert.That(command(baseline), Is.True);
                AssertNoDrafts(run);
                AssertSameStory(run, baseline);
                foreach (var solved in Puzzles.Where(run.IsPuzzleComplete))
                    Assert.That(run.TryRecordDraft(solved, null, new[] { 1 }), Is.False);
            }
        }

        [Test]
        public void GearTestRevisitRestoresLastEditAndRejectsStaleAttempts()
        {
            const Puzzle id = Puzzle.GearTest;
            var run = At(Milestone.GearTestAvailable);
            Assert.That(run.TryRecordDraft(id, null, new[] { 4 }), Is.True);
            var old = run.GetDraft(id);
            // Failed attempts and panel closure send no completion. Reopen from the run alone.
            var reopened = run.GetDraft(id);
            Assert.That(reopened.CopyValues(), Is.EqualTo(new[] { 4 }));
            Assert.That(run.TryRecordDraft(id, reopened, new[] { 7 }), Is.True);
            var current = run.GetDraft(id);
            foreach (var stale in new Draft[] { null, old })
            {
                Assert.That(run.TryRecordDraft(id, stale, new[] { 8 }), Is.False);
                Assert.That(run.TryCompleteGearTest(stale), Is.False);
            }
            Assert.That(run.TryRecordDraft(id, current, null), Is.False);
            Assert.That(run.GetDraft(id), Is.SameAs(current));
            Assert.That(current.CopyValues(), Is.EqualTo(new[] { 7 }));
            AssertSameStory(run, At(Milestone.GearTestAvailable));
            Assert.That(run.TryCompleteGearTest(current), Is.True);
            Assert.That(run.TryCompleteGearTest(current), Is.False);
            AssertNoDrafts(run);
            AssertSameStory(run, At(Milestone.AwaitingBakeryRetrieval));
        }

        [Test]
        public void ReturningToIdenticalGearValuesDoesNotReviveAnOldSnapshot()
        {
            const Puzzle id = Puzzle.GearTest;
            var run = At(Milestone.GearTestAvailable);
            Assert.That(run.TryRecordDraft(id, null, new[] { 4 }), Is.True);
            var original = run.GetDraft(id);
            Assert.That(run.TryRecordDraft(id, original, new[] { 7 }), Is.True);
            Assert.That(run.TryRecordDraft(id, run.GetDraft(id), new[] { 4 }), Is.True);
            var current = run.GetDraft(id);
            Assert.That(current, Is.Not.SameAs(original));
            Assert.That(current.CopyValues(), Is.EqualTo(original.CopyValues()));

            Assert.That(run.TryRecordDraft(id, original, new[] { 8 }), Is.False);
            AssertGearDraftIntact();
            Assert.That(run.TryCompleteGearTest(original), Is.False);
            AssertGearDraftIntact();
            Assert.That(run.TryCompleteGearTest(current), Is.True);
            AssertNoDrafts(run);
            AssertSameStory(run, At(Milestone.AwaitingBakeryRetrieval));

            void AssertGearDraftIntact()
            {
                Assert.That(run.GetDraft(id), Is.SameAs(current));
                Assert.That(current.CopyValues(), Is.EqualTo(new[] { 4 }));
                AssertSameStory(run, At(Milestone.GearTestAvailable));
            }
        }

        [Test]
        public void LateClockCallbacksAndLockedOrUnknownIdsCannotTouchCircuitDraft()
        {
            var run = At(Milestone.ClockLockAvailable);
            Assert.That(run.TryRecordDraft(Puzzle.ClockLock, null, new[] { 3 }), Is.True);
            var clock = run.GetDraft(Puzzle.ClockLock);
            Assert.That(run.TryCompleteClockLock(clock), Is.True);
            Assert.That(run.TryFinishElinConnectorHandoff(), Is.True);
            Assert.That(run.TryRecordDraft(Puzzle.CircuitRepair, null, new[] { 5 }), Is.True);
            var circuit = run.GetDraft(Puzzle.CircuitRepair);
            var baseline = At(Milestone.CircuitRepairAvailable);
            foreach (var id in new[] { Puzzle.ClockLock, Puzzle.SymbolLock, (Puzzle)999 })
            {
                Assert.That(run.GetDraft(id), Is.Null);
                Assert.That(run.TryRecordDraft(id, circuit, new[] { 6 }), Is.False);
                AssertCircuitDraftIntact();
            }
            Assert.That(run.TryRecordDraft(Puzzle.ClockLock, clock, new[] { 8 }), Is.False);
            AssertCircuitDraftIntact();
            Assert.That(run.TryCompleteClockLock(clock), Is.False);
            AssertCircuitDraftIntact();
            Assert.That(run.TryCompleteSymbolLock(circuit), Is.False);
            AssertCircuitDraftIntact();

            void AssertCircuitDraftIntact()
            {
                Assert.That(run.GetDraft(Puzzle.CircuitRepair), Is.SameAs(circuit));
                Assert.That(circuit.CopyValues(), Is.EqualTo(new[] { 5 }));
                AssertSameStory(run, baseline);
            }
        }

        [TestCase(Milestone.BakeryRetrievalPending)]
        [TestCase(Milestone.CircuitRepairAvailable)]
        [TestCase(Milestone.Complete)]
        public void FreshRunResetsEveryQuery(Milestone previous)
        {
            var old = At(previous);
            if (previous == Milestone.CircuitRepairAvailable)
                Assert.That(old.TryRecordDraft(Puzzle.CircuitRepair, null, new[] { 1 }), Is.True);

            var run = new ChapterRunState();
            Assert.That(run.CurrentMilestone, Is.EqualTo(Milestone.AwaitingMaraIntroduction));
            Assert.That(run.CurrentObjective, Is.EqualTo(ObjectiveId.TalkToMara));
            Assert.That(run.IsRepairShopExitUnlocked, Is.False);
            Assert.That(run.IsBakeryExitUnlocked, Is.True);
            Assert.That(run.CanCompleteFinalAssembly(true), Is.False);
            Assert.That(run.CanCompleteFinalAssembly(false), Is.False);
            foreach (var id in Puzzles)
            {
                Assert.That(run.IsPuzzleEligible(id), Is.False);
                Assert.That(run.IsPuzzleComplete(id), Is.False);
            }
            foreach (RepairComponent part in Enum.GetValues(typeof(RepairComponent)))
                Assert.That(run.GetComponentStatus(part), Is.EqualTo(ComponentStatus.Unavailable));
            AssertNoDrafts(run);
            AssertNoDrafts(run);
        }

        [Test]
        public void TwoRunsAtSamePuzzleCannotEditOrCompleteEachOthersDrafts()
        {
            const Puzzle id = Puzzle.CircuitRepair;
            var old = At(Milestone.CircuitRepairAvailable);
            Assert.That(old.TryRecordDraft(id, null, new[] { 2 }), Is.True);
            var previous = old.GetDraft(id);
            var fresh = At(Milestone.CircuitRepairAvailable);
            Assert.That(fresh.TryRecordDraft(id, null, new[] { 7 }), Is.True);
            var current = fresh.GetDraft(id);
            Assert.That(fresh.TryRecordDraft(id, previous, new[] { 9 }), Is.False);
            Assert.That(fresh.TryCompleteCircuitRepair(previous), Is.False);
            Assert.That(old.TryCompleteCircuitRepair(current), Is.False);
            Assert.That(fresh.TryRecordDraft(id, current, new[] { 8 }), Is.True);
            Assert.That(old.GetDraft(id).CopyValues(), Is.EqualTo(new[] { 2 }));
            Assert.That(old.TryCompleteCircuitRepair(previous), Is.True);
            AssertNoDrafts(old);
            Assert.That(fresh.GetDraft(id).CopyValues(), Is.EqualTo(new[] { 8 }));
            AssertSameStory(fresh, At(Milestone.CircuitRepairAvailable));
            AssertSameStory(old, At(Milestone.RepairedBoardAvailable));
        }

        private static (
            Milestone Milestone,
            ObjectiveId Objective,
            (bool RepairShop, bool Bakery) ExitGates,
            (bool WithMara, bool WithoutMara) FinalAssemblyEligibility,
            (Puzzle Id, bool Eligible, bool Complete)[] Puzzles,
            (RepairComponent Id, ComponentStatus Status)[] Components) CaptureState(ChapterRunState run)
        {
            return (
                run.CurrentMilestone,
                run.CurrentObjective,
                (run.IsRepairShopExitUnlocked, run.IsBakeryExitUnlocked),
                (run.CanCompleteFinalAssembly(true), run.CanCompleteFinalAssembly(false)),
                Enum.GetValues(typeof(Puzzle)).Cast<Puzzle>()
                    .Select(puzzle => (puzzle, run.IsPuzzleEligible(puzzle), run.IsPuzzleComplete(puzzle))).ToArray(),
                Enum.GetValues(typeof(RepairComponent)).Cast<RepairComponent>()
                    .Select(component => (component, run.GetComponentStatus(component))).ToArray());
        }

        [TestCase(RepairComponent.GearAssembly, 6, 7)]
        [TestCase(RepairComponent.SpareConnectors, 9, 11)]
        [TestCase(RepairComponent.RepairedBoard, 11, 12)]
        [TestCase(RepairComponent.FinalModule, 14, 15)]
        public void ComponentAvailabilityBeginsAtAwardAndEndsWhenFitted(RepairComponent component, int award, int fitted)
        {
            var run = new ChapterRunState();
            for (int step = 0; step <= Commands.Length; step++)
            {
                ComponentStatus expected = ComponentStatus.Unavailable;
                if (step >= fitted)
                    expected = ComponentStatus.Fitted;
                else if (step >= award)
                    expected = ComponentStatus.Available;

                Assert.That(run.GetComponentStatus(component), Is.EqualTo(expected), run.CurrentMilestone.ToString());
                if (step < Commands.Length)
                    Assert.That(Commands[step](run), Is.True);
            }
        }

        [TestCase(Puzzle.BirdInspection, 2)]
        [TestCase(Puzzle.GearTest, 4)]
        [TestCase(Puzzle.ClockLock, 9)]
        [TestCase(Puzzle.CircuitRepair, 11)]
        [TestCase(Puzzle.SymbolLock, 14)]
        public void CompletionIsQueryableThroughoutTheRestOfTheRun(Puzzle puzzle, int completed)
        {
            var run = new ChapterRunState();
            for (int step = 0; step <= Commands.Length; step++)
            {
                Assert.That(run.IsPuzzleComplete(puzzle), Is.EqualTo(step >= completed), run.CurrentMilestone.ToString());
                if (step < Commands.Length)
                    Assert.That(Commands[step](run), Is.True);
            }
        }

        [Test]
        public void FinalAssemblyRequiresMaraAndIsAcceptedOnce()
        {
            var run = new ChapterRunState();
            for (int step = 0; step < Commands.Length - 1; step++)
                Assert.That(Commands[step](run), Is.True);

            Assert.That(run.CanCompleteFinalAssembly(false), Is.False);
            Assert.That(run.TryCompleteFinalAssembly(false), Is.False);
            Assert.That(run.CurrentObjective, Is.EqualTo(ObjectiveId.InstallFinalModule));
            Assert.That(run.GetComponentStatus(RepairComponent.FinalModule), Is.EqualTo(ComponentStatus.Available));
            Assert.That(run.CanCompleteFinalAssembly(true), Is.True);
            Assert.That(run.TryCompleteFinalAssembly(true), Is.True);
            Assert.That(run.CanCompleteFinalAssembly(true), Is.False);
            Assert.That(run.TryCompleteFinalAssembly(true), Is.False);
        }
    }
}
