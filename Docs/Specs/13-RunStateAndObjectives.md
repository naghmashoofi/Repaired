# R01 · Run State and Objectives

The student approved the R01 requirements on 2026-12-15. R01a is merged. The student approved the R01b details and single active draft on 2026-12-21. See [Plan 03](../Plans/03-RunStateAndObjectives.md) for the implementation slices.

## Goal

Give each redesigned playthrough one authoritative run-state instance. Dialogue, puzzles, locations, and the objective display query that instance and report named story events. The model owns progression, internal component ownership, puzzle completion, and unfinished drafts. Future puzzle systems validate solutions before reporting completion. Prototype keeps its existing route, scene wiring, and tests.

**R01b · Puzzle Draft Persistence and Run Reset** — A player can leave an unfinished repair to investigate a clue and resume exactly where they left off. Solving it ends that attempt for the rest of the playthrough. Replay gives the player a clean start.

## Acceptance criteria

| ID | Given / When / Then |
| --- | --- |
| R01-01 | Given a fresh redesigned run, when consumers query it, then the objective ID directs the player to Mara, the repair shop exit is blocked, and component ownership, puzzle completion, and drafts are empty. After each accepted event, objective and eligibility reflect the resulting state. Draft coverage belongs to R01b. |
| R01-02 | Given the prerequisites below, when the named event is accepted, then only its specified progression and eligibility changes occur. Early, out-of-order, cancelled, or repeated events cannot consume a required conversation, unlock a future interaction, change the objective, or grant a component. |
| R01-03 | Given an eligible award or installation, when it succeeds, then component and story state change together. Early or duplicate calls leave both intact. P2 grants no component. P3 requires connectors from P4. Final assembly requires the module and Mara's presence and completes once. |
| R01-04 | Given an unfinished eligible puzzle, when an attempt fails or the player cancels, closes, travels, or revisits, then the last recorded arrangement remains available in the same run. Each puzzle's draft is independent. Draft updates do not progress the story or grant components. |
| R01-05 | Given an unfinished draft, when completion is accepted, then the draft clears while completion status, resulting progression, and applicable ownership persist. Rejected completion preserves the draft. Reopening a completed puzzle cannot restart it and repeated callbacks cannot repeat rewards or transitions. |
| R01-06 | Given a partial or completed run, when the fresh-run entry point creates a new instance, then it has the original milestone, objective and gates, with empty components, completion states, and drafts. Old callers cannot mutate the new instance. Future Replay uses this contract. |
| R01-07 | Given the merged Prototype, when its route and Replay are exercised, then movement, targeting, travel, modal controls, diagnosis, linkage, notebook, report, and reset continue to work. Preserve the existing tests and default build entry. |

| Required event | State consequence and future integration contract |
| --- | --- |
| Mara finishes the opening conversation | Enable P1. Keep the repair shop exit blocked. |
| P1 succeeds | Unlock the repair shop exit and make Ivo's required introduction available. |
| Ivo finishes his introduction | Enable P2. Future integration opens it automatically. Unfinished P2 can resume without repeating the introduction. |
| P2 succeeds | Direct the player toward Mara at the bakery. Award no component. |
| Mara begins retrieval, then completes the handoff | Block the bakery exit while retrieval is pending. The accepted handoff awards the gear assembly once and directs the player back to the bird. Starting retrieval grants nothing. |
| Gear assembly is installed | Reveal the damaged circuit board and direct the player to Elin. Early contextual visits neither disclose future details nor consume her required conversation. |
| Elin finishes her required conversation | Enable P4. Revisit can resume the unfinished combination without repeating the full conversation. |
| P4 succeeds, then Elin finishes the post-unlock handoff | Award connectors once on P4 completion. Enable P3 only after Elin's brief handoff, then open it automatically in future integration without another E press. Revisit can resume without another handoff or grant. |
| P3 succeeds, then the repaired board is installed | Make the repaired board available on accepted P3 completion. Installation reveals the final obstruction and triggers Mara's arrival with Lina's box. |
| Mara finishes the box conversation | Enable P5. Revisit can resume without repeating the full conversation. The future P5 system validates Sea → Repair tool → Sunflower, left to right. |
| P5 succeeds, then final assembly succeeds with Mara present | Award the final component once. Accept final assembly only with that component and Mara present. Expose one accepted ending transition to future playback. |

### R01b · Puzzle Draft Persistence and Run Reset

These checks refine the draft portion of R01-01 and R01-04 through R01-06. R01-02, R01-03 and R01-07 remain regression requirements.

The **draft** is the latest unfinished arrangement the puzzle reports to its own `ChapterRunState`. The run keeps it in memory for one playthrough. A future puzzle records each change it accepts, including partial and incorrect arrangements, so closing the panel requires no final save. That puzzle defines the data, which edits count, how to restore them and how to validate a solution. A failed attempt sends no success event. The run checks story eligibility on the existing named completion calls.

| ID | Given / When / Then |
| --- | --- |
| R01b-01 | Given a new run or a newly eligible puzzle with no recorded edits, when queried, then it has no draft. Reading it repeatedly creates nothing. |
| R01b-02 | Given an eligible unfinished puzzle, when it records arrangement A and then B, then only B is returned for that puzzle. Changing the caller's original data or a retrieved copy cannot change B. Recording and reading leave all story state unchanged. |
| R01b-03 | Given a recorded arrangement, when an attempt fails, the player cancels or closes, or the panel is discarded and recreated after travel and a revisit, then the same run returns the latest arrangement unchanged. The puzzle remains eligible for further edits and retries without repeating the required conversation. |
| R01b-04 | Given a locked, completed or unknown puzzle ID, when a caller tries to read or record a draft for it, then the read finds nothing and the write is rejected. Given an early, out-of-order or duplicate completion call, when the run rejects it, then all drafts and story state remain unchanged. |
| R01b-05 | Given the eligible puzzle, with or without a draft, when its named completion succeeds, then its draft is gone, completion stays true and eligibility stays false for the rest of the run. The existing event advances once, with exactly the objective, gates and component changes specified above. Revisit, repeat completion and late writes cannot restart it or repeat an award. |
| R01b-06 | Given a partial or completed run, when a fresh `ChapterRunState` is created for Replay, then it starts at `AwaitingMaraIntroduction` with `TalkToMara`, repair shop exit locked and bakery exit unlocked. No puzzle is eligible, complete or has a draft. All four components are `Unavailable` and final assembly is blocked even with Mara present. Edits or callbacks on either instance cannot affect the other. |

Here, **story state** includes milestone, objective, both exits, every puzzle's eligibility and completion, every component's status and final assembly eligibility with and without Mara.

## Edge cases

- Closing or cancelling before a required conversation finishes leaves its handoff pending. Contextual visits do not advance the story.
- Ivo is unreachable in normal gameplay before P1 because the repair shop exit is blocked. Test premature Ivo events defensively.
- Rejected completion cannot clear a draft. A late write after acceptance cannot recreate one. A caller's copy cannot silently change stored data.
- Completion stays queryable for the rest of the run. Each puzzle's future specification defines any completed-state presentation and extra data. Replay clears drafts and completion.
- Ordinary failed attempts are reversible. The run has no timer or permanent failure. Integration defines retrieval timing and physical door behavior.
- **R01b** — A player can cancel before making an edit. The puzzle still has no draft. A first-try success can advance directly. A draft alone never proves that a puzzle is solved.
- **R01b** — Only one puzzle can be eligible on this route. A callback for a different puzzle must leave the active arrangement intact, even if the callback arrives after the next panel opens.

## Examples

- After P1, the player can leave the shop and visit Ivo. P2 opens after his introduction. The player can close P2 and resume a partial arrangement without repeating the introduction.
- P4 awards connectors. An early P3 callback is rejected while Elin's handoff is pending. After the handoff, a failed P3 attempt keeps its arrangement. Accepted P3 completion clears its draft and makes the repaired board available.
- After P5, an assembly attempt while Mara is absent preserves ownership and progression. With Mara present, the accepted assembly completes once.
- **R01b example** — The player changes P4, tries an incorrect combination, closes the panel and walks back to the clock. Reopening P4 restores that combination. After P4 succeeds and Elin finishes the handoff, a delayed P4 completion leaves the player's new P3 arrangement and available connectors intact.

## Out of scope

Actual puzzles and solution validation, dialogue and input presentation, objective copy and HUD, arrival and retrieval presentation, scenes and physical door wiring, scrolling street, menus and Replay destination, audio, artwork, saves, visible inventory, and default-scene cutover.

R01b ends at the run model. Each puzzle's fields, initial layout, feedback, panel controls and completed view belong to its own specification. R10 connects Replay to a fresh run and resets the scene. R11 verifies the integrated Windows route before any separately approved cutover.
