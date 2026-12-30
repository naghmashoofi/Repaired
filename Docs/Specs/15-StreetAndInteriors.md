# R03 · Street and interiors

## Goal
Travel through the approved continuous street and four distinctive interiors without losing chapter state.

## Acceptance criteria
- R03-01 Horizontal movement on street x=-26..26 at ground y=0. Initial door positions Ivo -18, bakery -6, repair shop +6, Elin +18. Coordinates are tunable initial gameplay dimensions. Reserve unused facade/background space for decorative buildings and storytelling.
- R03-02 Follow camera orthographic size5, fixed y4, horizontal clamp calculated from aspect and street bounds. Readable signs, unhighlighted clock near bakery and sunflowers by Elin at1280x720. Clock time 08:35 approved; minute hand at 7, hour hand correctly between 8 and 9. Readable at 1280×720, no explicit answer hint.
- R03-03 Four fixed-camera interiors with distinctive compositions appropriate to each shop. Initial door -6, entrance spawn -4.5, counter +4 are starting points, adjust per interior for safe traversable framing. Each exit returns1.5 units right of its street doorway with safe placement. Travel preserves run and puzzle drafts.
- R03-04 Existing ChapterRunState guards restrict repair-shop exit until P1 and bakery exit during retrieval. Blocked doors have no prompt/message/travel. Fresh E only; modal locks block doors; no held-input bounce. Early visits remain possible when progression permits.

## Edge cases

## Approved art reconciliation amendment

- R03-05 Public shop identity names Elin's flower shop. Keep internal Place.Elin/milestone IDs and P4-before-P3. Later dialogue and P1 tasks reconcile florist assistance and side-panel wording without new clues or solutions.
- R03-06 Four rooms visibly use actual left-side-wall entrances and right-side-wall inward-facing counter/workbench positions, invisible front wall, shallow cutaway depth and clear horizontal lane. Preserve camera, street coordinates and return-spawn behavior.
- R03-07 Provide left-facing NPC visual anchors behind foreground counters, occluding lower bodies with stable foot baselines. Repair shop uses workbench without invented shopkeeper. Keep layers and interactions separate. Placeholder anchors verify composition before production art.

These are already approved art requirements within A's world integration ownership. Notebook migration is separately bounded in Plan07 and awaits its new-state mapping approval.
Clamp recalculates with aspect. Reject invalid mapping safely. Disabled doors do not mask eligible targets. No spawn overlap or immediate return trigger.

## Examples
Leaving Ivo returns to Ivo frontage; bakery retrieval gate clears only through authorized progression.

## Out of scope
Story changes, production art, puzzle layouts, new PIN mechanics, Prototype changes and default-route cutover.
