# Session progression

## Goal

Keep the prototype's fixed investigation sequence consistent across dialogue, puzzles, locations, objectives, and inventory without allowing repeated rewards or blocked progress.

## Progress stages

1. AwaitingRequest
2. InspectBird
3. VisitIvo
4. MeasureLinkage
5. ReturnToMara
6. Complete

## Acceptance criteria

1. PRO-1 - Given a new session, when gameplay begins, the stage is AwaitingRequest, the inventory is empty, and the objective directs the player to Mara.
2. PRO-2 - Given Mara's opening conversation finishes, when the request is accepted, the stage advances once to InspectBird and the objective updates.
3. PRO-3 - Given the bird diagnosis is solved, when its result is submitted, the stage advances once to VisitIvo.
4. PRO-4 - Given the player reaches Ivo after diagnosis, when the measurement conversation finishes, the stage advances once to MeasureLinkage and opens or enables the puzzle.
5. PRO-5 - Given the measurement is correct and the linkage is granted, when the reward is recorded, the stage advances once to ReturnToMara.
6. PRO-6 - Given the player returns with the linkage, when Mara's report conversation finishes, the stage advances once to Complete.
7. PRO-7 - Given any completed earlier interaction is repeated, when it reports completion again, the current stage does not move backward, skip forward, or grant another reward.
8. PRO-8 - Given the player changes among the three prototype locations, when the active location changes, the current stage, objective, puzzle flags, and inventory remain consistent.

## Edge cases

- A request to advance from the wrong stage is ignored and produces a useful development log message.
- No world object stores a second authoritative copy of the current stage.
- Replay creates the same clean state as a new session.

## Examples

- Inspecting the bird before accepting Mara's request gives a short locked message and does not diagnose it.
- Returning to Ivo after receiving the linkage gives a solved-state line and no extra item.

## Out of scope

- Disk saves, Continue, multiple quest lines, optional objectives, branching endings, checkpoints, and cross-session persistence.
