# Linkage measurement puzzle

## Goal

Give the player a short practical number-entry puzzle that uses the diagnosed part and awards the replacement linkage needed to report back.

## Puzzle content

The placeholder reference linkage begins at the zero mark and ends at the 12 centimetre mark. The accepted answer is 12. This value is prototype content and should remain configurable in one serialized field.

## Acceptance criteria

1. MEA-1 - Given the bird is diagnosed and Ivo's measurement conversation has played, when the puzzle opens, a readable ruler reference, numeric input, unit label, Submit, and Close controls are visible.
2. MEA-2 - Given the reference starts at zero and ends at 12 centimetres, when the player enters 12 and submits, the puzzle confirms the measurement.
3. MEA-3 - Given the player enters an incorrect number, when Submit is chosen, the puzzle gives a useful retry message, remains open, and does not change progression or inventory.
4. MEA-4 - Given the field is empty or contains unsupported characters, when Submit is chosen, the puzzle asks for a number and no exception or Console error occurs.
5. MEA-5 - Given the correct answer is submitted for the first time, when the result is processed, exactly one Replacement Linkage is added and the objective becomes Return to Mara.
6. MEA-6 - Given the puzzle is already solved, when it is opened again, it shows the correct measurement and solved status but grants no additional item.
7. MEA-7 - Given the puzzle is closed before solving, when it is reopened, the player can make another attempt without lost progress or duplicated UI.

## Edge cases

- Leading or trailing spaces around 12 are accepted after trimming.
- Leading zeroes are accepted, so 012 is equivalent to 12. Decimal and signed values are rejected.
- The answer is compared as a parsed number, not as an untrimmed display string.

## Examples

- Input 10: The linkage would be too short; measure from the zero mark to the far end.
- Input 14: The linkage would be too long; check the end mark again.
- Input 12: Correct. Ivo provides the replacement linkage.

## Out of scope

- Dragging ruler handles, unit conversion, random measurements, multiple component sizes, inventory selection, and animated assembly.

## Next implementation slice: Measure Ivo's reference and receive one linkage

Approved and implemented · 2026-11-29. This HA02 slice covers Explore, Investigate and Solve for the Linkage measurement backlog item. It ends at Return to Mara. The report, completion and replay belong to the following slice.

### Proposed fixture and player flow

- Visit Ivo through Village Street. Before diagnosis, his reminder points to the current task. After diagnosis, Finish on his instruction enables measurement. Fresh E at Ivo opens the reference. See spec 04 for authored lines.
- Show a side-on silhouette against a horizontal ruler with visible end edges, evenly spaced centimetre ticks and readable numbers. The near edge aligns with zero. The player traces the far edge to the scale and types the length into the field labelled cm. Use the single serialized answer (12 by default) for validation, ruler generation and far-edge geometry. The authored answer must be 1 through 30 cm inclusive to keep the diagram legible. Align both edges with the zero and answer ticks for every supported value. Keep the scale and instructions visible during retries.
- Trim the entry and accept digits representing a nonnegative whole number from 0 through 2,147,483,647 inclusive. Accept 012 and padded 12. Empty input, letters, decimals, signs and overflow show “Enter a whole number in centimetres.” Smaller and larger valid numbers show “Too short” and “Too long” respectively and refer the player back to the far edge. Keep the entry editable, clear feedback on edit and allow unlimited tries.
- After the guarded grant succeeds, show “Measured: 12 cm” and “Received: Replacement Linkage”, hide the input and Submit, and keep Close. On revisits, Ivo's View measurement action opens the read-only ruler and measured length. The receipt appears only on the successful submission.
- Close or Esc clears draft input and errors. Measurement stays unlocked through closure and travel. Cancel wins over same-frame Submit. Process at most one submission per frame. Modal owners use the existing horizontal and world-input locks, hide the prompt and preserve vertical physics. A fresh E opens the selected target. E inside a panel does not advance dialogue or submit.

### Implementation handoff

The saved Prototype has the workshop root and doors, shared Canvas and Input System EventSystem. Progression currently ends at VisitIvo, and later stages already route bird inspection to its solved view. Inventory, Ivo's interaction, and the measurement panel are new. The dated setup documents predate some existing code. The backlog's Lina repair-history reveal, the HLD's broader item-use and chapter-ending scope, later puzzles, menus and notebook stay outside this slice.

1. Build spec 05's inventory prerequisite. Add Inventory.cs and its shared item ID under Assets/Scripts/Inventory. Wire a non-modal readout outside the location roots. Checkpoint — adding the ID twice in a fixture produces one visible item, including after travel, and a fresh session starts empty.
2. Extend PrototypeProgress.cs and DialogueUI.cs, and add the Ivo interactable. Checkpoint — early dialogue preserves the stage, and only finishing the diagnosed conversation enables measurement.
3. Add a local LinkageMeasurementUI.cs under Assets/Scripts/Puzzles. Give it serialized panel, ruler, entry, feedback, button, progression and modal-control references. Wire the Ivo placeholder, Ivo trigger and hidden panel additively in the existing Prototype scene through the Unity Editor. Use the existing Canvas and EventSystem. The original builder recreates the scene. Checkpoint — the normal route yields one visible part and Return to Mara.
4. Run the acceptance matrix and record compilation, Play Mode and Windows results independently.

### Slice acceptance criteria and verification

| ID | Given | When | Then | Status |
|---|---|---|---|---|
| IVO-1 | Fresh session, then after accepting Mara's request | Visit Ivo via the street in each stage | Each reminder names the next task. The objective and empty inventory persist. Measurement stays locked | Automated gate and travel checks passed |
| IVO-2 | Bird diagnosed and Ivo in range | E, Continue, then cancel with Close or Esc. Reopen and Finish. Test same-frame Cancel and Finish in both orders | Cancel preserves VisitIvo and re-entry starts on line one. Only uncancelled Finish changes the objective. Fresh E opens measurement after leaving and returning to the workshop | Automated introduction, E/Esc, cancel and travel checks passed |
| IVO-3 | Measurement unlocked | Open at 1280×720 and read both edges, scale, cm label and controls. In a separate Play Mode fixture set the answer to 17 before opening | The default diagram reads as 12 cm without clipping or reliance on color. The fixture aligns the far edge at tick 17 and accepts 17 | Automated 12, 17 and 18 cm alignment checks passed. Student-reported readability passed |
| IVO-4 | Measurement open | Submit empty text, spaces, letters, 12.5, -12, +12 and 2147483648. Submit 10 and 14 twice each, then edit | Format errors ask for a whole number. Wrong numbers give directional feedback. Editing clears feedback. Stage and inventory stay fixed | Automated parser and feedback checks passed. Student-reported typing, Backspace and 10/14 feedback passed |
| IVO-5 | Wrong attempt made | Close, reopen, make another attempt, press Esc, travel away and back, then reopen | Measurement remains available. Input opens blank and stale feedback clears | Automated cancellation, clean reopen and unlocked travel passed |
| IVO-6 | Unsolved puzzle in three fresh sessions | Submit 12, padded 12 and 012 respectively. Repeat successful clicks and repeat the progression call in a fixture | Each run shows one receipt and adds one visible item. Return to Mara appears immediately and persists on repeat | Student-reported plain 12 passed. Automated padded 12 and 012 each passed in a fresh session |
| IVO-7 | Linkage received | Close and take all four doors. Check the bird summary at the shop and open Ivo's solved conversation and View measurement twice | One active location per transition. One part and Return to Mara persist. Ivo shows the read-only length without another receipt | Automated all-door persistence, bird summary and read-only revisit passed |
| IVO-8 | Ivo, a doorway and the relevant panels available | Check out-of-range E, overlap from both sides and at a tie, then try each movement binding and E inside each panel. Hold E through Close, release and press again. Test same-frame Cancel and Submit in both orders, a second input owner, UI teardown and an airborne opening | Only one nearest eligible target activates on a fresh press. Modal input blocks horizontal motion and world actions. Gravity and the second owner's lock continue. Cancel defeats Submit. Teardown releases the panel's own locks | Automated E/Esc, secondary lock, velocity and teardown passed. Follow-up Play Mode probe passed out-of-range, Ivo/door overlap and ties, and held E through Close |
| IVO-9 | One failed attempt, then a separate successful session | Stop and restart Play Mode from each state | Initial Shop spawn, Talk to Mara, empty inventory, cleared bird clues and closed panels. Ivo gates measurement again | Automated fresh-session reset after success passed. Student reported reset of spawn, objective, inventory and panels. Follow-up Play Mode probe passed reset directly after a wrong answer |
| IVO-10 | Missing inventory reference or prematurely seeded item in a fixture | Submit the correct value in MeasureLinkage | A clear diagnostic appears. The panel can close. No receipt, extra item or stage advancement occurs | Both automated failure fixtures passed with the expected diagnostics |
| Editor regression | Normal Play Mode at 1280×720 | Retest Mara cancellation, acceptance and reminder, bird observation and diagnosis, door travel, movement bindings, opposing directions, release, walls and Space. Inspect Console | Existing behavior works, new text and controls are readable, and normal use produces zero errors and warnings | Automated Mara, diagnosis and doorway callbacks passed. Student-reported movement, stopping, walls, no jump and clean Console passed |
| Compilation | New code imported | Inspect Unity Console after compilation | No new compiler errors or warnings | Unity imported successfully. Compiler status clear |
| Windows | Prototype configured as entry scene | Repeat early visit, diagnosis, retries, receipt, travel and fresh launch in the executable | Same results as the Editor | Pending for the HA02 Windows build |
| Report and replay | Report and completion implemented | Report to Mara and use Replay | Completion checks the item and Replay resets the session | Deferred pending report and spec 10 |

Covers MEA-1 through MEA-7, DIA-3/4 and PRO-4/5. Extends DIA-6/7, PRO-1/7/8 and FED-1 through FED-6 to this slice, with inventory coverage listed in spec 05. FED-7 needs the full report loop.

### Temporary setup and restoration

Use the saved Prototype for the normal route. During Play Mode, duplicate Ivo as Test Ivo with a distinct early line, overlap the two triggers, then match their transforms for the tie. Move only the copy beside the workshop exit to check the mixed overlap. Raise the player within the Ivo trigger to check continued vertical velocity at opening and over two physics steps. Use disposable probes for same-frame input, duplicate completion, second-owner and invalid inventory variants. Discard Play Mode edits and remove probes and their metadata. Confirm the saved scene has the original doors, one Ivo, one measurement overlay and no fixtures. Clear deliberate diagnostics before checking the normal Console.

### Existing bird summary integration

At the diagnosis baseline, BirdDiagnosisUI appended the same Visit Ivo instruction in every diagnosed stage. The read-only summary now directs the player to measure with Ivo or return to Mara according to the current stage.

### Implementation and automated verification · 2026-11-29

The saved Prototype includes Ivo, the parts readout and a hidden measurement panel. The Editor setup used the existing scene and UI. Play Mode derives the ruler geometry and accepted measurement from the same displayed value. If the configured value changes during an unsolved attempt, the open panel keeps validating the value it depicts. Reopening redraws it from the current configuration.

- Unity imported the runtime and Editor scripts. The existing Edit Mode smoke test PrototypeSceneIsImported passed (1 of 1).
- A disposable probe ran 93 assertions in Play Mode against the saved scene. It used interactable and UI callbacks to check Mara's cancellation, acceptance and reminder, bird diagnosis, both early Ivo reminders, cancel and restart on the introduction, all four doors, persistence of measurement access, ruler alignment at 12, numeric boundaries, retry feedback, one reward, a read-only revisit and modal disable/owner cleanup. Unity's live Console reported zero errors and warnings after that run.
- A second Play Mode probe passed fresh-session reset, queued new Input System E/Esc, cancel versus Submit in both orders, vertical velocity preservation, and lock cleanup on destroy. It checked the configured 17 cm solution and a redraw to 18 cm. Missing inventory and an already-seeded item both kept the objective at measurement and produced one expected Console error each. No warnings appeared in that run.

### Student-reported Play Mode results · 2026-11-30

- IVO-1/2 and IVO-5 — Ivo's dialogue gates, cancellation and restart passed. Finish unlocked measurement through travel. Closing cleared the draft and feedback.
- IVO-3/4 and IVO-6/7 — Text and ruler were readable at 1280×720. Typing and Backspace worked. Entering 10 and 14 gave the matching short/long hints and no reward. Entering 12 granted exactly one Replacement Linkage and set Return to Mara. Travel preserved both, and View measurement was read-only with no duplicate reward.
- IVO-8/9 and Editor regression — Movement was blocked while measuring and Esc restored it. Restart reset the spawn, objective, inventory and panels. Closed-panel movement, stopping, wall collisions and no jumping passed. The Console showed zero errors and warnings.

Report, completion and Replay remain deferred. Windows-build verification remains pending.

The saved scene was inspected on 2026-11-30. It contains one Ivo, inventory, measurement controller and overlay, and no named probe or test Ivo. Git's tracked and untracked file lists contained no probe or fixture files.

### Follow-up automated Play Mode verification · 2026-11-30

- IVO-8 passed. The probe used queued new Input System E events and simulated 2D trigger contacts. Outside range there was no selected target and E did not open dialogue. With the workshop exit temporarily moved into Ivo's range, the nearer target activated on each side and only the selected target activated at equal distance. Holding E through Close did not reopen measurement. Releasing E left it closed and a fresh press reopened it.
- IVO-9 passed. After submitting 10 and seeing Too short with empty inventory, the probe left measurement open and restarted Play Mode. The next session began at the Repair Shop spawn with Talk to Mara, empty inventory and closed panels.
- IVO-6 passed. In separate fresh sessions the probe went through the request, diagnosis and Ivo introduction, put the exact values “ 12 ” and “012” into the live input field and submitted using its button callback. Each granted one Replacement Linkage and set Return to Mara. Repeating the callback and reward request gave no second item. The Unity Console showed zero errors and warnings in both sessions.

Exited Play Mode, restored the temporary input and physics settings, and removed the probe. The saved Prototype scene had the same SHA-256 before and after. Windows-build verification remains pending.
