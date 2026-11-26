# Interaction and inspection

Status updated 2026-11-26: bird inspection is present in the saved Prototype scene. The student reports successful manual interaction, movement-blocking, closing, held-input, travel, overlapping-target and 1280x720 readability checks. These are student-reported results, not agent Play Mode tests; see the verification record below. The Lesson 4 context-kit template has not been located.

## Goal

Give the player one consistent way to notice and use nearby doors, people, and objects while keeping important clues readable.

## Acceptance criteria

1. INT-1 - Given the player enters an interactable object's range, when no blocking UI is open, a prompt shows E and a short action label.
2. INT-2 - Given one interactable is eligible, when E is pressed once, that object's interaction starts once.
3. INT-3 - Given the player leaves the object's range, when the next frame is shown, its prompt disappears and E no longer activates it.
4. INT-4 - Given multiple interactables are in range, when the player presses E, only the nearest eligible object activates and its label is shown.
5. INT-5 - Given an inspection panel is open, when its Close action is chosen, the panel closes and player control returns.
6. INT-6 - Given dialogue, a puzzle, pause UI, or completion UI is open, when E is pressed, world interactions behind that UI do not activate.

## Edge cases

- Destroyed or disabled interactables are removed from consideration without errors.
- Repeated E presses cannot create duplicate copies of the same panel.
- An interactable whose story requirement is not met can show a short authored explanation instead of failing silently.

## Examples

- The bird shows E Inspect Bird.
- Mara shows E Talk to Mara.
- A doorway shows E Enter Ivo's Workshop.

## Out of scope

- Mouse-based world selection, draggable objects, controller prompts, highlighting shaders, and generic branching interaction trees.

## Next implementation slice: readable object inspection

Goal: support the HLD's curiosity and investigation through a nearby object that reveals authored text, using the existing E interaction. This slice implements inspection only, not the bird diagnosis puzzle.

### Proposed fixture and behavior

In Prototype's Repair Shop, add a clearly labeled Mechanical Bird at x = 0 with a trigger spanning x = -1 to +1, separate from door triggers. Use the existing player and interaction selector. A single reusable panel shows title, observation and a mouse-clickable Close button. Include the required UI event handling with the new Input System. Opening it blocks horizontal movement and world interaction; closing restores them. Use Esc as a secondary Close action for this panel; it takes priority over any future pause action.

Authored placeholder text: "The mechanical bird's wing does not move freely. A closer diagnosis is needed." This does not solve the puzzle, award items or advance a stage. The fixture is temporarily inspectable without quest gating; the later progression/diagnosis feature will add that gating before the final loop is accepted.

### Numbered Play Mode acceptance criteria for this slice

1. INS-1 - Start: Repair Shop, panel closed, player outside bird trigger. Action: walk into the trigger. Result: one readable "[E] Inspect Mechanical Bird" prompt appears.
2. INS-2 - Start: bird prompt visible, no other UI open. Action: press E once. Result: exactly one panel shows Mechanical Bird, the authored observation and Close; the world prompt hides.
3. INS-3 - Start: panel open and player stationary. Action: hold D for one second (repeat with A and arrows). Result: player horizontal position remains unchanged; vertical physics is not intentionally disabled.
4. INS-4 - Start: inspection panel open. Action: press E repeatedly. Result: no duplicate panel, doorway activation or observation restart occurs.
5. INS-5 - Start: panel open with no movement keys held. Action: click Close. Result: panel disappears and the nearby bird prompt returns; a subsequent movement key works normally.
6. INS-6 - Start: panel open. Action: press Esc once. Result: same close behavior, with no pause panel also opening.
7. INS-7 - Start: panel closed, bird prompt visible. Action: walk outside its trigger. Result: bird prompt disappears and a subsequent E press cannot inspect the bird from there.
8. INS-8 - Start: bird inspected then closed. Action: press E near it again. Result: identical text in one panel; no reward or story progress is granted.
9. INS-9 - Start: panel open and E held. Action: click Close while continuing to hold E. Result: panel remains closed until E is released and pressed again.
10. INS-10 - Start: two eligible inspection fixtures have overlapping ranges in a temporary Play Mode test setup. Action: press E. Result: only the nearer fixture's title/text opens; at exactly equal distance either is acceptable but only one opens.
11. INS-11 - Start: panel closed after inspection. Action: traverse Shop -> Street -> Ivo -> Street -> Shop using existing doors. Result: existing transitions and prompts work, one location is active, and the bird can be inspected again.
12. INS-12 - Start: tests above completed at 1280x720. Action: inspect the panel and Console. Result: title, complete observation and Close are readable; no new feature-related errors or warnings appear.

### Edge cases and examples

- Holding E opens only once. Repeated Close calls are harmless. Closing restores control only if no other modal UI owns the input block.
- Disable/remove a candidate in a temporary Play Mode fixture: it must no longer activate. If the inspected object disappears, the existing panel must still close safely.
- Movement already held when opening must stop horizontally; holding it through Close may resume movement normally.
- Do not create two panels for overlapping targets. Use the existing nearest-target rule and no second keyboard input path on objects.
- The existing INT-4 nearest-eligible rule applies equally to doorway and inspection targets: no type has priority; only one target activates per fresh E press. Equal-distance ties may select either target. While inspection is open, no doorway can activate. Normal scene placement keeps their trigger ranges separate.
- Put title/observation in serialized authored fields. A missing title/text uses readable fallback text rather than trapping the player in an empty panel.
- Example: approach the bird, E, read the observation, Close, walk to the village doorway. No inventory entry or objective is expected in this slice.
- Test setup changes occur only in Play Mode or a disposable fixture and are not saved over authored scene work.

### Out of scope for this slice

Mara/Ivo conversations, request gating, bird-area selection, diagnosis answers, inventory, notebook, measurement, story stages, pause menu, persistent saves and completion. Existing INT-6 checks for those future UIs remain deferred until the relevant features exist; they are not passes for this slice.

## Implementation handoff and manual checks

Open project C:/UnityProjects/Repaired-Repo and scene Assets/Scenes/Prototype.unity. The saved scene already contains bird inspection; do not rerun setup. The Add Bird Inspection to Prototype command is only for a scene without this feature and refuses duplicate setup. Do NOT use Build HA02 Prototype Scene: that older command recreates the scene. The earlier agent launch failure is historical; current saved-scene inspection confirms that setup is now present.

Then enter Play Mode with the Game view focused:

1. INS-1: Walk from the initial left spawn toward the labeled Mechanical Bird at the shop centre. Expect one E prompt. Trigger bounds are x=-1..1; the player's collider touching those bounds is sufficient, so its centre can still be outside them.
2. INS-2: Tap E. Expect title, complete observation and Close, with the world prompt hidden.
3. INS-3: Hold D for one second; repeat with A, Left and Right. Expect no horizontal movement while the panel is open.
4. INS-4: Tap E repeatedly and hold it. Expect one panel and no world interaction.
5. INS-5: Release keys and click Close. Expect the bird prompt to return and movement to work.
6. INS-6: Reopen, then press Esc. Expect the panel to close without opening anything else.
7. INS-7: Walk out of range and press E. Expect no bird panel or bird prompt.
8. INS-8: Return and inspect again. Expect identical text and no reward/progression.
9. INS-9: With the panel open, hold E and click Close while keeping E held. Expect it to stay closed. Release E and press it again to reopen.
10. INS-10: Only during Play Mode, duplicate Mechanical Bird in the Hierarchy, change its Display Title to Test Bird, and put it at x=0.5 with the same y. Approach both ranges and press E: only the nearer title opens. Stop/re-enter Play Mode to discard the fixture. For doorway conflict coverage, temporarily move the shop doorway to x=0.5 at the bird's y during Play Mode, then approach from each side: the nearer prompt determines whether E inspects or travels, never both. No transition may happen while the panel is open. Stop/re-enter to restore the saved layout.
11. INS-11: Close inspection and travel Shop -> Street -> Ivo -> Street -> Shop using doors, then inspect again. Expect normal transitions, one active location root and working inspection.
12. INS-12: Use a 1280x720 Game view and inspect text/button readability; check the Console for new errors/warnings after all tests.

Additional edge checks: open while already holding movement; close while still holding it; disable the bird in the Hierarchy while its panel is open and verify Close still works; test empty title/observation in Play Mode for readable fallbacks. Discard temporary fixture changes by exiting Play Mode. Other modal-owner lock integration needs its own test when another modal exists.

Agent checks actually run: standalone Roslyn C# 9 compilation of all runtime scripts and BirdInspectionSceneSetup against Unity 6000.3.28f1 assemblies passed (serialized-field CS0649 warnings); git diff --check passed. No Unity import/Console result or INS-1..12 Play Mode pass is claimed. No Windows build was attempted.

## Verification record - 2026-11-26

### Student-reported manual results (not agent-observed Play Mode passes)

| Coverage | Reported result |
|---|---|
| INS-2, INS-3, INS-5, INS-6 | Panel opens, blocks movement, closes with Close/Esc and restores movement: passed by student report. |
| INS-4, INS-7, INS-9 | Repeated/held E behaves correctly and inspection stays closed outside range: passed by student report. |
| INS-10 / INT-4 | Overlapping birds open only the nearest bird's panel: passed by student report. Overlapping bird/door targets activate the nearest correctly: passed by student report. E does not trigger travel while inspection is open: passed by student report. |
| INS-11 | Inspection still works after Shop -> Street -> Ivo -> Street -> Shop: passed by student report. |
| INS-12 readability | At 1280x720, title, description and Close button are readable and not cut off: passed by student report. |
| Console | Student previously reported no red Console errors. Absence of yellow warnings was not explicitly reported, so the full no-errors-or-warnings clause of INS-12 is not yet recorded as passed. |

The reports support the tested behavior above. Exact-distance ties, all INS-1 prompt details, INS-8 identical-content checks, every individual movement binding, active-root counts, removed-object/fallback-content edge cases and multiple modal-owner integration were not individually described; no additional detailed passes are invented. Future dialogue/puzzle/pause/completion checks in INT-6 remain deferred.

### Agent checks and saved-scene cleanup

- Previous session: standalone runtime and Editor setup C# compilation passed against installed Unity assemblies, with serialized-field CS0649 warnings. This was not an Editor Console test.
- This session: read the saved scene without editing it. Exactly one InspectableObject component exists, on Mechanical Bird in Repair Shop at (0, -1.5, 0). No Test Bird or Mechanical Bird (1) remains.
- All four doorway positions match PrototypeSceneBuilder: Shop -> Street (7.2, -1.5, 0); Street -> Shop (-7.2, -1.5, 0); Street -> Ivo (7.2, -1.5, 0); Ivo -> Street (-7.2, -1.5, 0). The temporary x=0.5 doorway position was not saved.
- No fresh agent Play Mode tests, visual checks or Windows build were run. Saved-file inspection cannot describe unsaved Editor changes.