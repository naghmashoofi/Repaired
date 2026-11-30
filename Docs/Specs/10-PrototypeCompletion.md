# Prototype completion

## Goal

Clearly end the Lesson 7 vertical slice after the player reports the replacement linkage to Mara and provide a reliable way to play the loop again.

## Acceptance criteria

1. END-1 - Given the player is at ReturnToMara and has the Replacement Linkage, when the player confirms Report back on Mara's final line, dialogue closes and a Prototype Complete screen appears.
2. END-2 - Given the completion screen is visible, when the player reads it, it summarizes the completed loop: diagnosed the bird, measured the linkage, obtained the part, and reported back.
3. END-3 - Given the completion screen is visible, when movement, interaction, or puzzle input is attempted, the world state does not change behind the screen.
4. END-4 - Given Replay Prototype is chosen, when the restart completes, the player returns to the initial Repair Shop state with AwaitingRequest, an empty inventory, unsolved puzzles, and no stale UI.
5. END-5 - Given Quit is chosen in a Windows build, when the action completes, the application exits normally.
6. END-6 - Given completion is reached in the Unity Editor, when the player views the screen, Quit is hidden and Replay is available.
7. END-7 - Given the prototype has been replayed, when the full loop is completed again, no duplicate objects, callbacks, rewards, or Console errors appear.

## Edge cases

- The completion screen cannot appear before the ReturnToMara stage and inventory requirement are both satisfied.
- Repeated final-conversation input cannot open multiple completion screens.
- Replay restores all location roots and the player spawn deterministically.

## Examples

- Heading: Prototype Complete.
- Summary: You diagnosed the bird, measured a replacement linkage with Ivo, and reported the result to Mara.

## Out of scope

- The bakery epilogue, final credits, save data, achievements, release notes, and the HA03 main menu flow.

## Next implementation slice: Report to Mara and replay the prototype

### Goal and baseline

Close the HA02 Explore → Investigate → Solve → Report loop. This delivers the HA02 portion of the backlog's ending-screen Must. The spec index already calls for Replay and Quit. The full Main Menu flow, Mara's final decision and the bakery epilogue remain in HA03.

At `508c3b1`, PrototypeProgress ends at ReturnToMara after awarding Inventory.Item.ReplacementLinkage. Mara still gives the inspection reminder at every stage after acceptance. Spec 06 defines Complete, which needs runtime support. The dated preparation and CLAUDE architecture notes predate the current progression, inventory, dialogue and puzzle components. Spec 08 records baseline measurement evidence.

### Proposed dialogue and behavior

Use the existing **[E] Talk to Mara** prompt and nearest eligible target selection. One fresh E opens dialogue. Click **Continue** once per intermediate line.

| Stage | Mara's lines | Final action |
|---|---|---|
| AwaitingRequest | “This mechanical bird is very dear to me, but its wing no longer moves.” → “Could you take a look and find out what is wrong?” → “I've left it here in the shop for you to inspect.” | **Accept request** sets InspectBird. |
| InspectBird | “The bird is here in the shop whenever you're ready to take a look.” | **Finish** closes. |
| VisitIvo | “A bent linkage. Could Ivo help you find a replacement? Try his workshop across the street.” | **Finish** closes. |
| MeasureLinkage | “Ivo has a reference linkage. Take its measurement so he can match the replacement.” | **Finish** closes. |
| ReturnToMara without the linkage | “I still need the replacement linkage for your report. Check with Ivo at his workshop.” | **Finish** closes. This covers inconsistent state, since the normal reward path grants the part before advancing the stage. |
| ReturnToMara with the linkage | “So the bent linkage is what stopped the wing. I see Ivo found a replacement.” → “Thank you for checking the bird and bringing back the part. I'm glad we know what's wrong.” | **Report back** submits the report. |
| Complete | The completion screen owns input. | **Replay Prototype** or **Quit** on the completion screen. |

The final **Report back** click queues DialogueUI's existing deferred finish callback. Close or Esc cancels on either line and wins against confirmation in the same frame. Reopening starts at line one. At commit time PrototypeProgress rechecks ReturnToMara and Inventory.Contains(ReplacementLinkage). Only a successful check advances to Complete. Travelling, opening dialogue and clicking Continue leave the stage and inventory intact. Wrong-stage, missing-part and repeated callbacks cannot complete. If the part disappears after the dialogue opens, the next conversation gives the missing-part reminder. Validate completion UI wiring before committing so an unavailable overlay leaves the report retryable.

The linkage stays in inventory for the completed session. Mara acknowledges the report and the part. Replay empties inventory.

Dialogue blocks horizontal movement and world interaction through its existing owner-scoped locks. Vertical physics continue. Close restores ordinary movement, and E held through closing requires release and a fresh press. On success, close dialogue and show the completion modal within the same finish operation. The modal owns both locks, hides the interaction prompt and intercepts clicks over the world and HUD. Esc, E and puzzle input leave it open.

At 1280×720 show **Prototype Complete** and “You diagnosed the bird's bent linkage, measured a reference linkage with Ivo, received a Replacement Linkage, and reported back to Mara.” Show **Replay Prototype**, plus **Quit** in the Windows player. Hide Quit in the Unity Editor.

### Replay and edge cases

- Replay reloads the saved Prototype by explicit scene path in Single mode. Guard against duplicate loads. Disable the completion buttons during loading and keep the modal's locks until unload. If the load cannot start, keep the screen visible, show a short retry message and re-enable the buttons.
- Fresh scene instances restore AwaitingRequest and **Talk to Mara**, **Parts: none**, all three bird areas unexamined, no selected fault, and clean dialogue and puzzle state. Measurement remains locked until the player diagnoses the bird and finishes Ivo's introduction again. Dialogue, inspection, diagnosis, measurement and completion panels start closed.
- LocationManager starts at its configured Repair Shop **Initial Spawn**, with the Repair Shop label, exactly one active location root and velocity cleared at placement. Scene reload recreates interaction candidates, input actions and lock owners. Suppress E and any movement key held across loading until each is released, then accept fresh input through the existing Input System owners.
- Cancellation and teardown release only the panel's own locks. Repeated Report back and Replay clicks produce one transition and one load, respectively.

### Slice acceptance criteria and verification

| ID | Given | When | Then | Status |
|---|---|---|---|---|
| END-1 | Each stage through ReturnToMara | Tap E at Mara. On the valid return, click Continue, then Report back | Dialogue matches the stage. Continue preserves ReturnToMara. Report back advances once to Complete, closes dialogue and opens one screen with the part retained. | Not run |
| END-8 | ReturnToMara without the item, or a pre-return stage with the item | Talk to Mara, then invoke the guarded report in a fixture. Separately remove the item after opening valid dialogue and click Report back | Each invalid attempt preserves the stage and inventory and leaves completion closed. Re-entry gives the appropriate reminder. | Not run |
| END-9 | Valid report dialogue open | Cancel each line with Close and Esc. Test same-frame cancellation and confirmation in both orders. Hold E through Close, then release and press E. Separately repeat a successful confirmation callback | Cancellation preserves Return to Mara and the linkage. Re-entry requires fresh E and starts at line one. Repeated confirmation gives one transition and screen. | Not run |
| END-2 | Complete at 1280×720 | Read the title, summary and controls | Readable without clipping. The summary describes diagnosis, measurement, receipt and report. | Not run |
| END-3 | Completion screen open | Try all movement bindings, E, Esc, puzzle input and clicks through the overlay | No horizontal movement, world activation, travel or change to stage or inventory. The screen stays open. | Not run |
| END-4 | First run complete | Click Replay repeatedly with E and a direction held. Release and use fresh input. Accept, inspect the bird and visit Ivo early | One reload. Repair Shop is the only active root, at its initial spawn with velocity reset at placement. The HUD reads Talk to Mara and Parts: none. Panels start closed, held input is ignored until released, diagnosis has three unexamined areas with no selection or feedback, and early measurement stays locked. | Not run |
| END-5 | Windows executable, Prototype entry scene | Complete the route and click Quit | Application exits normally. | Deferred to Windows-build milestone |
| END-6 | Editor Play Mode, completion visible | Check the controls and choose Replay Prototype | Quit is hidden. Replay works in Play Mode without exception. | Not run |
| END-7 | Replay completed | Complete the full route again | One reward and one completion. No duplicate objects or callbacks, errors or warnings. | Not run |
| END-10 | Fresh session | Visit bird and Ivo early. Cancel then accept Mara's request. Submit a fault before examining all areas, then submit casing and spring after examining all three. Close and reopen, then choose wing linkage. Cancel then finish Ivo's introduction. Try blank, letters, 10 and 14, then 12. Revisit the solved bird and Ivo's read-only measurement, then report | Early gates name the next task. Wrong answers preserve progress and allow retry. Clues persist until Replay, drafts clear on reopen, correct answers advance once and 12 yields one linkage. Solved revisits grant nothing. The report is reachable. | Not run |
| END-11 | Existing world and modals | Test A/D, arrows, opposing directions, release, walls and Space. Use all four doors. Try out-of-range E, overlap from both sides, exact tie, held E and Close/Esc with a second input owner. Open dialogue while falling | Movement and collisions work with no jump. Travel activates one root and preserves stage, clues and inventory. One nearest eligible target responds per fresh press. Modal close preserves the second owner's block and dialogue preserves vertical physics. | Not run |
| Compilation | Runtime changes imported | Wait for Unity compilation and inspect Console | Zero new compiler errors or warnings. | Not run |
| Play Mode Console | Deliberate fixture diagnostics cleared | Run the full route twice via Replay and inspect Console | Zero errors or warnings in normal play. | Not run |
| Windows loop | Prototype configured as entry scene at packaging | Repeat the route, retries, cancellation and Replay in the executable | Same behavior as the Editor. SampleScene currently precedes Prototype in build settings. | Deferred to Windows-build milestone |

END-1 through END-7 retain the original commitments. END-5 is deferred and END-6 is exercised through Editor-safe presentation. The new checks address DIA-5, INV-5/6, PRO-6 and FED-7 and extend PRO-1/7/8 through report and Replay. Earlier feature test evidence remains in its original specs.

### Implementation handoff

1. Extend `PrototypeProgress.cs` with the guarded Complete transition using the existing Inventory reference. Update `DialogueInteractable.cs` with the Mara branches. Reuse `DialogueUI.cs` and its deferred finish path. Checkpoint — only a valid uncancelled report commits once, with the item retained.
2. Add a completion UI controller under Assets/Scripts. It owns presentation, serialized panel and button references, owner-scoped locks and Replay/Quit. Wire it through the Unity Editor in the existing Prototype scene with its Canvas and Input System EventSystem. Place the controller outside location roots and start the overlay hidden. Preserve doors and spawns. Checkpoint — success opens a readable overlay with no world input during handoff.
3. Connect Replay to the guarded scene reload. Reuse existing Awake/Start initialization, LocationManager and the input owners in `PlayerInteraction.cs` and `HorizontalMovement.cs`. Checkpoint — from the starting spawn, a fresh press works and a key held through loading cannot act until released. Wire Quit for the Windows player and leave build entry changes to packaging.
4. Run the Editor checks and record compilation, Play Mode and Console evidence, including two full runs connected by Replay.

Use the saved scene for the normal route. In a disposable Play Mode probe, remove the item after the normal award and again after opening the valid report. In a separate run seed the item before ReturnToMara. Use the probe to deliver same-frame actions in both orders and duplicate callbacks. Restart Play Mode between invalid-state variants. Duplicate Mara only during Play Mode for overlap and ties, and move only the duplicate beside the shop doorway for the mixed-target check. Acquire and release a second input owner around dialogue cancellation and use a falling player within Mara's trigger for the vertical check. Discard Play Mode changes, remove probe files and metadata, and verify original doors and spawns, one Mara, one completion overlay and no test fixtures in the saved scene.

### Out of scope for this slice

Installing the linkage, later puzzles, Mara's final decision, the bakery epilogue, full menus, notebook, saves, Windows packaging and executable verification.

### Implementation and verification · 2026-11-30

Implemented after review. The Unity Editor saved the existing Prototype with the completion overlay, Replay/Quit controls and Mara's completion reference. PrototypeProgress owns the guarded transition, DialogueUI still handles cancellation, and Replay loads a fresh Prototype session. The linkage remains visible in the inventory readout for the completed run.

| Check | Actual result and remaining coverage |
|---|---|
| Compilation and Edit Mode | Unity reported completed compilation with no compiler errors. The existing PrototypeSceneIsImported smoke test passed, 1 of 1. |
| END-1, END-3, END-6 through END-9 | The automated Play Mode route verified Mara's stage-specific reminders, report confirmation, missing part at entry and at commit, item present in the wrong stage, Close and synthetic Esc on the first report line and competing with final confirmation in both orders, duplicate rejection, item retention, the exclusive completion screen, hidden Editor Quit, and blocked E, D and Esc on the screen. |
| END-4 and END-7 | Two full routes ran through the saved scene with one Replay load between them. The new session had the initial horizontal spawn position, Repair Shop root, Talk to Mara, empty inventory, cleared clues, selection, input and feedback, closed panels, no stale locks, and early Ivo gating. Synthetic E and D were held across reload and blocked near Mara. Releasing and pressing them again restored movement and interaction. The second run awarded one linkage and completed once. |
| END-10 and END-11 | Partial automated regression coverage. The probe used interactable and button callbacks for the normal route, including all four doors, early Ivo, incomplete and wrong diagnosis, measurement retry at 10 cm and success at 12 cm. The full physical-input and targeting regression remains a manual check. |
| Play Mode diagnostics | The expanded two-run probe passed 134 checks and captured zero Unity warnings or errors during the route. |
| Saved scene | Unity's scene validator passed for three roots, four trigger doorways, destination spawns, player interaction and the enabled Prototype build entry. After leaving Play Mode, the saved scene had one Mara, one completion controller, an initially hidden overlay and no probe object. The probe script and metadata were removed. |
| END-5 and Windows loop | Pending the Windows-build milestone. |

The verification records here supersede the pre-implementation status in the earlier matrix.

### Student-reported Play Mode passes at 1280×720

| Criteria | Student-reported result |
|---|---|
| END-10, END-11 (normal route) | A wrong measurement could be retried with the correct answer. The Replacement Linkage and Return to Mara objective survived travel. |
| END-9 | Close and Esc cancelled Mara's report without losing progress. Reopening began at line one. |
| END-1, END-2, END-3 | Report back opened a readable completion screen. Movement, E and Esc were blocked. |
| END-4 | Replay while holding E+D blocked both keys until release. The initial spawn, Talk to Mara, empty inventory, cleared diagnosis clues and locked measurement access were restored. |
| END-7 and Play Mode Console | A second full run after Replay reached Prototype Complete. The Console showed zero errors and warnings. |

### HA02 packaging regression · 2026-11-30

- **END-10:** A fresh Editor Play Mode callback run passed the early bird and Ivo gates, Mara cancellation and acceptance, incomplete diagnosis, both wrong faults, retained clues and cleared selection on reopen, correct diagnosis, Ivo cancellation and finish, blank and letter submissions, 10 and 14 cm feedback, cleared measurement draft on reopen, the 12 cm reward, both solved revisits and the final report. Measurement values were injected into the input field and submitted through the button callback. Specs 07–08 retain earlier typing and UI evidence.
- **END-11:** The same run exercised all four doorway callbacks, checked the active location and state retention through the route, and verified that Close preserved a second owner's movement and interaction locks. A direct dialogue callback preserved downward velocity, and gravity continued with the panel open. This packaging run leaves physical movement, walls, Space, E range, overlap and tie targeting, held E, and Esc with a second owner to prior Editor evidence or a future rerun. Specs 03, 04, 07 and 08 contain earlier results.
- The temporary probe reported 33 passing assertions and zero warnings or errors during the run.
- Unity built the Windows x86_64 player successfully with Prototype at build index 0.
- **Student-reported Windows results:** The executable started directly in the Repair Shop with **Talk to Mara** and **Parts: none**. The full loop passed, including submitting **10** before **12**, receiving one Replacement Linkage and reaching **Prototype Complete**. Text, ruler and buttons were readable without clipping. Replay reset the session, the second full run succeeded, and Quit closed the game normally (END-5). The test resolution and Windows Player log remain unverified. See [HA02 preparation](HA02-Preparation.md#executable-verification-checklist--student-reported).

### Manual checklist at 1280×720

1. Start from the Repair Shop spawn. Accept Mara's request, examine the bird, visit Ivo, try 10 and then 12, and return through the street. Check that the objective and single linkage survive the doors.
2. On Mara's report, use Close and Esc on separate attempts. Reopen with a fresh E press and confirm the first line, the retained part and **Return to Mara**. Click **Report back** on the final line.
3. Read the completion heading, summary and **Replay Prototype** at 1280×720. Try walking, E and Esc behind the screen. Confirm Quit is hidden in the Editor.
4. Click Replay while holding E and a movement key. Check the initial shop spawn, **Talk to Mara**, **Parts: none**, cleared clues and early Ivo gate. Release the keys, complete the loop again, and check the Console.
