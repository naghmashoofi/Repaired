# Repaired project context

This file follows the assignment brief. Lesson 4 context-kit templates have not been located, so template compliance remains unverified. ChatGPT/Codex is lecturer-approved.

## Project setup

- Unity 6.3 LTS, editor version 6000.3.28f1.
- 2D side-view Windows game using URP 2D.
- Active input handling is the new Input System only.
- The current prototype uses placeholder visuals and text. Art and sound polish belong to HA04.

## Sources of truth

- Read Docs/HLD.md and Docs/Backlog.md before changing gameplay.
- Read the relevant file in Docs/Specs before building a feature.
- If a decision changes scope or behavior, update the spec before the code.
- HA02 ends after one complete loop: accept Mara's request, diagnose the bird, visit Ivo, measure and receive a linkage, return to Mara, and reach the prototype completion screen.

## Architecture and conventions

- The Windows build starts in Prototype. LocationManager switches between its Repair Shop, Village Street, and Ivo Workshop roots and places the player at a configured spawn. Travel preserves session progress.
- PrototypeProgress owns the investigation stage, objective text, and guarded transitions through completion. Inventory tracks the single Replacement Linkage, rejects duplicate grants, and displays the parts readout.
- HorizontalMovement owns horizontal Rigidbody2D velocity only. There is no jump action.
- PlayerInteraction finds the current nearby interactable and invokes it from E. Interactable objects do not read keyboard input themselves.
- Mara and Ivo choose authored dialogue by stage. DialogueUI presents the lines and handles advancement and cancellation. BirdDiagnosisUI owns examined clues and fault selection. LinkageMeasurementUI owns the ruler, input and retry feedback. Both puzzles use PrototypeProgress to advance the stage.
- Dialogue, inspection, puzzles and completion hold their own movement and interaction locks. PrototypeCompletionUI reloads the scene for Replay, which resets the session, and shows Quit in the Windows player.
- Put runtime code under Assets/Scripts, grouped by feature when the folder grows. Use one public type per file and match the file name to the type.
- Keep tunable values in private serialized fields on the component that owns them. Keep shared stage and item IDs in enums or constants, not repeated strings.
- Prefer small components with one clear owner. Do not search the scene every frame or duplicate progression state across objects.

## Workflow

- Implement one spec at a time and keep the change limited to that feature.
- Modify scenes through Unity Editor commands or editor tooling, never by hand-editing scene YAML.
- Recompile, test every acceptance criterion in Play Mode, and check the Console for errors and warnings.
- Record significant AI work and the user's verification in Docs/DevLog.md.
- The student commits and pushes every working step herself; do not commit or push for this assignment.
- Leave personal verification and time spent for the student to fill in. Separate current test evidence from historical Dev Log reports.

## Project constraints (decisions, not claims of past mistakes)

- Never add jumping, combat, 3D movement, a timer, or permanent failure.
- Never use the legacy Input Manager or add a second input path beside the new Input System.
- Never consume or duplicate an inventory reward on an incorrect answer or repeated interaction.
- Never let dialogue or location objects independently advance the same story stage.
- Never edit Library, Temp, Logs, generated project files, or scene YAML manually.
- Never place passwords, API keys, tokens, or personal settings in the repository.

## Never do - documented AI mistakes

- Do not recreate the movement test's friction problem: Session 2 records ground friction reducing measured speed to about 3.92 instead of 4. Verify physics materials and actual movement before claiming 4 units/second.
- Do not treat long asynchronous input-injection trials as proof of movement; Session 2 records invalid trials. Separate input injection from observation and report test limitations.
- No other past mistakes are asserted here. Add rules only when supported by actual work.
