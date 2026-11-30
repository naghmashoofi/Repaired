# Feedback and safe retries

## Goal

Make every prototype mistake understandable and reversible so the investigation cannot be lost or permanently blocked.

## Acceptance criteria

1. FED-1 - Given the player submits an incorrect puzzle answer, when feedback appears, it states what to reconsider and provides an immediate way to try again.
2. FED-2 - Given an incorrect answer occurs, when state is checked, no collected item, inspected clue, solved flag, or story stage is removed.
3. FED-3 - Given an interaction is locked by progression, when the player attempts it, a short message names the required next action instead of doing nothing.
4. FED-4 - Given a success occurs, when feedback appears, it is visually distinct through wording and an icon or label, not color alone.
5. FED-5 - Given feedback is visible, when the player closes it or makes the next valid action, it no longer blocks the relevant controls.
6. FED-6 - Given the same mistake is repeated, when feedback is shown again, no duplicate reward, panel, event subscription, or Console error is produced.
7. FED-7 - Given every documented wrong answer and early interaction is tested, when the player resumes the intended flow, the prototype can still reach completion.

## Edge cases

- Measurement queues at most one submission per frame. Bird diagnosis handles each Submit click immediately. Repeating an incorrect diagnosis refreshes the existing feedback, and the stage guard prevents a second successful diagnosis.
- Feedback remains readable at the project's default window size.
- Closing and reopening a puzzle clears transient error text but preserves durable inspection progress.

## Examples

- Early bird inspection: Talk to Mara before beginning the repair.
- Wrong diagnosis: The spring returns normally; compare the wing linkage observation.
- Invalid measurement: “Enter a whole number in centimetres.”

## Implemented behavior and verification

This spec covers the retry behavior shared by [bird diagnosis](07-BirdDiagnosisPuzzle.md), [linkage measurement](08-LinkageMeasurementPuzzle.md), and the [route to completion](10-PrototypeCompletion.md). The checks below draw on those records.

| Criteria | Implementation and recorded evidence |
|---|---|
| FED-1, FED-2 | Submitting before all three bird areas are examined asks the player to finish examining. Casing and Spring each explain why the proposed fault is wrong. Measurement asks for a whole number for invalid input and gives “Too short” at 10 cm and “Too long” at 14 cm. The HA02 Editor callback run exercised these retries, including blank and letters, with stage and reward unchanged. Examined clues survived reopening. |
| FED-3 | Early bird inspection shows the observation and directs the player to Mara. Ivo directs the player to Mara before request acceptance and to the bird before diagnosis. The introduction must be finished to unlock measurement. Earlier Editor tests covered both Ivo reminders, and the HA02 callback run covered the early gates and cancelling and finishing the introduction. |
| FED-4 | Successful diagnosis shows “Diagnosis confirmed” and the next step. Successful measurement shows “Measured: 12 cm” and “Received: Replacement Linkage.” Those text labels convey the outcome independently of color. Editor tests reached both success states and verified the objective changes and single reward. |
| FED-5 | Changing the selected fault or examining an area clears diagnosis feedback. Editing the number clears measurement feedback. Closing and reopening clears choice or entry drafts and feedback while preserving examined clues and the active stage. Specs 07 and 08 record Editor checks of reopening, Close and Esc. The HA02 callback run checked the clean reopen for both puzzles. |
| FED-6 | Earlier Editor coverage includes repeated Casing submission and repeat reward rejection. The HA02 callback run checked both read-only solved revisits, retained the single part through report, and captured zero warnings or errors. The evidence does not include an exhaustive rapid-click or event-subscription count audit. |
| FED-7 | The END-10 Editor callback route reached completion after the early gates, both incorrect faults, invalid and wrong measurements, and solved revisits. Spec 08 records separate parser-boundary coverage. In Windows the student reported trying 10 before 12, receiving one part, reaching completion, and completing a second run after Replay. The full input matrix was not repeated in Windows. |

Earlier Editor checks recorded readability at 1280×720. The student reported readable text, ruler and buttons in the Windows executable. The executable test resolution and Player log remain unverified.

## Out of scope

- Adaptive hint systems, difficulty settings, analytics, penalties, limited lives, timers, and permanent game-over states.
