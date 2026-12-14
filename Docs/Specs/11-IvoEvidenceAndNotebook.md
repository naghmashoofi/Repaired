# Ivo’s evidence and the minimal notebook

## Goal

At the end of Ivo’s linkage measurement, learn that Lina had worked on the mechanical bird and be able to reread that clue while exploring. This Lesson 10 slice completes the repair-history reveal deferred by [spec 08](08-LinkageMeasurementPuzzle.md) and delivers the first entry in the backlog’s shared notebook. It fits between Solve and Report. The bird diagnosis retains its existing panel observations under [spec 07](07-BirdDiagnosisPuzzle.md).

The [HLD](../HLD.md) links the bird investigation to the story of a grieving mother and her daughter. The [backlog](../Backlog.md) says the measurement reveals Lina’s earlier repairs and assigns her notes to a later puzzle. The existing specs and dialogue establish the bent wing linkage and Ivo’s reference measurement. They give no details about which part Lina repaired, when, or how Ivo knows. The student approved the wording below on 2026-12-07.

## Acceptance criteria

1. **NB-1 — Open and read.** Given a playable session with no other panel open, when the player presses **N**, one notebook opens with the same current objective as the HUD and the collected chapter clues. On a fresh run it shows **Talk to Mara** and **No clues collected yet.** Reopening after a stage change shows the updated objective. At 1280×720 the title, objective, clue or empty message, and **Close** fit and are readable.
2. **NB-2 — Close and restore controls.** Given the notebook is open, when the player presses **N**, presses **Esc**, or clicks **Close**, it closes and restores ordinary control. While open, A/D and arrows cannot move the player horizontally. E cannot talk, inspect, or travel, and the world prompt is hidden. Gravity still applies. Holding E through closing requires release and a fresh press to interact. One held N press changes the panel once.
3. **NB-3 — Modal input.** Given dialogue, inspection, diagnosis, measurement, or completion is open, when the player presses **N**, that UI remains in control. The notebook never stacks with those UIs. A press that closes another panel and a simultaneous N press must leave the notebook closed. A simultaneous exploration E/N press gives priority to opening the notebook. Closing or disabling the notebook releases only its own locks.
4. **NB-4 — Award and reveal.** Given Ivo has enabled measurement, when the player submits the correct value and the existing linkage grant succeeds, the solved view shows the measured length, the existing receipt, and Ivo’s reveal. The game records exactly one clue, awards exactly one Replacement Linkage, and advances to **Return to Mara** in that same successful handoff. Closing the solved view immediately leaves the clue available in the notebook. The existing **View measurement** action still reopens the solved ruler.
5. **NB-5 — Reject and retry safely.** Given an early visit, an incomplete or wrong diagnosis, or an invalid or wrong measurement, when the player tries to advance, existing guidance or feedback remains available and chapter clues, inventory, and stage are preserved. A rejected linkage grant records no clue. Given a successful handoff, repeated submission or solved revisits leave one clue, one part, and the correct stage.
6. **NB-6 — Persist while exploring.** Given the clue is earned, when the player closes and reopens the notebook and travels Workshop → Street → Shop → Street → Workshop, it still contains the same single entry. The current objective and linkage survive travel, and the existing E prompts and destination spawns remain usable when the notebook closes.
7. **NB-7 — Report and replay.** Given the linkage and clue are collected, when the player completes Mara’s existing report, **Prototype Complete** still opens and the completion screen keeps its existing actions. When the player chooses Replay, a fresh session starts at the initial shop spawn with **Talk to Mara**, empty inventory, an empty closed notebook, and locked measurement access. A fresh N press can open the empty notebook. Holding N through Replay does not open it. A second run can earn exactly one clue and one linkage again.

## Edge cases

- Key clues by a stable ID in shared chapter state owned by `PrototypeProgress`. Use the existing guarded award as the acquisition point. Keep unique linkage ownership with `Inventory`. Repeat UI views read the result without granting it.
- Keep the notebook outside the location roots. Derive both objective displays from the same progression source. Replay reloads the scene and creates fresh state.
- The only shared clue in this slice is earned after successful measurement. The current route offers no attempt at an unsolved puzzle after that grant. Verify failures before acquisition and preservation under a rejected repeat or out-of-stage call after acquisition. Existing bird observations still survive wrong diagnosis answers.
- Reuse the existing Input System, Canvas, and owner-based movement and interaction locks. Avoid new pause behavior. Resolve same-frame input explicitly so behavior does not depend on callback order.

## Examples

- **Success dialogue, displayed as Ivo’s text** — “Lina did some repair work on this bird before.”
- **Notebook entry** — **Lina’s earlier repairs** — “Ivo said Lina had repaired the mechanical bird before.”
- After a wrong **10** cm answer, retry with **12** cm. Read Ivo’s line together with the receipt. Close the solved view, open the notebook to read the clue under **Return to Mara**, and review it again back at the shop.

## Out of scope

Spring selection, Lina’s spring notes, parcel investigation, stand assembly, additional interiors, later story and ending, menus, save/continue, item selection or use, notebook tabs or editing, migrating diagnosis observations, art and audio polish.
