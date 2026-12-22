# R02 · Dialogue and Puzzle Handoff task plan

- **Specification** — [Spec 14 · Dialogue and Puzzle Handoff](../Specs/14-DialogueAndPuzzleHandoff.md)
- **Backlog item and milestone** — [Must · linear speech bubbles, contextual revisits and direct handoffs](../Backlog.md), [R02 · redesigned chapter integration](02-RepairedRedesignMigration.md#redesign-roadmap). Depends on [R01](03-RunStateAndObjectives.md).
- **Student approval** — The student approved the five documentation paths on 2026-12-21 and all 15 Spec 14 criteria and the sequential R02a → R02b → R02c plan on 2026-12-22. Only the documentation handoff is authorized. All three implementation tasks remain planned.
- **Open decisions** — The player controls are settled. Exact story text, individual puzzle entry points beyond the R01 contract, scene placement and production audio remain with their later tasks.
- **Historical planning baseline · 2026-12-21** — Local `main` and `origin/main` were both at `f4a6078b7a894cf8594090d6d841c72d71d7bd3c`. R00, R01a and R01b are merged. Preserve the pre-existing untracked `.vsconfig`. Recheck status, base and task authorization before each branch.
- **Revalidation · 2026-12-22** — Local `main` and `origin/main` matched at `7bf3c0c56ad9c5155b3f3a23311d0ba7475c092c`. PR #7 changed the Stop hook, its tests and documentation, and the Dev Log. The shared input, Prototype and R01 code and tests were unchanged.

## Shared boundaries

Use the existing [PlayerInteraction](../../Assets/Scripts/Interaction/PlayerInteraction.cs) and `IInteractable` for nearest eligible E dispatch. [HorizontalMovement](../../Assets/Scripts/HorizontalMovement.cs) owns horizontal velocity. Both components already expose `SetInputBlocked(owner, blocked)`. Acquire and release movement and interaction locks independently with the owner overload on each. Leave their source, notebook priority and startup key guards intact.

[Prototype dialogue](../../Assets/Scripts/Dialogue/DialogueUI.cs) displays one speaker, supports cancellation and closes before its final callback. [Ivo's existing interaction](../../Assets/Scripts/Dialogue/IvoDialogueInteractable.cs) uses another E for measurement. Preserve those behaviors. Reuse the project's uGUI controls, new Input System event handling, validation and owner cleanup patterns in a separate presenter. Do not run the Prototype scene builder or setup commands.

The presenter needs only ordered lines, speaker anchors, player references, a camera and a completion action. Keep the caller responsible for selecting content and reporting the appropriate event to [ChapterRunState](../../Assets/Scripts/Progression/RunState/ChapterRunState.cs). Give each opening a distinct identity. Check that identity, the run, milestone and intended destination before accepting a callback. No global manager, new input map, graph editor, assembly migration or shared puzzle engine. Leave `PrototypeProgress`, `Inventory`, R01, legacy tests, saved scenes, packages and build settings unchanged.

### Reusable test setup

For each task use the same small **unsaved Play Mode fixture** in the Editor or a disposable project copy. Use a 2D camera, ground, a player with the existing movement and interaction components, two distinguishable speaker anchors, an NPC trigger, a nearby doorway and another eligible object. Include a prompt, temporary objective for layout checks, one EventSystem with `InputSystemUIInputModule` and the proposed dialogue prefab. Use brief, clearly marked test content. No real shop, story or puzzle is needed.

Use Unity Editor operations or Editor tooling for the prefab and temporary objects. Record setup and teardown steps for student reproduction. Discard the fixture, temporary scripts and their metadata after checks. Restore test devices and input settings, remove temporary listeners and verify the saved project diff. Keep the authored prefab and retained Edit Mode tests. Never save a fixture over Prototype.

## R02a — Read and close a conversation

- **Goal** — Start a conversation with E, follow alternating speakers and finish with a fixed, clickable Continue button while the world stays blocked.
- **Scope** — Add the small presenter and line data under `Assets/Scripts/Dialogue/Chapter/`, a reusable `Assets/Prefabs/Dialogue/ChapterDialogue.prefab` and `Assets/Tests/EditMode/ChapterDialogueTests.cs` with corresponding Unity metadata. Use a test caller for the NPC. Author the bubble and button through the Editor. Use complete lines in this first isolated slice. R02b adds reveal and sound. R02c adds run-aware handoff.
- **Dependencies** — Merged R01, approved specification and plan, explicit R02a implementation authorization.
- **Proposed branch** — `codex/r02a-speaker-bubbles`
- **Completion status** — Planned

| Acceptance criterion | Verification method | Status and evidence |
| --- | --- | --- |
| R02-01 · entry | Play Mode. Approach from both sides, swap nearest NPC and door, test a tie, inactive NPC and out-of-range E. Match prompt to the sole action. Hold E across entry and retry opening. Expect one exchange at line one. | Not run |
| R02-02, R02-03 · speakers and fit | Edit Mode. Assert the supplied line order and speaker changes. Play Mode at 1280×720. Use NPC → NPC → Celestia → NPC, a single line, wrapped text and a split turn. Move anchors and camera, including left and right margins. Check one simple placeholder bubble with a pointer toward the current speaker even at the edges, legible contrast, complete text, clear faces and objective, and a stationary bottom-center button. Capture both edges and review the NPC-led exchange. | Not run |
| R02-04 · completed lines | Edit Mode. Count advances and final callbacks, including duplicate notifications and reopening. Play Mode. Click with the mouse and try holding, clicking outside, E, Esc, Enter and Space, including after focusing Continue. Require a fresh mouse press on Continue. Verify that keyboard submission and repeated notifications for one click cannot advance another line or finish twice. | Not run |
| R02-05, R02-06 · controls | Play Mode. Open while walking. Try A, D, Left, Right, doors and objects. Check hidden prompt, zero horizontal velocity and continuing gravity in a falling fixture. Hold D and E through close. Separately press E on the closing frame in both input orders. D resumes, E needs release and a fresh press. Repeat with an independent owner on movement alone, interaction alone and both. Release each separately. | Not run |
| R02-07 · invalid or interrupted | Edit Mode and Play Mode. Try empty lists, whitespace, missing references and duplicate opens. Disable or destroy the presenter or current anchor mid-line and before finish. Expect a single diagnostic for invalid setup, no unintended finish, no residual locks or listeners and clean re-entry at line one. | Not run |
| R02-15 · baseline | Run the shared checks below for R02a. | Not run |

## R02b — Reveal words and play temporary speech sounds

- **Goal** — Let the player read at the chosen pace or reveal the current bubble instantly without losing the next one.
- **Scope** — Extend the R02a presenter, prefab and retained tests. Add one short original synthetic clip clearly named as a placeholder under `Assets/Audio/Placeholders/` with its metadata. Use one local audio source, slight speaker pitch offsets and private serialized pacing and volume controls. Record the placeholder's origin and replacement in HA04. No song, mixer system, final voices or puzzle work.
- **Dependencies** — R02a merged and confirmed on updated main, explicit R02b authorization.
- **Proposed branch** — `codex/r02b-word-reveal-and-sound`
- **Completion status** — Planned

| Acceptance criterion | Verification method | Status and evidence |
| --- | --- | --- |
| R02-08 · timing | Edit Mode. Step elapsed time deterministically, including an uneven frame. Check word order, punctuation, contractions, spacing, one-word lines and the finished wait. Play Mode. Start near four words per second, check a twelve-word line takes about three seconds, then wait and confirm no auto-advance. Inspect stable wrapping at 1280×720. | Not run |
| R02-09, R02-04 · two clicks | Edit Mode and Play Mode. Click early, midway and at the last word on first, middle and final bubbles. Capture reveal state at pointer-down. Press during reveal and release after the last timed word. The reveal click leaves the same complete line and zero finishes. A new click advances once. Repeat with natural completion, a held mouse from before opening and duplicate same-click callbacks. | Not run |
| R02-10 · sound | Count timed cues and inspect the placeholder label, speaker offsets and absence of queued cues after instant reveal. Listen in Play Mode with both speakers. Confirm quiet distinct pitches, no overlapping burst or looping during waits, and silence on interruption and close. Disconnect the clip temporarily and verify text and controls still work. Verify transfer silence in R02c. | Not run |
| R02-01–07, R02-15 · regressions | Repeat R02a with timed reveal, including disable mid-reveal, independent owners and held inputs. Check no previous words or sounds leak into re-entry. Run the shared checks. | Not run |

## R02c — Transfer directly to an eligible puzzle

- **Goal** — Finish one conversation, enter the intended puzzle without a second interaction, and resume unfinished work safely on a later visit.
- **Scope** — Add a narrow handoff path under `Assets/Scripts/Dialogue/Chapter/` and retained `Assets/Tests/EditMode/ChapterDialogueHandoffTests.cs` with metadata. Use a caller-supplied guarded finish and panel-open action. Test with the real run and an instrumented stand-in only. Do not wire chapter NPCs, implement a puzzle, change R01 or move story decisions into the bubble.
- **Dependencies** — R02b merged and confirmed on updated main, [Spec 13](../Specs/13-RunStateAndObjectives.md) and explicit R02c authorization.
- **Proposed branch** — `codex/r02c-puzzle-handoff`
- **Completion status** — Planned

### Test routes

Drive a fresh run through existing named events in order. Use the route setup pattern in [ChapterRunStateTests](../../Assets/Tests/EditMode/ChapterRunStateTests.cs). Only test setup or the stand-in simulates puzzle success. No dialogue action validates, solves or awards a puzzle.

| Fixture starting point | Final Continue | Expected outcome |
| --- | --- | --- |
| Fresh run, opening conversation, no destination | `TryFinishMaraIntroduction()` | Bird inspection becomes eligible. No panel opens. The repair shop exit stays locked. |
| After P1, `AwaitingIvoIntroduction` | `TryFinishIvoIntroduction()` | Open `GearTest` once. Objective becomes `TestGearTrain`. No component awarded. |
| After P4, `AwaitingElinConnectorHandoff` | `TryFinishElinConnectorHandoff()` | Only now open `CircuitRepair`. Objective becomes `RepairCircuit`. Existing connectors remain available. |
| Revisit to the NPC linked to an eligible unfinished attempt | Short owner line, no repeated finish event | Open only the linked puzzle and read its current `GetDraft` result, including no draft before the first edit. |

| Acceptance criterion | Verification method | Status and evidence |
| --- | --- | --- |
| R02-11 · accepted finish | Edit Mode and Play Mode. For each route count finish calls and opens. Verify zero on reveal, interruption and waiting. On a fresh final click check the named result, exact `IsPuzzleEligible` and `IsPuzzleComplete` queries, objective and expected panel count. Assert no extra E or world frame. | Not run |
| R02-12, R02-05, R02-06, R02-09, R02-10 · transfer | Trace both incoming locks being held before either outgoing release. Check ownership during transfer and after close, including an independent owner on each input. In Play Mode hold D, E and Esc, position a test control beneath Continue and vary update order. Expect no horizontal step, prompt flash, travel, click-through, inherited dismissal or speech. Fresh panel input works. Close, disable and repeat with separate external locks. | Not run |
| R02-13 · context | Test an early visit, then the required exchange. Repeat without the early visit and compare essential information and progress. Visit an unrelated NPC with a P2 draft. Expect no panel, story change or draft change. After test completion, revisit the original NPC and expect context only, no repeated event or award. | Not run |
| R02-13 · resume | Edit Mode and Play Mode. Close the stand-in before edits and revisit. Record two changes with `TryRecordDraft` using the current snapshot, withhold success, close, switch temporary roots and recreate the receiver. Revisit via a short line. Compare the latest snapshot and `CopyValues()`. Complete through the test caller with the latest snapshot. | Not run |
| R02-14 · rejected or stale | Edit Mode. Test wrong ID, early or rejected finish, duplicate callback while still eligible and late P4 during P3. Interrupt and reopen at the same milestone, then deliver the old finish. Repeat across a fresh run. Compare all Spec 13 story queries, draft identity and contents immediately after each rejection. Neither the current exchange nor the new run may be affected. | Not run |
| R02-14 · receiver failure | Edit Mode and Play Mode. Remove the receiver before finish and expect no event. Separately fail the open after acceptance and one acquired lock. Expect one diagnostic, the accepted state intact, no leaked locks and successful retry via a short revisit. | Not run |
| R02-01–10, R02-15 · regressions | Repeat ordinary conversations and the reveal, sound and owner checks without a destination. Run the shared checks. | Not run |

## Required evidence for each task

| Check | Method and expected result | Status and evidence |
| --- | --- | --- |
| Compilation and Edit Mode | Recompile with Unity 6000.3.28f1. Use the existing `Repaired.EditMode.Tests` assembly, direct R01 references and the existing test-side reflection approach for `Assembly-CSharp` where needed. Run targeted cases and the full suite. Preserve all 21 R01 and 12 legacy cases present at planning. Record actual totals, failures, skips and inconclusive results. | Not run |
| R02-15 · Prototype at 1280×720 | Compare the saved scene, Prototype and R01 scripts and tests, and build settings to the task base. Prototype stays first. In Play Mode check A/D and arrows, opposing directions, walls, no jump, nearest E and N+E priority. Cancel Mara via Close/Esc, then accept. Retry diagnosis. Traverse all four doors, check one active root, return spawns and objective continuity. Finish Ivo's introduction, use fresh E, try 10 then 12, confirm one linkage and clue through revisit, report and Replay. Verify fresh objective, empty parts and notebook, closed panels and held-key safeguards. | Not run |
| Console and evidence | Inspect compiler output and Console after import, tests, Play Mode and cleanup. Distinguish expected validation diagnostics and the legacy `RejectedInventoryGrantDoesNotAddEvidence` error from unexpected errors or warnings. Record commands, outputs, manual Editor actions, environment and limitations separately from student reports and earlier evidence. | Not run |
| Later integration | Recheck real conversations, anchor placement and real panels in R04–R09. R10 wires Replay. R11 verifies two complete Windows runs before separately approved cutover. HA04 replaces placeholder audio. A fixture or Prototype run cannot establish these results. | Deferred |

## Approval and handoff

Use `codex/r02-planning-and-documentation` for Spec 14, Plan 04, the [spec index](../Specs/README.md), the R01b merge status in [Plan 03](03-RunStateAndObjectives.md) and the reconciled [Dev Log](../DevLog.md), including Session 38. Keep the five files unstaged for student review. After independent review and verification of any later edits, the student will make one documentation-only commit, `docs: finalize R02 planning and verification records`. Exclude `.vsconfig`, hooks, Unity assets, gameplay code and project settings.

After the documentation PR merges, confirm the merge and obtain explicit authorization for R02a. Start each later task only after the preceding task merges and the student authorizes the next one. Use its own branch and PR. Include task evidence in this plan and draft its Dev Log entry before review. Seek renewed approval for scope or behavior changes. Request independent review in a fresh session where available, record the base and exact changed paths and contents including additions and log, and flag any unavailable checks. Fix only approved findings, rerun affected checks and repeat review.

The student verifies manually, completes her log fields, commits and pushes. Compare the committed and pushed changes with the review record and re-review additions before requesting explicit PR approval. The student reviews and merges. Confirm the merge and record completion in a subsequent authorized change before proceeding from updated main.
