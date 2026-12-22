# Run State and Objectives task plan

- **Specification** — [Spec 13 · Run State and Objectives](../Specs/13-RunStateAndObjectives.md)
- **Backlog item and milestone** — R01, redesigned chapter foundation.
- **Student approval** — On 2026-12-15 the student approved Spec 13 and Plan 03, clarified the Ivo example, split initial-state coverage from draft storage, and confirmed that future puzzles validate solutions. The student authorized R01a only.
- **Open decisions** — None blocking R01a. Presentation and puzzle rules remain for their respective specifications.
- **R01b approval · 2026-12-21** — The student approved the specification, plan and single active draft, and authorized R01b implementation only. The R01a results are historical.

## R01a — Guarded run state and objectives

- **Goal** — A single redesigned run instance exposes the current milestone, objective, eligibility, ownership and completion, and accepts only eligible named events.
- **Scope** — Add the independent C# run model and narrow runtime assembly under `Assets/Scripts/Progression/RunState/`. Add deterministic Edit Mode tests and their assembly reference. Record Spec 13, this plan, the specification index and the Dev Log. Preserve Prototype, legacy tests, scene assets, build settings and unrelated files. The R00 closeout is separate.
- **Dependencies** — R00 merged at `16e97f6a9bebc6de6e9415fafcf7df29c830f751` and approved R01a scope.
- **Dedicated branch** — `codex/r01a-guarded-run-state`.
- **Completion status** — Completed with a final independent **PASS** and merged to `main` on 2026-12-15 through [PR #4](https://github.com/naghmashoofi/Repaired/pull/4), merge commit `975821a7c14c5e0defa8d84689afcd6ea92c1036`. The reviewed feature commit `91a1907fe2b67716703e9a0e0d4322ae26d3a0aa` matched all 12 approved paths and Git blob IDs.

| Acceptance criterion | Verification method | Status and evidence |
| --- | --- | --- |
| R01-01, initial state and objectives | Check fresh state and the objective after every named transition. Draft portion belongs to R01b. | Passed in Edit Mode for the R01a portion. |
| R01-02 | Check the full route, conversation gates, early and repeated calls, and locked exit states. | Passed in Edit Mode. The exhaustive wrong-milestone check includes unreachable early Ivo calls. |
| R01-03 | Check component availability and installation, P2's empty award, P4 → P3, and final assembly with and without Mara. | Passed in Edit Mode. |
| R01-07 | Run the legacy Edit Mode suite and check the saved entry scene and legacy files against the base. Manually smoke-test Prototype through Replay at 1280×720. | Passed. All 12 legacy cases passed in the original project, student-reported Prototype verification passed 32/32, and the tracked Prototype runtime, scenes, build entry and legacy test bodies matched the base. |

Compile in Unity 6000.3.28f1, run targeted and full Edit Mode suites, and inspect compiler and Console results. Use a disposable Play Mode fixture with stub consumers where available and remove it before review. Prototype smoke includes nearest-target E, return spawns, notebook priority, and modal control restoration. Windows full-route verification belongs to the integration milestone.

Unity 6000.3.28f1 compiled the disposable project copy. Batch Edit Mode returned exit 0 for the targeted suite (12 passed) and full suite (24 passed), with zero failed or skipped. Neither batch log reported C# compiler warnings or errors. The initial path and sandbox launch attempts did not run tests. The standard Windows temporary directory was used for the successful runs to protect the original checkout's settings.

The temporary Play Mode probe passed (1/1, exit 0) and sampled the isolated Editor Console at 0 errors and 0 warnings. It checked the initial exit gate, rejected early Ivo/P2 events, objective continuity across stub root changes, the P2 handoff and absence of an award, and basic fresh-instance isolation. The first probe attempt failed to compile because its stub used an ambiguous `Component` name. The corrected stub qualified the run-state type. The fixture and its metadata were removed. This earlier verification used the disposable project only.

### Independent review and authorized corrections

The student accepted the prior **PASS WITH MINOR ISSUES** verdict. The correction renamed `ChapterRunState.Component` to `RepairComponent` to avoid ambiguity with `UnityEngine.Component`. The rejection matrix retains all 225 wrong-milestone cases and compares each observable state query before and after rejection. The corrected disposable copy passed 12/12 targeted and 24/24 full Edit Mode cases, with no skips or C# diagnostics on the successful runs.

The review also identified metadata that Unity expands on import. The original project added `folderAsset: yes` and a `DefaultImporter` block to `RunState.meta`, and an `AssemblyDefinitionImporter` block to `Repaired.RunState.asmdef.meta`. Both GUIDs were preserved. Both imported files matched Unity's output in the disposable copy. No other unexpected import-generated source changes were found. The task still contains exactly 12 approved paths.

### Student-reported verification in the original project

Unity 6000.3.28f1 opened and compiled the original project. Full Edit Mode passed 24/24, including 12 R01a and 12 legacy tests, with zero failed or unrun tests. During testing, the Console showed one expected error from legacy `RejectedInventoryGrantDoesNotAddEvidence` and zero warnings. After the student cleared that diagnostic and completed the manual checks, the Console showed zero errors and zero warnings.

The student passed all 32 physical gameplay checks at 1280×720 in the existing Prototype. Movement and interaction passed 6/6, bird inspection and location transitions 8/8, Ivo's measurement and notebook 10/10, and completion and Replay 8/8. Redesigned progression coverage comes from automated tests and the disposable stub probe. The R01-01 draft-storage portion remains pending in R01b.

## R01b — Puzzle Draft Persistence and Run Reset

- **Goal** — Keep the player's latest unfinished work through retries and revisits. Clear it on successful completion and start Replay with a completely independent run.
- **Backlog and milestone** — [Must · persistent partial puzzle state and unique awards](../Backlog.md), [R01 foundation](02-RepairedRedesignMigration.md#redesign-roadmap) for redesigned chapter integration. R01b was outside the completed HA03 submission.
- **Dependencies** — R00 and R01a merged through PRs #3 and #4. Planning baseline is local `main` at HA03 closeout `616d32ea0138ac94a978ce453787835d22904859`. Recheck the current main revision and working tree before implementation. Preserve unrelated work, including the existing untracked `.vsconfig`.
- **Scope** — Extend [ChapterRunState](../../Assets/Scripts/Progression/RunState/ChapterRunState.cs) and [ChapterRunStateTests](../../Assets/Tests/EditMode/ChapterRunStateTests.cs) in their existing assemblies. Keep documentation to Spec 13, Plan 03 and the [Dev Log](../DevLog.md).
- **Status** — Completed on `codex/r01b-puzzle-drafts-and-run-reset` and merged to `main` on 2026-12-21 through [PR #6](https://github.com/naghmashoofi/Repaired/pull/6). Merge `f4a6078b7a894cf8594090d6d841c72d71d7bd3c` has the same tree as feature commit `3bef596e612b378839dc992fb78642f63cd24b98`. **Final review passed.** Both approved test improvements are verified. Student verification is complete.
- **Open decisions** — None blocking R01b. Puzzle data and rules, controls, presentation and Replay destination stay with their later tasks.

### Approved approach

The linear route allows only one eligible puzzle at a time. Keep one optional copy of the unfinished arrangement on the run, tagged with the existing `Puzzle` ID. This keeps each puzzle's work separate without supporting simultaneous puzzles. Use only test data here. Leave the meaning of the values to each puzzle.

1. **Record and resume.** Check existing eligibility before accepting a write. Return an independent copy only for the matching unfinished puzzle. A later accepted edit replaces the previous copy. Closing a panel needs no extra command. The run copies an array of integer values without interpreting them. `GetDraft` returns the immutable snapshot, and `CopyValues` gives the caller an editable copy. Pass the snapshot seen before the edit or attempt to `TryRecordDraft` or the named completion call. A missing snapshot matches only an empty slot. After an accepted edit, retrieve the new snapshot. Even identical values from an earlier edit cannot authorize a delayed write or completion.
2. **Finish once.** Clear the matching copy only when the existing named puzzle transition succeeds. Keep the milestone as the sole source of objectives, gates, completion and component status. Preserve the existing success path when there is no draft.
3. **Start fresh.** Use the existing `new ChapterRunState()` entry point. Each run owns its data. An old panel still referring to the previous instance can affect only that instance.

These are checkpoints within one task. Exclude global state, disk storage, a shared puzzle interface, puzzle-specific data types or validators, any new Unity dependency, scene or prefab edits, build configuration and changes to Prototype or its legacy tests. R02 and the individual puzzle tasks handle dialogue, input locks, feedback and actual panel restoration. R10 wires Replay. R11 covers two Windows runs and separately approved cutover.

### Automated acceptance checks

Use deterministic Edit Mode tests and the existing named events to reach real milestones in order P1 → P2 → P4 → P3 → P5. Use two distinguishable test arrangements. Compare draft presence and contents for every puzzle alongside every story query listed in [Spec 13](../Specs/13-RunStateAndObjectives.md). Take independent before/after copies so a shared reference cannot mask a change.

| Acceptance criterion | Verification method | Status and evidence |
| --- | --- | --- |
| R01b-01 · R01-01 | Query all five IDs twice on a fresh run and again before the first edit at each eligible milestone. Expect no draft, including after leaving without editing. | Pass · fresh and pre-edit reads in Edit Mode. |
| R01b-02 · R01-04 | Record A, retrieve it, then replace it with B. Modify the original B and a retrieved copy of B independently. After each change, read again and expect the recorded B only for the eligible ID, with unchanged story state. | Pass · source and returned copy mutations isolated. |
| R01b-03 · R01-04 | At P2, let a test caller record a wrong arrangement and withhold success. Retry, cancel and close separately. Discard the caller, simulate leaving and returning, then read and update the same draft from a new caller without repeating Ivo's introduction. | Pass at model level · P2 retry and fresh read in Edit Mode, P4 panel recreation and location switch in Play Mode. Cancellation and failure send no command. |
| R01b-04 · R01-02, R01-05 | Keep all 225 wrong-milestone checks. Seed a draft at each eligible step and include it in the comparisons. Verify absent reads and rejected writes for locked, solved and unknown IDs. With a P3 draft, send a late P4 write, duplicate P4 completion and early P5 completion. Require rejection, intact P3 data and no other changes after each call. | Pass · both 225-case matrices, stale P2 attempts and late P4 callbacks during P3. |
| R01b-05 · R01-02, R01-03, R01-05 | Exercise all five successes with drafts and retain the route without drafts. Check the expected milestone, objective, exits, eligibility and component status after each. Check draft removal, persistent completion, rejected late edits and duplicates both immediately and at later milestones. | Pass · compared the drafted and original routes at every step. |
| R01b-06 · R01-06 | Create a fresh run while the old run is waiting at the bakery, again with a P3 draft and connectors, and again after final assembly. Assert every fresh value in R01b-06. Bring two runs to P3, store different drafts, edit one and finish the other. Verify isolation in both directions, including delayed callbacks. | Pass · three reset cases and two concurrent runs at P3. |
| R01-07 | Run the full suite including the existing Prototype import, notebook input and progression tests. Compare the saved Prototype, its runtime, legacy tests, assemblies and build entry against the branch base. Prototype must remain first. | Automated checks passed · 12 legacy cases and unchanged tracked baseline. The student reported that the manual Prototype route passed through Replay. |

For R01b-05, P1 unlocks the exit and P2 directs the player to the bakery. Neither grants a part. P4 makes connectors available once and P3 waits for Elin's handoff. P3 fits the connectors and makes the repaired board available. P5 makes the final module available. Confirm the separate bakery award, installations and final assembly with Mara still follow R01a.

### Unity and manual verification

| Check | Method and expected result | Status and evidence |
| --- | --- | --- |
| Compilation and Edit Mode | Recompile in Unity 6000.3.28f1. Inspect diagnostics. Run `Repaired.Tests.EditMode.ChapterRunStateTests`, then the full suite. Confirm the new cases and existing 12 R01a and 12 legacy cases are discovered and pass. Report failed, skipped or inconclusive cases separately. | Pass · final original-project run 21/21 targeted and 33/33 full. Earlier disposable run 20/20 and 32/32. |
| Manual model check · R01b-02, R01b-04, R01b-05 | Trace the stored copy in the debugger or inspect its assignments. Check that only a successful puzzle transition removes it. A missing result from a read alone could mean the eligibility check hid a retained draft. | Pass by source inspection · only accepted puzzle completion assigns null to the stored draft. |
| Play Mode · R01b-03 through R01b-06 | In a disposable fixture, record a P4 draft, discard the panel stub, switch temporary location roots and recreate the stub with the same run. Observe restoration, complete P4, finish the handoff and record P3. Check delayed P4 rejection, then create a fresh run and verify the old caller cannot affect it. Remove the fixture and metadata, discard temporary edits and confirm no saved changes. This checks the model with simulated callers. | Pass · 1/1 in the disposable copy. Fixture and metadata removed. |
| Manual Prototype · R01-07 | At 1280×720 check A/D and arrows, nearest-target E, notebook priority on N+E, modal blocking, Close/Esc and fresh input on release. Accept Mara's request, retry diagnosis, traverse all four doors and check return spawns and objective continuity. | Passed · student-reported movement, dialogue, inspection and travel. |
| Manual Prototype · R01-07 continued | At Ivo check an incorrect measurement, close and reopen with the existing empty input, then submit 12. Confirm one linkage and one notebook clue through revisit and return. Report to Mara and use Replay. Expect Talk to Mara, empty parts and notebook, closed panels and no actions from held keys. Release and confirm fresh input works. | Passed · student-reported measurement, notebook, completion and Replay. |
| Console and evidence | Check errors and warnings after compile, tests, Play Mode and cleanup. Account separately for the expected legacy inventory-rejection diagnostic. Require no unexpected diagnostics. Record actual commands, outputs, manual Editor actions, environment and limitations separately from student reports and past results. | Isolated Console sample clean. The student confirmed the expected legacy test diagnostic and reported no unexpected Console errors or warnings during gameplay. |
| Integrated route | Test real re-entry and controls with each future puzzle. Check actual redesigned Replay in R10 and Windows playthroughs in R11. Prototype Replay exercises its existing scene reload only. | Deferred |

### Agent verification · 2026-12-21

The automatic recompile hook returned exit 7 during edits because no Editor Pipeline instance was available. After checking `unity test --help`, the agent copied Assets, Packages and ProjectSettings to a disposable project. Both changed C# files matched the tested copies by SHA-256. Unity 6000.3.28f1 compiled the copy successfully with no C# errors or warnings in the batch logs.

```powershell
$p='C:/Users/naghm/AppData/Local/Temp/Repaired-R01b-616d32e-2121'
unity test $p --mode EditMode --filter Repaired.Tests.EditMode.ChapterRunStateTests --output "$p/target.xml" --timeout 420 --non-interactive
unity test $p --mode EditMode --output "$p/full.xml" --timeout 300 --non-interactive
unity test $p --mode PlayMode --filter R01bProbe --output "$p/play.xml" --timeout 300 --non-interactive
```

All three commands exited 0. The XML reports recorded 20 targeted passes (12 original and 8 new), 32 full passes (including 12 legacy), and one Play Mode pass. Each run had zero failed, skipped or inconclusive cases. The full log included the expected inventory error from `RejectedInventoryGrantDoesNotAddEvidence`. The temporary Play Mode probe also loaded Prototype and checked that the player and Repair Shop were active and the other two locations inactive. The isolated Console sample after fixture object cleanup and scene load showed zero errors and warnings. The temporary probe assembly, source and metadata were removed after the run.

`git diff --check HEAD` reported no whitespace issues. Only the two scoped source files and three documentation files differ from the base. Prototype is still the first enabled scene. The implementation agent used the disposable copy and did not perform manual gameplay checks or a Windows build.

### Independent review · 2026-12-21

The reviewer verified the disposable Unity reports and a separate original-project automatic Edit Mode run (32/32). The compiled source checksums matched both reviewed C# files. A later automatic rerun was blocked by the open Editor and produced no result.

In memory, the reviewer ran the 20 current model cases and the 12 unchanged R01a cases against the updated model. All passed. Additional checks covered repeated identical arrangements, 235 rejected calls with immediate state comparisons and 21 fresh starts. No blocking defects were found. The reviewer recommended an A → B → A stale-snapshot case and immediate P3 state checks after each rejected callback. Both were addressed in the final review below.

### Student-reported verification in the original project · 2026-12-21

- **Automated Edit Mode** — The student ran the full suite and reported 32/32 passed. The existing diagnostic from `RejectedInventoryGrantDoesNotAddEvidence` was expected.
- **Manual Prototype regression · R01-07** — The student reported that all gameplay checks passed, including movement, dialogue, inspection, travel, measurement, notebook, completion and Replay. No unexpected Console errors or warnings occurred during gameplay.

Prototype Replay exercised the existing scene reload. Automated model tests and the disposable Play Mode probe cover R01b draft persistence and fresh-run isolation. Redesigned Replay integration remains in R10 and Windows route verification in R11.

### Final review and verification · 2026-12-21

**PASS** — All R01b model criteria and applicable R01 regressions passed. No review findings remain. The student approved both test improvements. Only Edit Mode tests changed during the corrections.

- **Identical values** — The new P2 test records A → B → A. The first snapshot cannot authorize a write or completion. The latest snapshot can complete the puzzle.
- **Immediate rejection checks** — The P3 test checks draft identity, copied values and story state immediately after each rejected write or completion.

Unity 6000.3.28f1 recompiled the original project successfully (exit 0). The agent used the running Editor's Pipeline. Both improved tests passed in both runs. Each suite had zero failed, skipped or inconclusive cases.

| Editor command | Result |
| --- | --- |
| `unity command --project-path C:/UnityProjects/Repaired-Repo test run --mode EditMode --filter Repaired.Tests.EditMode.ChapterRunStateTests --async-tests true` | 21/21 passed (12 R01a and 9 R01b) |
| `unity command --project-path C:/UnityProjects/Repaired-Repo test run --mode EditMode --async-tests true` | 33/33 passed (21 run-state and 12 legacy) |
| `unity command --project-path C:/UnityProjects/Repaired-Repo test status --detail full` | Both runs completed |
| `unity command --project-path C:/UnityProjects/Repaired-Repo console status` and `console get` | One expected error from `RejectedInventoryGrantDoesNotAddEvidence`, zero warnings |

The automatic duplicate batch run was blocked because the project was open in Unity. It produced no additional result. The Editor and project lock stayed intact.

The follow-up review in the same session confirmed that the compiled sources matched the reviewed files. The runtime and Prototype were unchanged by the test corrections. The student's earlier manual Prototype verification and the disposable Play Mode probe remain separate evidence. Neither was repeated for these test-only changes.

### Handoff

After approval and authorization, use one dedicated branch and one PR for R01b. Draft the session log before independent review in a fresh Codex session where available. Record the base and exact changed files including the log, findings and any blocked or unrun checks. Obtain approval for fixes, rerun affected checks and repeat review.

The student reviews, manually verifies, completes her log fields, commits and pushes. Compare the committed and pushed changes with the reviewed snapshot and re-review additions. Obtain separate explicit PR approval. The student reviews and merges. Confirm the merge before starting another task or recording completion in a subsequent authorized change.
