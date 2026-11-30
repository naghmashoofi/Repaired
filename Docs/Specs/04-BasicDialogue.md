# Basic dialogue

## Goal

Deliver the shortened authored conversations that introduce the request, direct the player to Ivo, and close the prototype loop.

## Acceptance criteria

1. DIA-1 - Given a new session in the Repair Shop, when the player talks to Mara, a short authored conversation explains that the mechanical bird is broken and asks the player to inspect it.
2. DIA-2 - Given Mara's opening conversation reaches its final line, when the player continues, the request is accepted and the active objective becomes Inspect the bird.
3. DIA-3 - Given the bird has not been diagnosed, when the player talks to Ivo, he does not grant a linkage and tells the player that a measurement is needed.
4. DIA-4 - Given the bird is diagnosed, when the player talks to Ivo, the conversation introduces the linkage measurement puzzle.
5. DIA-5 - Given the replacement linkage is in the inventory, when the player talks to Mara, the report conversation plays and advances to prototype completion.
6. DIA-6 - Given a conversation is open, when Continue is chosen, exactly one line advances; after the final line the panel closes or launches the specified next step.
7. DIA-7 - Given dialogue is open, when movement and world interaction input are attempted, the player cannot move or activate objects behind the panel.

## Edge cases

- Talking to a character again at the same stage repeats a short stage-appropriate line without advancing twice.
- The final Mara conversation cannot complete without the replacement linkage.
- Empty or missing dialogue content reports a clear development error instead of leaving an uncloseable panel.

## Examples

- Opening: Mara asks whether the repairer can find why the bird's wing will not move.
- After diagnosis: Ivo asks for the linkage length before selecting a replacement.
- Return: Mara acknowledges the identified fault and replacement part; the prototype then ends.

## Out of scope

- Dialogue choices, portraits, voice acting, typewriter effects, localization, large branches, and live AI-generated dialogue.

## Next implementation slice: Talk to Mara and accept the repair request

Approved and implemented · 2026-11-26

### Goal and scope

Start the HA02 investigation in the Repair Shop. This covers the opening of the backlog Must for authored dialogue. The player explores the shop, accepts the request and gets the first investigation objective. Diagnosis, solving and reporting follow in later slices.

### Proposed conversation and progression

Place one labeled Mara placeholder and trigger under the Repair Shop root. Choose the placement in the Editor so the normal range is clear of the spawn, bird and doorway. Keep their existing positions. A new session starts at AwaitingRequest with the objective **Talk to Mara**. When Mara is the nearest eligible target, her prompt is **[E] Talk to Mara**. A fresh E press opens the first line.

1. “This mechanical bird is very dear to me, but its wing no longer moves.”
2. “Could you take a look and find out what is wrong?”
3. “I've left it here in the shop for you to inspect.”

Show Mara's name and one complete line at a time. Mouse-click **Continue** to advance once. On line three, the button becomes **Accept request**. Clicking it closes the panel, advances AwaitingRequest to InspectBird once and updates the objective to **Inspect the bird**. The objective is visible during exploration. Acceptance grants no item and launches no puzzle.

**Close** or **Esc** cancels on any line, including the last. Cancellation takes priority if both actions arrive in the same frame. The opening restarts at line one until accepted. While the panel is open, hide the world prompt and block horizontal movement and world interaction through the existing owner-based APIs. Preserve vertical physics. Close releases the dialogue owner's blocks. Held movement can resume. E held through close requires release and a fresh press. Disable UI button navigation as in inspection so keyboard Submit cannot advance a line.

After acceptance, Mara says, “The bird is here in the shop whenever you're ready to take a look.” **Finish**, **Close** and **Esc** dismiss this reminder. Travel within the session preserves the stage, objective and available conversation. A fresh session resets to AwaitingRequest.

### Edge cases and exclusions

Keep one modal open at a time. Reject duplicate dialogue opens and opens while inspection is active. Esc closes the active panel. Preserve the selector's existing candidate order for exact-distance ties. If Mara is disabled mid-conversation, the current lines remain available and the panel is closeable. Disabling or destroying the dialogue controller releases its blocks without accepting. Invalid content or missing required references prevents opening and logs one clear development error per attempt. A missing speaker name falls back to Mara.

Spec 03's existing bird observation remains available in both stages. The locked example in spec 06 applies to the future diagnosis interaction in spec 07. Visiting Ivo early still allows travel. Defer Ivo dialogue, diagnosis, measurement, inventory, notebook, later transitions, report, completion, replay UI, pause and persistent saves.

### Slice acceptance criteria and verification

| ID | Given | When | Then | Status |
|---|---|---|---|---|
| MDT-1 | Mara enabled, panels closed | Enter and leave her trigger, then tap E outside | Talk prompt appears in range and clears on exit. No distant dialogue | Student-reported pass for prompt exit and out-of-range E. Agent smoke observed the in-range prompt |
| MDT-2 | Mara is the nearest eligible target | Press and hold E for two seconds | One panel opens with Mara's name, line one and controls | Student-reported pass for opening and held/repeated E |
| MDT-3 | Opening at line one | Click Continue twice, then Accept request | One line per click. Only acceptance closes and sets InspectBird and Inspect the bird | Student-reported pass for line advance and objective change. Agent smoke verified stage |
| MDT-4 | Opening on each line | Close and reopen with the mouse, then repeat using Esc. Send Esc and acceptance in the same frame in a disposable UI check | AwaitingRequest and Talk to Mara persist. Re-entry starts on line one | Student-reported pass for Close/Esc on all three lines and restart at line one. Agent probes passed same-frame Close and Esc |
| MDT-5 | Dialogue open, including while D was held on entry | Hold each movement key and press E repeatedly | Horizontal motion stops, prompt hides, and world objects stay inactive. In a temporary airborne check, dialogue leaves vertical physics active | Student-reported pass for movement bindings, held movement on entry, prompt hiding and world-interaction blocking. Agent Play Mode probe passed vertical physics |
| MDT-6 | Dialogue open with E and D held | Click Close, keep both held, then release and tap E | Movement resumes. Held E cannot activate. Fresh E can. A disposable second owner retains its block until released | Student-reported pass for held E and D across Close and fresh E. Agent probe passed independent owner blocks |
| MDT-7 | Overlapping eligible targets | Approach from both sides and tap E. Repeat from an equal distance and with a panel open | Only the nearest target activates, with one winner on a tie. Panels never stack | Student-reported pass for NPC overlap, exact tie, bird overlap, doorway overlap and cleanup |
| MDT-8 | Disposable invalid content and lifecycle variants | Try empty dialogue, whitespace and missing required references. Separately disable Mara, then test disabling or destroying the UI while open | Invalid opens log one error and leave control available. Mara's removal leaves the panel closeable. UI teardown releases control without acceptance | Agent Play Mode probe passed all listed variants |
| MDT-9 | Before and after acceptance | Travel Shop → Street → Ivo → Street → Shop and revisit Mara. Stop and restart Play Mode | One active location, same objective and appropriate conversation after travel. Fresh session starts closed at Talk to Mara | Student-reported pass for travel, exactly one active location after every transition, and reset |
| MDT-10 | Game view at 1280×720 | Read every opening and reminder line and button. Check the Console after normal use | Complete readable text and controls. No new feature-related errors or warnings | Student-reported pass at 1280×720 with zero Console errors and warnings |
| MDT-11 | Request accepted | Revisit Mara and dismiss the reminder twice. Submit acceptance again through a disposable harness | Same reminder, stage and objective, with no extra advancement or item | Student-reported pass for two consecutive reminder dismissals with the objective unchanged. Agent smoke passed direct duplicate rejection |
| MDT-12 | Before and after acceptance | Inspect the bird and close it | Existing observation appears. Stage and objective stay the same | Student-reported pass before and after acceptance |
| Movement regression | Panels closed | Test A/D, arrows, both directions together, release, walls and Space | Existing movement, collisions and no jump | Student-reported pass for all listed checks |
| Compilation | After implementation | Wait for Unity import and compilation, then inspect Console | No new compiler errors or warnings | Unity import observed. Standalone compile passed with CS0649 warnings. CLI hook unavailable |
| Windows build | Prototype configured as entry scene | Run the opening, cancellation, acceptance, travel and reset checks in the executable | Same behavior as the Editor | Pending for the HA02 prototype build milestone |
| DIA-3 to DIA-5 | Future integration | Verify Ivo talks and Mara's report after the required systems exist | Correct stage-dependent behavior | Deferred pending diagnosis, measurement, inventory and completion |

DIA-1, DIA-2 and the opening portions of DIA-6 and DIA-7 are covered. PRO-2 is covered. PRO-1, PRO-7, PRO-8 and INT-6 have partial coverage through initial stage, duplicate acceptance, travel and dialogue blocking. Inventory, other transitions and other modal types need their own coverage.

### Dependencies and implementation handoff

- Existing runtime interfaces include IInteractable, PlayerInteraction, InteractionPromptUI, HorizontalMovement, InspectionPanelUI and LocationManager. Editor setup uses InputSystemUIInputModule. Verify scene wiring in the Editor. Spec 03 records student-reported inspection checks and pending edge/Console checks.
- Proposed Assets/Scripts/Progression/PrototypeProgress.cs owns the guarded transition and derived objective. Place the owner outside location roots. Reject repeated or out-of-stage submissions. Keep stage ownership centralized and initialize it for each session.
- Proposed Assets/Scripts/Dialogue/DialogueInteractable.cs stores the authored opening and reminder, speaker, trigger availability and UI/progression references. Select the conversation from the current stage and submit acceptance only when the opening completes. Reuse PlayerInteraction's E action.
- Proposed Assets/Scripts/Dialogue/DialogueUI.cs owns the panel, speaker and line fields, Continue and Close buttons, transient line index, modal references and an Esc action in the new Input System. Use distinct completion and cancellation paths.

1. Add the minimal progression prerequisite. Checkpoint — Talk to Mara initially, Inspect the bird after one acceptance, no change on repeat.
2. Add the dialogue scripts and let Unity import them. Checkpoint — clean compilation and distinct advance, cancel and acceptance actions.
3. Wire Mara, the initially hidden panel and the objective label into the existing Prototype scene through the Unity Editor. Reuse its EventSystem. Checkpoint — E opens the intended conversation, cancellation preserves the starting objective, and acceptance updates it. Use additive Editor operations and preserve the evolved scene.
4. Run the verification table and record results. The student reviews and commits each working step.

### Temporary setup and restoration

In Play Mode, duplicate Mara as Test Mara with a distinct opening line. Move the duplicate into overlapping range with Mara, then to the same position for a tie. Move only Test Mara beside the bird and then the shop doorway for mixed-target checks. Record actual positions during execution. Restart Play Mode between variants. For the vertical check, raise the player within Mara's trigger height during Play Mode and observe the Rigidbody2D while opening as the player falls.

Use a disposable harness for simultaneous cancel/accept, duplicate submission and second-owner blocking. For owner isolation, acquire a second owner block while dialogue is open, close dialogue, check that the remaining owner still blocks, then release that block. Apply invalid serialized data and lifecycle changes only in Play Mode. Clear deliberate configuration errors before checking the Console after valid interactions.

After testing, discard Play Mode edits and remove disposable harnesses. Verify the authored scene has one Mara, one bird, original bird and door positions, one initially hidden dialogue panel and no test fixtures.

### Review notes

The earlier presentation-only draft deferred acceptance. This revision brings forward the first progression transition to deliver the requested slice. The dated preparation and index notes describe the earlier order. The wording, explicit Accept request action, reminder and continued access to the existing bird observation are proposals for review. See the implementation verification record below for observed results.

### Editor setup and handoff

Prototype already has Mara wired and saved. To apply the setup to a clean copy of the inspection baseline, open Prototype by itself in Unity 6000.3.28f1, stop Play Mode, save existing edits, then choose **Repaired → Add Mara Dialogue to Prototype**. Review the new Mara under Repair Shop, the root Prototype Progress, and the Objective, Dialogue UI and inactive Dialogue Overlay under Prototype UI. Save the scene. The command rejects duplicate setup. The existing Prototype builder recreates the scene.

For the normal manual pass, use a focused 1280×720 Game view. Inspect the bird before talking, cancel the opening on the last line, then reopen and accept. Read the reminder, inspect the bird again, take all four doors and check the reminder and objective after travel. Stop and start Play Mode to check the reset. Use the verification table and temporary setup above for the held-key, overlap, teardown, invalid-data and modal-owner checks.

### Implementation verification · 2026-11-26

The table above records current coverage. The agent smoke run and the student manual report are recorded separately below.

- Unity imported the scripts and ran the additive scene setup. Standalone Roslyn compilation also passed against the installed Unity assemblies, with CS0649 warnings for Inspector-wired fields.
- Play Mode smoke coverage for MDT-1 and MDT-2 included the proximity prompt and opening on a queued E state through the real Input System. A temporary runtime player position was used.
- A disposable probe verified three authored lines, the button callbacks, one-time acceptance and the objective swap (MDT-3). It invoked Accept and Close in the same frame and verified cancellation and reopening at line one (MDT-4). It verified duplicate rejection, the repeat line and queued Esc closing it (MDT-11).
- After an accepted session, stopping and restarting Play Mode showed Talk to Mara with the panel closed (reset portion of MDT-9). The successful smoke run showed zero Console errors and warnings. The first probe attempt was rejected because it was under Editor. The corrected probe ran successfully and both the probe and its metadata were removed.
- The agent smoke run left the full manual route, inspection regression, readability and remaining edge checks for later verification. The compile and EditMode hooks could not connect to an Editor Pipeline and the test CLI reported the project open without producing a report. The interactive Editor was available for the checks above.

### Student-reported Play Mode results · 2026-11-26

The student reported successful opening and one-line Continue clicks, dialogue movement blocking, final-line Close and Esc cancellation with restart at line one, and acceptance changing the objective to Inspect the bird. Bird inspection worked in both stages, and Mara's reminder and Finish worked after acceptance. Travel preserved both unaccepted and accepted stages. Restarting Play Mode returned to Talk to Mara with the panel closed. Held and repeated E did not duplicate opening, advance dialogue or activate world interactions. Readability passed at 1280×720. The student reported zero Console errors and zero warnings.

The status column records the reported checks and agent evidence. Later story integrations remain deferred.

The student also reported MDT-7 passed. Mara and Test Mara each activated when nearest. Mara won the exact tie, the prompt matched, and one panel opened. The bird and Test Mara each activated when nearest, and dialogue blocked inspection and doorway travel. The doorway worked when nearest after closing dialogue. Stopping Play Mode removed Test Mara and preserved the original objects.

The student reported that the prompt disappeared outside Mara's range and E left dialogue closed at Talk to Mara (MDT-1). Close and Esc both worked on lines one and two, preserved Talk to Mara, and reopened from line one (MDT-4).

### Agent technical verification · 2026-11-26

A disposable Play Mode probe passed same-frame Esc and acceptance in both event orders using the Input System (MDT-4). Closing dialogue released its own entries from both input-lock sets and preserved the second owner's entries until released (MDT-6). Empty and whitespace dialogue and each of nine missing DialogueUI references produced one expected error per attempt without locking controls (MDT-8). Disabling Mara left the panel closeable. Disabling and destroying the controller with acceptance pending closed the overlay, released both locks and kept the stage at AwaitingRequest. The run showed 11 intentional validation errors, zero warnings and no failed assertions. The entries were cleared after testing. Play Mode was stopped, the probe and its metadata were removed, and the saved Prototype had the same timestamp and file size.

The student reported the remaining dialogue movement and held E+D checks passed (MDT-5 and MDT-6). The manual airborne attempt was inconclusive because the player landed before dialogue opened.

A separate agent Play Mode probe opened Mara dialogue through DialogueInteractable while the player was already falling. Opening preserved vertical velocity immediately. Over the next two physics steps, Rigidbody2D Y went from -0.282 to -0.381 and vertical velocity from -1.589 to -2.766 units/s with dialogue still open. The probe passed MDT-5 vertical physics with zero Console errors and warnings. Play Mode was stopped and the probe and its metadata were removed. The saved Prototype timestamp and size were unchanged.

### Final student-reported Editor checks

Exactly one location root was active after every transition (MDT-9). Mara's reminder opened and closed with Finish twice in succession, and the objective stayed Inspect the bird (MDT-11). With the panels closed, A/D and arrows, opposing directions, stopping on release, both walls and Space with no jumping passed the movement regression. The student reported zero Console errors and warnings. Windows executable verification remains pending for the HA02 prototype build milestone.

## Next implementation slice: Ivo's workshop conversation

Approved and implemented · 2026-11-29. The existing Mara test evidence above applies to the opening slice. Spec 08 defines the new verification cases.

### Proposed dialogue and actions

| Stage | Text placed in Ivo's conversation | Final action |
|---|---|---|
| AwaitingRequest | “I need a measurement to match a linkage. Talk to Mara at the repair shop first.” | Finish closes and preserves Talk to Mara. |
| InspectBird | “I need a measurement to match a linkage. Check the bird first so we know which part to measure.” | Finish closes and preserves Inspect the bird. |
| VisitIvo | “A bent wing linkage? I have a reference linkage you can measure.” Then “Finish this conversation, then interact with me again to open the reference. Read where its far end meets the ruler.” | Finish enables measurement, closes dialogue and sets Measure the reference linkage. |
| MeasureLinkage | Fresh E at Ivo opens the reference directly with the prompt “Measure linkage”. | Close or Esc returns to the workshop. |
| ReturnToMara | “You've got the replacement linkage. Take it back to Mara.” | View measurement opens the read-only ruler summary. Close or Esc dismisses either panel. |

Ivo is the only interaction target added, so the player can finish the conversation, walk away and return, or press E again to measure. Close or Esc before the first Finish preserves VisitIvo and keeps measurement locked. Reopening starts the introduction at line one. Once Finish enables measurement, access persists when leaving and returning to the workshop. Cancel wins over Finish or View measurement in the same frame. Use Continue one line at a time.

### Implementation handoff

Add a stage-aware Ivo interactable under the existing Ivo Workshop root. The existing DialogueInteractable is Mara-specific. Extend DialogueUI's current final-action path to support the Ivo labels and actions while preserving Mara's Accept request and Finish behavior and deferred cancellation priority. For View measurement, close the dialogue before opening the summary and keep world input blocked through the handoff. Spec 08 covers DIA-3, DIA-4 and the Ivo portions of DIA-6 and DIA-7. DIA-5 remains deferred to the report and completion slice. Existing Ivo rows marked deferred above are historical.
