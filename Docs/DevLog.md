# AI Development Log

## 2026-11-11 · Session 1 · Repaired assignment planning

- **Goal:** Turn the Repaired game concept into a one-page HLD and a prioritized backlog with development milestones.

- **Model:** ChatGPT — GPT-6 Astra Medium.

- **Key prompts:**
  - “let's call the game repaired. I like doing a puzzle but not actual jig saw puzzle and rearranging pieces but more like putting an item in place or typing a number or something like that”
  - Shared `Repaired_Game_Design.md` as the updated design.
  - Asked the AI to continue drafting the assignment documents.

- **What the AI produced:** A revised HLD describing the game’s experience, core loop, controls, completion conditions, essential features, and exclusions; a MoSCoW backlog with effort estimates, milestones, and a risk mitigation plan.

- **Accepted:** A 2D side-view narrative adventure with horizontal movement, practical puzzles, one customer’s story, and no permanent failure. Accepted exploration, investigation, puzzle solving, and reporting discoveries as the core loop.

- **Changed (and why):** Replaced the earlier top-down memory-world concept with a village investigation, following the updated design. Replaced rearranging puzzle pieces with inspecting objects, using items, selecting components, and entering numbers. Changed the completion condition to fulfilling Mara’s final request, because she chooses to take the bird home before the final repair.

- **Rejected (and why):** Excluded jumping, combat, additional customer stories, and the Homecoming festival from this semester’s version to focus on one complete chapter. Excluded live AI-generated dialogue to keep clues and character history consistent.

- **How I verified it:** checked that both documents described a 2D side-view movement with no jumping and that the puzzles involve using items and entering numbers, not jigsaw pieces and that the Must features cover starting, playing, and finishing the game.

- **Time spent:** 2-3 hours.

## 2026-11-19 · Session 2 · Horizontal movement prototype (draft)

- **Goal:** Implement and test horizontal movement in a simple 2D side-view placeholder scene, with no jumping.

- **Model:** Codex — GPT-6 Astra.

- **Key prompts:**
  - “Work in C:\UnityProjects\Repaired. Read Docs/HLD.md and Docs/Backlog.md. Through the Unity CLI, inspect the current scene, render pipeline, active input system, and Console. Our first small step will be horizontal player movement in a simple placeholder scene. Repaired is a 2D side-view game with no jumping. Explain briefly how you would implement and test this one behaviour. Do not edit anything, commit, or push yet.”
  - “Implement that plan for horizontal movement only, with a starting speed of 4 Unity units per second. Use the new Input System. A/D and left/right arrows move the player; opposing directions cancel. No jumping. Create the placeholder player, ground, and walls through Unity CLI Editor commands, not by editing scene YAML. Save the scene as Assets/Scenes/MovementTest.unity. Recompile and test movement, stopping, and collisions in Play Mode. Check the Console afterward. Report the files and objects created, tests passed or failed, and anything you could not verify. Do not add other mechanics, commit, or push.”
  - “My manual Play Mode checks passed: A/D and arrow-key movement, stopping on release, A+D cancellation, both wall collisions, and no jumping with Space or Up. Append a draft entry for today's session to Docs/DevLog.md, following its existing format. Preserve earlier entries. Include the actual prompts, what you built, fixes made, automated test results and limitations, and my reported manual results. Do not claim frame-rate comparisons were completed. Leave ‘How I verified it’ and ‘Time spent’ for me to fill in. Do not invent decisions or rejected suggestions. Do not commit or push.”

- **What the AI produced:** Read the HLD and backlog and inspected the running Editor through Unity CLI. The initial SampleScene contained only an orthographic camera and Global Light 2D; direct inspection confirmed URP with Renderer2D, the new Input System, and a clean Console. Created `Assets/Scripts/HorizontalMovement.cs`, `Assets/Scenes/MovementTest.unity`, `Assets/Settings/PlaceholderSquare.asset`, and `Assets/Settings/PlayerFrictionless.physicsMaterial2D`, plus Unity-generated metadata. Created Player, Ground, Left Wall, Right Wall, Main Camera, and Global Light 2D through CLI Editor commands. The movement component uses Input System button actions, subtracts left from right so opposing directions cancel, and sets Rigidbody2D horizontal velocity in FixedUpdate at a configurable starting speed of 4 units/second while preserving vertical velocity. The player has a BoxCollider2D, gravity, continuous collision detection, interpolation, and locked rotation. No jump action or other gameplay mechanics were added. The scene was saved and left outside Play Mode; no commit or push was performed.

- **Accepted:** The user explicitly approved the horizontal-movement plan and specified the speed, keyboard bindings, cancellation behaviour, scene path, and CLI-based scene creation.

- **Changed (and why):** Replaced the initial sliced built-in sprite with a simple square sprite asset after it generated four sprite mesh/tiling warnings. Added a zero-friction, zero-bounce player physics material after Play Mode measurements showed ground friction reduced the actual horizontal speed to approximately 3.92 units/second. Subsequent measurements reached exactly +4 and -4. Adjusted the automated test procedure after long asynchronous evaluation trials reported no movement: input injection and measurements were separated into different CLI calls so normal Play Mode simulation could advance. Simultaneous keys were injected together for cancellation checks; the earlier sequential mixed-key trial did not demonstrate cancellation.

- **Rejected (and why):** No rejected suggestions were recorded for this movement implementation.

- **Automated test results and limitations:** Recompilation passed with zero errors and warnings. Final Play Mode measurements confirmed A/D and both arrow keys at +4 or -4 units/second; A+D, opposing arrows, and A+Right Arrow cancelled to zero. Both walls blocked the player at approximately x = ±7.085, with zero horizontal velocity at contact. The player remained supported by the ground; Space and Up Arrow produced no jump. Released-input checks showed zero horizontal velocity, but the precise moving-to-stopped transition was not conclusively measured: some readings occurred after wall contact, and the final open-space release trial began with zero measured velocity. Initial no-movement trials were inconclusive and were not counted as passes. The final live Console reported zero errors and warnings; Pipeline retained the four earlier, fixed sprite warnings in its history. Physical-keyboard feel was not verified by the AI. Frame-rate comparisons were not completed.

- **User-reported manual results:** The user reported passing Play Mode checks for A/D movement, arrow-key movement, stopping on release, A+D cancellation, both wall collisions, and no jumping with Space or Up. These are the user's reported results, separate from the AI's automated measurements.

- **How I verified it:** I tested the game in Play Mode. I pressed A and D separately and checked that the player moved left and right correctly. I then held both keys together and confirmed that the player stayed still. I moved to both walls and checked that collisions prevented the player from passing through them. I pressed Space and confirmed that the player did not jump. At the start of gameplay, I watched gravity pull the player down onto the ground and checked that it settled without falling through.

- **Time spent:** 1.5 hours
