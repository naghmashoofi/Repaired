namespace Repaired.RunState
{
    public sealed class ChapterRunState
    {
        // Milestones are ordered by the linear story. Reaching a later one
        // preserves the completion and component history of earlier ones.
        public enum Milestone
        {
            AwaitingMaraIntroduction,
            BirdInspectionAvailable,
            AwaitingIvoIntroduction,
            GearTestAvailable,
            AwaitingBakeryRetrieval,
            BakeryRetrievalPending,
            GearAssemblyAvailable,
            AwaitingElinIntroduction,
            ClockLockAvailable,
            AwaitingElinConnectorHandoff,
            CircuitRepairAvailable,
            RepairedBoardAvailable,
            AwaitingMaraBoxConversation,
            SymbolLockAvailable,
            FinalModuleAvailable,
            Complete
        }

        public enum ObjectiveId
        {
            TalkToMara,
            InspectBird,
            VisitIvo,
            TestGearTrain,
            VisitMaraAtBakery,
            WaitForGearAssembly,
            InstallGearAssembly,
            VisitElin,
            OpenClockLock,
            ReceiveConnectorsFromElin,
            RepairCircuit,
            InstallRepairedBoard,
            TalkToMaraAboutBox,
            UnlockLinasBox,
            InstallFinalModule,
            None
        }

        public enum Puzzle { BirdInspection, GearTest, ClockLock, CircuitRepair, SymbolLock }
        public enum RepairComponent { GearAssembly, SpareConnectors, RepairedBoard, FinalModule }
        public enum ComponentStatus { Unavailable, Available, Fitted }

        // Each recorded edit has a new identity, even if its values repeat.
        public sealed class Draft
        {
            private readonly int[] values;

            internal Draft(int[] values) => this.values = (int[])values.Clone();

            public int[] CopyValues() => (int[])values.Clone();
        }

        private Puzzle draftPuzzle;
        private Draft draft;

        public Draft GetDraft(Puzzle puzzle) => puzzle == draftPuzzle ? draft : null;

        // Pass the snapshot used for this edit, or null before the first edit.
        public bool TryRecordDraft(Puzzle puzzle, Draft expected, int[] values)
        {
            if (values == null || !IsPuzzleEligible(puzzle) || expected != draft) return false;

            draftPuzzle = puzzle;
            draft = new Draft(values);
            return true;
        }

        public Milestone CurrentMilestone { get; private set; } = Milestone.AwaitingMaraIntroduction;

        public ObjectiveId CurrentObjective => CurrentMilestone switch
        {
            Milestone.AwaitingMaraIntroduction => ObjectiveId.TalkToMara,
            Milestone.BirdInspectionAvailable => ObjectiveId.InspectBird,
            Milestone.AwaitingIvoIntroduction => ObjectiveId.VisitIvo,
            Milestone.GearTestAvailable => ObjectiveId.TestGearTrain,
            Milestone.AwaitingBakeryRetrieval => ObjectiveId.VisitMaraAtBakery,
            Milestone.BakeryRetrievalPending => ObjectiveId.WaitForGearAssembly,
            Milestone.GearAssemblyAvailable => ObjectiveId.InstallGearAssembly,
            Milestone.AwaitingElinIntroduction => ObjectiveId.VisitElin,
            Milestone.ClockLockAvailable => ObjectiveId.OpenClockLock,
            Milestone.AwaitingElinConnectorHandoff => ObjectiveId.ReceiveConnectorsFromElin,
            Milestone.CircuitRepairAvailable => ObjectiveId.RepairCircuit,
            Milestone.RepairedBoardAvailable => ObjectiveId.InstallRepairedBoard,
            Milestone.AwaitingMaraBoxConversation => ObjectiveId.TalkToMaraAboutBox,
            Milestone.SymbolLockAvailable => ObjectiveId.UnlockLinasBox,
            Milestone.FinalModuleAvailable => ObjectiveId.InstallFinalModule,
            _ => ObjectiveId.None
        };

        public bool IsRepairShopExitUnlocked => CurrentMilestone >= Milestone.AwaitingIvoIntroduction;
        public bool IsBakeryExitUnlocked => CurrentMilestone != Milestone.BakeryRetrievalPending;

        public bool IsPuzzleEligible(Puzzle puzzle) => puzzle switch
        {
            Puzzle.BirdInspection => CurrentMilestone == Milestone.BirdInspectionAvailable,
            Puzzle.GearTest => CurrentMilestone == Milestone.GearTestAvailable,
            Puzzle.ClockLock => CurrentMilestone == Milestone.ClockLockAvailable,
            Puzzle.CircuitRepair => CurrentMilestone == Milestone.CircuitRepairAvailable,
            Puzzle.SymbolLock => CurrentMilestone == Milestone.SymbolLockAvailable,
            _ => false
        };

        public bool IsPuzzleComplete(Puzzle puzzle) => puzzle switch
        {
            Puzzle.BirdInspection => CurrentMilestone >= Milestone.AwaitingIvoIntroduction,
            Puzzle.GearTest => CurrentMilestone >= Milestone.AwaitingBakeryRetrieval,
            Puzzle.ClockLock => CurrentMilestone >= Milestone.AwaitingElinConnectorHandoff,
            Puzzle.CircuitRepair => CurrentMilestone >= Milestone.RepairedBoardAvailable,
            Puzzle.SymbolLock => CurrentMilestone >= Milestone.FinalModuleAvailable,
            _ => false
        };

        public ComponentStatus GetComponentStatus(RepairComponent component) => component switch
        {
            RepairComponent.GearAssembly => GetStatus(Milestone.GearAssemblyAvailable, Milestone.AwaitingElinIntroduction),
            RepairComponent.SpareConnectors => GetStatus(Milestone.AwaitingElinConnectorHandoff, Milestone.RepairedBoardAvailable),
            RepairComponent.RepairedBoard => GetStatus(Milestone.RepairedBoardAvailable, Milestone.AwaitingMaraBoxConversation),
            RepairComponent.FinalModule => GetStatus(Milestone.FinalModuleAvailable, Milestone.Complete),
            _ => ComponentStatus.Unavailable
        };

        public bool TryFinishMaraIntroduction() =>
            TryAdvance(Milestone.AwaitingMaraIntroduction, Milestone.BirdInspectionAvailable);

        // Puzzle callers report success only after their own solution validation.
        public bool TryCompleteBirdInspection(Draft expected = null) =>
            TryCompletePuzzle(Puzzle.BirdInspection, expected, Milestone.AwaitingIvoIntroduction);

        public bool TryFinishIvoIntroduction() =>
            TryAdvance(Milestone.AwaitingIvoIntroduction, Milestone.GearTestAvailable);

        public bool TryCompleteGearTest(Draft expected = null) =>
            TryCompletePuzzle(Puzzle.GearTest, expected, Milestone.AwaitingBakeryRetrieval);

        public bool TryBeginBakeryRetrieval() =>
            TryAdvance(Milestone.AwaitingBakeryRetrieval, Milestone.BakeryRetrievalPending);

        public bool TryFinishBakeryHandoff() =>
            TryAdvance(Milestone.BakeryRetrievalPending, Milestone.GearAssemblyAvailable);

        public bool TryInstallGearAssembly() =>
            TryAdvance(Milestone.GearAssemblyAvailable, Milestone.AwaitingElinIntroduction);

        public bool TryFinishElinIntroduction() =>
            TryAdvance(Milestone.AwaitingElinIntroduction, Milestone.ClockLockAvailable);

        public bool TryCompleteClockLock(Draft expected = null) =>
            TryCompletePuzzle(Puzzle.ClockLock, expected, Milestone.AwaitingElinConnectorHandoff);

        public bool TryFinishElinConnectorHandoff() =>
            TryAdvance(Milestone.AwaitingElinConnectorHandoff, Milestone.CircuitRepairAvailable);

        public bool TryCompleteCircuitRepair(Draft expected = null) =>
            TryCompletePuzzle(Puzzle.CircuitRepair, expected, Milestone.RepairedBoardAvailable);

        public bool TryInstallRepairedBoard() =>
            TryAdvance(Milestone.RepairedBoardAvailable, Milestone.AwaitingMaraBoxConversation);

        public bool TryFinishMaraBoxConversation() =>
            TryAdvance(Milestone.AwaitingMaraBoxConversation, Milestone.SymbolLockAvailable);

        public bool TryCompleteSymbolLock(Draft expected = null) =>
            TryCompletePuzzle(Puzzle.SymbolLock, expected, Milestone.FinalModuleAvailable);

        public bool CanCompleteFinalAssembly(bool isMaraPresent) =>
            isMaraPresent && CurrentMilestone == Milestone.FinalModuleAvailable;

        public bool TryCompleteFinalAssembly(bool isMaraPresent) =>
            CanCompleteFinalAssembly(isMaraPresent) && TryAdvance(Milestone.FinalModuleAvailable, Milestone.Complete);

        private ComponentStatus GetStatus(Milestone awarded, Milestone fitted)
        {
            if (CurrentMilestone >= fitted) return ComponentStatus.Fitted;
            return CurrentMilestone >= awarded ? ComponentStatus.Available : ComponentStatus.Unavailable;
        }

        private bool TryCompletePuzzle(Puzzle puzzle, Draft expected, Milestone next)
        {
            if (!IsPuzzleEligible(puzzle) || expected != draft) return false;

            CurrentMilestone = next;
            draft = null;
            return true;
        }

        private bool TryAdvance(Milestone required, Milestone next)
        {
            if (CurrentMilestone != required) return false;
            CurrentMilestone = next;
            return true;
        }
    }
}
