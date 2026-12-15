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
            run => run.TryCompleteBirdInspection(),
            run => run.TryFinishIvoIntroduction(),
            run => run.TryCompleteGearTest(),
            run => run.TryBeginBakeryRetrieval(),
            run => run.TryFinishBakeryHandoff(),
            run => run.TryInstallGearAssembly(),
            run => run.TryFinishElinIntroduction(),
            run => run.TryCompleteClockLock(),
            run => run.TryFinishElinConnectorHandoff(),
            run => run.TryCompleteCircuitRepair(),
            run => run.TryInstallRepairedBoard(),
            run => run.TryFinishMaraBoxConversation(),
            run => run.TryCompleteSymbolLock(),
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
        public void EveryCommandOutsideItsExpectedMilestoneIsRejectedWithoutChangingRunState()
        {
            var run = new ChapterRunState();
            for (int step = 0; step <= Commands.Length; step++)
            {
                Milestone milestone = run.CurrentMilestone;
                for (int command = 0; command < Commands.Length; command++)
                {
                    if (command == step) continue;
                    var before = CaptureState(run);
                    string context = $"Command {command} at {milestone}";
                    Assert.That(Commands[command](run), Is.False, context);
                    var after = CaptureState(run);

                    Assert.That(after.Milestone, Is.EqualTo(before.Milestone), context);
                    Assert.That(after.Objective, Is.EqualTo(before.Objective), context);
                    Assert.That(after.ExitGates, Is.EqualTo(before.ExitGates), context);
                    Assert.That(after.FinalAssemblyEligibility, Is.EqualTo(before.FinalAssemblyEligibility), context);
                    Assert.That(after.Puzzles, Is.EqualTo(before.Puzzles), context);
                    Assert.That(after.Components, Is.EqualTo(before.Components), context);
                }

                if (step < Commands.Length)
                    Assert.That(Commands[step](run), Is.True, $"Expected transition from {milestone}");
            }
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
