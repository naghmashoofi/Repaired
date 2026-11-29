# Bird diagnosis puzzle

## Goal

Let the player investigate the mechanical bird and identify the damaged linkage through readable observations rather than guessing.

## Acceptance criteria

1. BIR-1 - Given Mara's request is accepted, when the player inspects the bird, a diagnosis panel opens with three labeled areas: casing, spring, and wing linkage.
2. BIR-2 - Given an area has not been inspected, when the player selects it, a short observation appears and that area is marked inspected without relying on color alone.
3. BIR-3 - Given all three areas have been inspected, when the player selects the wing linkage as the fault, the puzzle confirms the diagnosis and identifies measurement as the next step.
4. BIR-4 - Given fewer than all three areas have been inspected, when the player tries to submit a diagnosis, the puzzle asks the player to finish inspecting and does not advance.
5. BIR-5 - Given the casing or spring is selected as the fault after all observations are available, when the answer is submitted, specific feedback explains why it does not match the observations and allows another attempt.
6. BIR-6 - Given the diagnosis has already been solved, when the bird is inspected again, a concise solved summary appears and progression does not advance again.
7. BIR-7 - Given the panel is closed before solving, when the player reopens it in the same session, previously inspected areas remain marked.

## Edge cases

- Submit cannot be activated with no diagnosis selected.
- Repeated selection of an area does not create duplicate observations or progression events.
- Closing the panel restores player control and hides puzzle-only input.

## Examples

- Casing observation: no crack or obstruction is visible.
- Spring observation: the spring returns normally when tested.
- Linkage observation: the rod is visibly bent and the wing stops before completing its motion.

## Out of scope

- Free-form repair simulation, physics-based disassembly, timed input, random faults, final art, and sound-dependent clues.

## Next implementation slice: Diagnose the wing linkage

Approved and implemented · 2026-11-26

### Goal and current baseline

Deliver the HA02 **Bird diagnosis puzzle** Must. The player explores the shop, investigates the bird, identifies its fault from evidence, and leaves with a reason to visit Ivo. Solving the measurement problem and reporting back to Mara follow in later slices.

Commit 61cedf2 contains bird observation, Mara dialogue, location travel, and the first progression transition. The current PrototypeProgress owns AwaitingRequest and InspectBird and updates the objective label. VisitIvo is defined in spec 06 and still needs runtime support. The earlier preparation notes and shared guidance describe an older implementation state. Prior dialogue, inspection and travel results remain in their own verification records. Diagnosis verification is recorded below.

### Proposed player sequence

| Session stage | Press E when the Mechanical Bird is the nearest eligible target |
|---|---|
| AwaitingRequest | Show the existing observation, “The mechanical bird's wing does not move freely. A closer diagnosis is needed.” Add a second line, “Talk to Mara before beginning the diagnosis.” Close or Esc returns to play. This preserves the observation while satisfying the diagnosis gate in specs 06 and 09. |
| InspectBird | Open diagnosis on the existing bird trigger. Show three labeled Examine buttons, a clue area, separate fault-choice controls, Submit and Close. Mouse clicks operate the panel. |
| VisitIvo | Open a read-only summary with Close and Esc. Show “Diagnosed: the wing linkage is bent. Visit Ivo's Workshop to measure a reference linkage.” |

Click **Examine** for each area in any order. The relevant observation appears and its button gains a visible **Examined** label. Clicking an examined area shows its observation again. Examination does not select a fault. All earlier clues remain available without relying on color.

| Area | Proposed observation | Feedback if submitted as the fault |
|---|---|---|
| Casing | “The casing has no visible crack or obstruction.” | “The casing is intact and clear. Compare how the moving parts behave.” |
| Spring | “The spring returns normally when tested.” | “The spring returns normally. Compare that with where the wing stops.” |
| Wing linkage | “The linkage rod is bent. The wing stops before it can complete its motion.” | **Diagnosis confirmed** — “The bent linkage stops the wing from moving. Visit Ivo's Workshop to measure a reference linkage.” |

Select one fault choice and click **Submit**. Submit is disabled until a choice is selected. With a choice selected and fewer than three areas examined, Submit gives **Examine all three areas before submitting**. Once all three are examined, an incorrect answer leaves the clues, selection and active objective available for an immediate retry. Changing the selection or examining an area clears transient feedback.

A correct submission changes InspectBird to VisitIvo once and updates the HUD to **Visit Ivo's Workshop**. Keep the confirmation visible in the open modal until Close or Esc, with choice and Submit controls disabled. Reopening shows the read-only summary. The player takes the existing route through Village Street. Early travel remains available and arrival does not advance progression. Mara's accepted-request reminder remains as tested.

### Controls and session state

- Keep one interaction target and collider on Mechanical Bird. Reuse PlayerInteraction's fresh E press, nearest-target selection and existing tie behavior. Keep the existing prompt.
- Diagnosis acquires its own movement and interaction blocks and hides the world prompt. It checks the existing inspection and dialogue panels before opening. Buttons use mouse input without keyboard Submit navigation. E neither submits nor operates the world behind the panel. Close or Esc releases only diagnosis's blocks, and Esc closes the active modal. Held movement can resume. Held E must be released before another interaction. Preserve vertical Rigidbody2D physics.
- Examined clues persist when closing and reopening the panel and when travelling between locations during the same session. Closing clears any unsubmitted answer selection, the current clue display and transient feedback. On reopening, examined areas stay marked and their clues can be read again. Travel preserves stage and objective. A fresh session resets all examined clues and diagnosis state.
- Treat missing required references as a configuration error before acquiring locks. Disabling or destroying the diagnosis UI releases its locks. Repeated Submit or completion requests cannot advance twice or award anything. Use explicit headings for correct and incorrect feedback.
- Defer Ivo dialogue, measuring, inventory rewards, the final report, notebook, persistent saves, replay UI, later puzzles, final art and sound. There is no item award in this slice.

### Slice acceptance criteria

1. BD-1 — Given a new session, when the bird is inspected before acceptance, the existing observation and Mara instruction appear. After accepting, the same target opens diagnosis with three examinable areas.
2. BD-2 — Given diagnosis is open, when each area is examined or re-examined, its clue appears and exactly one readable Examined marker is shown for that area. Examining leaves the fault choice unchanged.
3. BD-3 — Given no fault choice, Submit is disabled. Given a choice and fewer than three examined areas, Submit asks the player to finish examining and leaves InspectBird active.
4. BD-4 — Given all three areas are examined, when either wrong fault is submitted, its specific feedback appears, evidence stays available, and the player can retry without leaving the panel.
5. BD-5 — Given all three areas are examined, when the wing linkage is submitted, confirmation appears and the objective advances once to Visit Ivo's Workshop. Repeated submissions or revisits leave the objective and stage unchanged and give no item.
6. BD-6 — Given an unsolved attempt has clues and feedback, when the panel closes and the player travels away and back, those clues and InspectBird persist. Selection and transient feedback reset. A fresh session resets both solved and unsolved state.
7. BD-7 — Given any puzzle view is open, movement and world interaction are blocked with prompts hidden. Close/Esc restores that modal's controls safely, including held-key and independent-owner cases. A concurrent or invalid open leaves existing control ownership intact.
8. BD-8 — Given normal or overlapping trigger ranges, one fresh E activates only the matching nearest target. Early travel, all four doors, existing bird observation and Mara dialogue remain functional.
9. BD-9 — Given a 1280×720 Game view, every clue, control and feedback line is readable. Normal use produces no new Console errors or warnings.

BIR-1 through BIR-7 and PRO-3 are covered. This adds diagnosis coverage to PRO-7, PRO-8, INT-6 and FED-1 through FED-6. LOC-5 is checked for stage and diagnosis state. Full inventory and completion recovery remain later integration checks.

### Implementation handoff

1. Extend Assets/Scripts/Progression/PrototypeProgress.cs with VisitIvo and a guarded diagnosis completion request accepted only at InspectBird. Keep the derived HUD label and stage ownership here. Checkpoint — Mara still accepts once, and repeated or wrong-stage diagnosis requests do not change the objective.
2. Add Assets/Scripts/Puzzles/BirdDiagnosisUI.cs to own the three-area examined state, current selection, feedback, button wiring and modal input lifecycle. Wire progress, movement, interaction, inspection and dialogue references. Add a bird-specific route to the existing InspectableObject through a serialized diagnosis reference so the existing component remains the only interaction target. Existing generic inspectables keep their normal observation path. Checkpoint — each mode opens one panel, early/wrong attempts stay at their current stage, correct submission changes the objective.
3. Use additive Unity Editor operations in the existing Prototype scene. Add the hidden panel under Prototype UI with the existing input module, wire the existing bird and keep the controller active independently of the location roots. Keep Mara, bird and doorway transforms. The old **Build HA02 Prototype Scene** command recreates the scene. Checkpoint — all scene references are set, there is one bird trigger and each view opens through the existing E interaction.
4. Compile and run the checks below. Checkpoint — record actual evidence and discard fixtures. The student reviews and commits the working step.

### Verification plan

| ID | Setup | Action | Expected | Status |
|---|---|---|---|---|
| BD-1 | Fresh Prototype session | Inspect bird and close. Accept with Mara, then inspect the same bird | Early observation and Mara instruction first. Three areas after acceptance | Agent probe and student report cover this flow |
| BD-2 | Diagnosis open | Examine Spring, Casing, Wing linkage, then Spring again | Three distinct clues and Examined markers. Fault choice remains empty | Agent probe covered clues and markers. Student reported no duplicate marker on re-examining an area |
| BD-3 | Diagnosis open, no clues | Observe disabled Submit. Choose linkage, Submit with zero clues and again with two | Finish-examining feedback. No stage or objective change | Agent probe covered disabled Submit and a one-clue submission. Student reported zero- and two-clue submissions were blocked |
| BD-4 | All clues examined | Submit Casing twice, then Spring. Reopen each clue | Specific feedback for each wrong choice, no duplicates, all evidence retained and retry available | Student-reported pass for both wrong answers and clues remaining readable afterward. Agent probe also covered repeated Casing submission |
| BD-5 / PRO-3 | All clues examined | Choose linkage and Submit repeatedly. Close, reopen bird, then travel to Ivo and back | Confirmation, one transition to VisitIvo, correct objective and read-only summary. No further transition or item | Agent probe and student report cover this flow |
| BD-6 | Unsaved attempt with two clues and early Submit feedback | Close, take all four doors and reopen. Then restart Play Mode and accept again. Repeat reset after solving | Examined markers persist across travel without transient selection or feedback. Both reset paths start clean | Student-reported pass for close, travel, selection clearing and reset after an unsolved attempt. Agent probe verified solved-to-fresh reset and transient feedback clearing |
| BD-7 | Open diagnosis while holding movement | Try A/D and arrows and press E. Hold E through Close and test a fresh press. Repeat with Esc, airborne and with a second owner | No horizontal movement, prompt or world interaction under the modal. Falling continues and only the closing owner's input blocks are removed | Student-reported pass for movement blocking and restoration, Esc and held E. Agent probes passed gravity, owner locks, all four movement bindings, opening with D held, hidden prompt and blocked E |
| BD-7 lifecycle | Disposable Play Mode fixture | Attempt open while dialogue or inspection is active. Unwire required reference before opening. Disable controller while open | One modal, invalid setup leaves controls available, teardown closes and releases owned locks | Agent probe passed |
| BD-8 | Normal layout, then temporary overlap | Test Mara cancellation, acceptance and reminder. Travel before and after diagnosis. Press E from both sides of the overlap and at equal distance | Tested flows remain usable, one active location root and only one matching target opens. No travel behind the panel | Student reported travel with partial clues and after solving. Agent probes passed Mara cancellation, acceptance and reminder, nearest-target overlap, exact tie, blocked doorway and one active root after each transition in InspectBird and VisitIvo |
| BD-9 | Game view at 1280×720 | Read pre-request view, every clue, both wrong answers, confirmation and solved summary. Inspect Console | Readable without clipping or color-only cues. Zero new unexpected warnings or errors | Student-reported pass at 1280×720 with zero Console errors and warnings |
| Movement regression | Panels closed | Test both key pairs, opposite directions, release, both walls and Space | Existing horizontal movement, collisions and no jumping | Agent Play Mode probe passed all listed checks |
| Compilation | After implementation and Editor import | Check Unity compile result and Console | No new compile errors or warnings | Unity import and standalone compilation observed. Standalone compiler reported serialized-field warnings |
| Windows executable | HA02 packaging | Run the diagnosis and travel checks in the intended executable | Same controls, behavior and readability | Deferred to the HA02 build milestone when Prototype is the entry scene |
| Ivo and report integration | Future dialogue, measurement, inventory and completion | Finish the remaining HA02 loop after diagnosis | Stage and evidence unlock the intended next interactions | Deferred pending those systems |

For overlap checks, duplicate Mara only in Play Mode. Rename the duplicate Test Mara and use a distinct speaker label. Set its X to 1.4, leaving the existing Y and Z, and try Player X 0.55 and 0.85. The bird and Test Mara should each win when nearer. Move the duplicate to the bird's exact position for a tie with one winner. For doorway blocking, use a Play Mode-only bird trigger position at the existing Shop door position (7.2, -1.5, 0). Temporarily offset the bird slightly if needed to select it first, then verify E cannot trigger a doorway while diagnosis is open.

For the airborne and independent-owner cases, use a disposable Play Mode probe. Set downward velocity while the player is within the bird's trigger, open diagnosis after a physics step, then verify velocity is preserved at open and Y falls across the next two physics steps. Acquire a second owner block on both APIs, close diagnosis, verify the other blocks remain, then release them. Test missing references and teardown on Play Mode instances. Exit Play Mode between fixture variants, remove any disposable scripts and their metadata, and verify the saved scene has one bird, one Mara, the original four door positions and no test fixtures. Clear intentional configuration errors before the normal Console check.

### Review notes

The gate is already defined by HA02 progression. This draft keeps the pre-request observation available and adds an instruction to it. The three text choices, concise feedback, and read-only solved summary are proposed presentation for review. The implemented slice and current verification evidence are recorded below.

### Implementation and verification · 2026-11-26

The additive Unity Editor command **Repaired → Add Bird Diagnosis to Prototype** wired the saved Prototype and reused the existing bird, Canvas, Input System UI, inspection and dialogue. The command rejects duplicate setup. For normal review, open the already-wired Prototype and enter Play Mode.

- **Agent checks:** Standalone C# compilation passed against Unity 6000.3.28f1 assemblies with serialized-field CS0649 warnings. The running Unity Editor imported the code, executed the setup and saved the scene. The CLI compile hook first could not reach the Pipeline and later returned HTTP 400. The initial EditMode hook produced no report. A direct run through the connected Editor passed the existing PrototypeSceneIsImported test (1 of 1).
- **Targeted Play Mode checks:** Two full runs passed in separate sessions. The disposable probe queued new Input System E and Esc events, invoked UI button callbacks, and used the four existing doorway components for the travel route. It verified the early observation and Mara instruction, acceptance, fresh clue state, partial-submit feedback, choice clearing and clue persistence across Close and travel, both wrong answers and retries, the one-time visit objective, repeat rejection and the read-only summary after travel. The second full run started with the objective and clues reset.
- **Technical checks:** The probe verified mutual exclusion with active inspection and dialogue, held E safety after Close, horizontal blocking with continued gravity, independent-owner locks, Esc, invalid reference handling, and both disable and destroy cleanup. One error per completed run was deliberately triggered by a missing reference. No assertion failed in the completed runs. One intervening restart was stopped before its probe produced a result and is not counted. Play Mode was stopped and the disposable script and metadata were removed. The saved scene hierarchy contained one Mechanical Bird, one diagnosis controller and one overlay, with no probe or test owner.
- **Follow-up:** See the student and agent follow-up records below. Windows executable verification remains pending for the HA02 build milestone. Later story integrations remain deferred.

### Student-reported Play Mode results · 2026-11-29

At 1280×720, the student confirmed that the bird showed the original observation and Mara reminder before acceptance, and that diagnosis opened after acceptance. Early submission required examining all areas. Examined clues survived closing, reopening and travel, and closing cleared the selected answer. Both wrong answers gave feedback and preserved clues. The wing linkage solved the puzzle and changed the objective to Visit Ivo's Workshop. Revisits showed the read-only summary, including after travel. A fresh session reset the objective and examined clues. Diagnosis blocked movement and closing restored it. Esc and held-E closing worked. The UI was readable and the Console showed zero errors and zero warnings.

The student also confirmed that both zero- and two-clue submissions were blocked, re-examining an area did not duplicate its marker, clues remained readable after a wrong answer, and restarting from an unsolved attempt cleared the clues (BD-2, BD-3, BD-4 and BD-6).

### Targeted agent regression checks · 2026-11-29

Disposable Play Mode probes used queued new Input System keyboard states, the existing interaction selector and doorway triggers, and button callbacks. The first passed Mara final-line Close/Esc cancellation, reopening from line one, acceptance and the reminder with Finish. It tested opening diagnosis while D was held, blocking each movement binding, hiding the prompt and ignoring E inside the modal. Held E stayed inactive after closing until a fresh press. Both bird/Mara overlap directions and a tie passed. E could not use the nearer doorway while diagnosis was open and did use it after closing.

The existing route showed exactly one expected active root after each of the four E-driven transitions in InspectBird. A separate solved-stage-only probe set VisitIvo via PrototypeProgress and passed the same active-root assertions with the stage retained. The closed-panel regression passed A/D and arrows, opposing directions, stopping on release, Space with no jump and collisions at both walls. No gameplay assertions failed. The Console showed zero errors and warnings. One command could not reach the Editor during script reload, then the focused follow-up ran successfully. Play Mode was stopped. The temporary probe and metadata were removed and Prototype was not saved during testing.
