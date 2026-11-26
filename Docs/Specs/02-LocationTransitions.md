# Location transitions

## Goal

Connect the Repair Shop, Village Street, and Ivo Workshop so the player can carry the investigation between the locations needed for the HA02 loop.

## Acceptance criteria

1. LOC-1 - Given the player is near a doorway, when the player enters interaction range, a readable E interaction prompt identifies the destination.
2. LOC-2 - Given the doorway prompt is visible, when E is pressed once, the destination location becomes visible, the previous location becomes inactive, and the player appears at that destination's spawn point.
3. LOC-3 - Given the player is not in doorway range, when E is pressed, no location transition occurs.
4. LOC-4 - Given a transition has just completed, when E remains held, the player is not immediately sent back through the paired doorway.
5. LOC-5 - Given the player travels from the Repair Shop to Ivo's Workshop and back, when each transition completes, the investigation stage and inventory remain unchanged.
6. LOC-6 - Given any location is active, when the scene is inspected, only that location's gameplay root and relevant camera framing are active.

## Edge cases

- If two doorway ranges overlap, only the nearest eligible doorway can be used.
- A destination spawn point must not overlap a collider or interaction trigger.
- Transition input is ignored while dialogue, a puzzle panel, pause UI, or the completion screen is open.

## Examples

- Repair Shop door to Village Street places the player just outside the shop.
- Ivo Workshop door to Village Street places the player just outside Ivo's entrance.

## Out of scope

- Loading screens, fades, animated doors, save data, five final interiors, fast travel, and scene streaming.
