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

## 2026-11-19 · Session 3 · HA02 context and feature specifications (draft)

- **Goal:** Start Home Assignment 02 in the required order by establishing the project context file and writing testable specifications for every feature in the Lesson 7 prototype before adding more gameplay code.

- **Model:** Codex.

- **Key prompts:**
  - “lets start doing this assignment”
  - Shared Home Assignment 02 - Prototype.docx and asked the AI to distinguish the document's instructions from the user's request.
  - Approved the proposed single-scene structure and configurable 12 centimetre measurement answer, then asked to continue immediately.

- **What the AI produced:** Read the assignment brief, repository instructions, HLD, backlog, existing development log, Unity version, input setting, current movement code, and recent Git state. Added CLAUDE.md with the project setup, sources of truth, HA02 scope, architecture ownership, workflow, and Never do rules. Added Docs/Specs with an index and ten feature specs covering movement, locations, interaction, dialogue, inventory, fixed session progression, bird diagnosis, linkage measurement, safe retries, and prototype completion. Each feature spec includes a goal, numbered Play Mode acceptance criteria, edge cases, examples, and out-of-scope work. Implemented the approved location-transition slice with IInteractable, PlayerInteraction, InteractionPromptUI, LocationManager, LocationId, and DoorwayTransition. Added a Unity Editor builder that created Assets/Scenes/Prototype.unity through the Editor API with one player, one camera, three location roots, four trigger doorways, explicit destination spawns, placeholder UI, and a Build Settings entry.

- **Accepted:** Used the existing Lesson 7 scope plan as the boundary: accept Mara's request, inspect and diagnose the bird, visit Ivo, measure and receive a replacement linkage, return to Mara, and reach a prototype completion screen. Kept the existing 2D side-view movement, new Input System, fixed investigation sequence, placeholder presentation, and retry-without-loss design. The user explicitly approved one Prototype scene with switchable Repair Shop, Village Street, and Ivo Workshop roots, plus a configurable placeholder measurement answer of 12 centimetres.

- **Changed (and why):** Converted the backlog's broad Lesson 7 items into separate implementation-ready specs. Defined a single-scene prototype with three location roots and one authoritative PrototypeProgress owner so the small vertical slice can retain state without introducing cross-scene persistence. Set the placeholder linkage measurement to a configurable 12 centimetres so the number-entry puzzle has an exact testable answer. Replaced PlayerInteraction's WasPressedThisFrame check with explicit pressed-state edge detection after the first automated input run showed the prompt correctly but did not activate a doorway. The revised check fires once on key-down and prevents retriggering while E remains held.

- **Rejected (and why):** No user suggestion was rejected. Work scheduled for HA03 or HA04, including the full five-interior chapter, all five puzzles, save and continue, the bakery epilogue, final menus, artwork, music, sound, and polish, remains outside this prototype milestone.

- **Automated test results and limitations:** Unity compiled the runtime and Editor scripts with no compilation failure. The scene builder's structural validation passed with three configured location roots, four trigger doorways, safe destination spawns, PlayerInteraction, and an enabled Build Settings entry. In Play Mode, E at the centre of the Repair Shop caused no transition. The Repair Shop prompt displayed “[E] Enter Village Street,” and the Village Street prompt displayed “[E] Enter Ivo's Workshop.” The automated route reached Village Street at x = -5.20, Ivo Workshop at x = -5.20, Village Street at x = 5.20, and Repair Shop at x = 5.20. Every measurement reported exactly one active location root. While E remained held after returning from Ivo, moving into the paired doorway did not retrigger it. A 1280 by 720 Game view capture confirmed that the location label, player placeholder, ground, walls, and interaction prompt were readable. The final Console reported zero errors and zero warnings. LOC-5's future investigation-stage and inventory values cannot be tested until those systems exist; LocationManager currently owns neither. Physical keyboard feel still requires the user's manual Play Mode check.

- **How I verified it:** I later tested the location transitions manually in Unity Play Mode by travelling from the Repair Shop to Village Street, then to Ivo’s Workshop, and back through Village Street to the Repair Shop. The route worked using the E interaction. These later checks confirm the basic location travel; they do not verify the inventory or progression systems, which were not implemented yet.
- **Time spent:** 1 hour

## 2026-11-25 - Session 4 - HA02 inspection and preparation (draft)

- **Goal:** Inspect the current project and prepare a reviewable Lesson 7 plan and first unfinished feature spec without implementing gameplay.
- **Model:** ChatGPT/Codex (exact model label not recorded).
- **Key prompts:**
  - "First, inspect the project without changing code"
  - "Verify the current project rather than assuming that work is complete."
  - "For this first step, stop after preparing the plan and documentation so I can review them. Do not implement new gameplay yet."
  - "Do not commit or push for me: the assignment requires me to commit each working step myself."
- **What the AI produced:** Read the actual HA02 brief, HLD, Backlog, Dev Log, existing specs, scripts and saved scene/settings data. Found pre-existing uncommitted location/interaction implementation and ten specs. Added Docs/HA02-Preparation.md; updated AGENTS.md to require reading CLAUDE.md; clarified existing versus planned architecture and documented-mistake provenance; expanded spec 03 with the proposed inspection slice; corrected the spec index's Main Menu wording to match spec 10's Replay/Quit. Searched for the context-kit but did not locate its templates. No new gameplay, scene edits, build, commit or push.
- **Accepted:** [Student to review the proposed documentation and record what she accepts.]
- **Changed (and why):** Updated existing documentation instead of replacing the pre-existing work. Distinguished historical Play Mode claims from current static inspection. Recorded SampleScene being first in build order and the missing frictionless material on the Prototype player as follow-up findings, not fixes or tested failures. Separated design constraints from actual recorded AI mistakes.
- **Rejected (and why):** No new user rejection recorded in this session. [Student may add review decisions.]
- **Agent verification and limitations:** Source/saved-scene inspection only. No Unity Editor process was visible and Unity CLI did not resolve in this shell; no fresh Play Mode or Console checks were run. Earlier logs report successful tests but those were not repeated. Current movement speed and location/state integration remain to be verified. Feature specs are drafts; none of the new inspection criteria has been run.
- **How I verified it:** I reviewed the agent’s summary of the existing work, remaining prototype scope and recommended next feature. I then instructed the agent to implement bird inspection from spec 03. This was a preparation session, so I did not perform new Play Mode tests during it.
- **Time spent:** 1 hour

## 2026-11-25 - Session 5 - Bird inspection implementation (draft; initial agent setup blocked; see Session 6)

- **Goal:** Implement only the authorized bird inspection slice in spec 03, reusing existing E interaction and leaving diagnosis/dialogue/inventory/progression for later.
- **Model:** ChatGPT/Codex (exact model label not recorded).
- **Key prompts:**
  - "Proceed with the bird inspection feature defined in Docs/Specs/03-InteractionAndInspection.md."
  - "Follow the spec’s rules for repeated input and interaction conflicts."
  - "Clearly distinguish tests you actually ran from checks I still need to perform."
  - "Do not commit or push."
- **What the AI produced:** Read AGENTS.md, CLAUDE.md, HLD, Backlog, spec 03 and current interaction/movement code. Confirmed specified trigger bounds, E opening, mouse Close/Esc closing, blocked horizontal movement, nearest-eligible overlap selection and held-key behavior. Added InspectableObject and InspectionPanelUI. Extended HorizontalMovement and PlayerInteraction with owner-specific input blocks so closing inspection cannot remove another owner's block; preserved the existing interaction bool API and nearest-target selection. Added BirdInspectionSceneSetup, an additive Editor menu command to wire the bird, readable panel, button and Input System UI module into the existing Prototype scene. It refuses unsaved scene work or duplicate setup and does not invoke the old scene-recreation builder. Clarified the existing overlap rule for door/inspection conflicts in the spec and added manual setup/test steps.
- **Accepted:** The user explicitly authorized implementing spec 03's inspection feature. [Student to record acceptance after review; no manual test success is assumed.]
- **Changed (and why):** Used owned input blocks rather than unconditionally re-enabling controls, to preserve other modal owners. Reused one panel and the existing input selector to avoid duplicate activation. Used a separate additive Editor setup command to preserve pre-existing scene work. At the end of the agent implementation session, scene setup was pending because the Editor could not be launched successfully from this environment. See Session 6 for subsequent student tests and saved-scene verification.
- **Rejected (and why):** No new user rejection recorded. No diagnosis, dialogue, inventory, progression, build-order or physics-material changes were made.
- **Agent verification and limitations:** Standalone Roslyn C# 9 compilation of all runtime scripts against the installed Unity 6000.3.28f1 assemblies passed. It emitted CS0649 warnings for serialized fields that are assigned through the Inspector/scene setup, including pre-existing fields. The scene-setup script also compiled successfully after correcting duplicate UnityEditor assembly references in the temporary compiler harness. git diff --check passed. These are compile/static checks, not Unity import or Play Mode tests. CLI discovery found no reachable project Editor and warned process detection was limited. UI launch exposed no targetable Unity window. A final batch launch using a writable temporary log exited 1 after licensing IPC refusal and Windows initialization assertions; the setup method did not complete. At that point no bird or panel had been saved by the agent, and INS-1 through INS-12, visual readability, mouse/keyboard feel, modal-owner runtime behavior and Console checks had not been run by the agent. Subsequent student results are recorded in Session 6. Existing scene and other uncommitted work were preserved; no commit or push.
- **How I verified it:* After the agent could not complete scene setup, I opened Prototype in Unity and ran “Repaired → Add Bird Inspection to Prototype.” I then tested the feature manually: opening inspection with E, blocking movement while the panel was open, closing with Close and Esc, and restoring movement afterward. I also checked interaction range, repeated and held E, overlapping targets, returning from other locations, and readability at 1280×720. These follow-up test results are recorded in Session 6.
- **Time spent:** 2 hours

## 2026-11-26 - Session 6 - Bird inspection verification and commit preparation (draft)

- **Goal:** Record the student's manual test reports, verify that temporary overlap fixtures were not saved, and prepare the working-step commit for the student.
- **Model:** ChatGPT/Codex (exact model label not recorded).
- **Key prompts:**
  - "With overlapping birds, only the nearest bird opened its panel."
  - "With overlapping bird/doorway targets, the nearest activated correctly."
  - "E did not trigger doorway travel while inspection was open."
  - "At 1280×720, the title, description and Close button were readable and not cut off."
  - "Update the verification status in the spec to reflect my reported tests, distinguishing them from your own checks."
  - "Do not commit, push or start another feature yet."
- **What the AI produced:** Updated spec 03's verification record and obsolete setup status. Read saved Prototype scene objects, component counts, parent transforms and all four doorway positions. Compared doorway positions with the original scene builder. Reviewed Git status and identified the bird-inspection files and still-uncommitted location/interaction dependencies needed for a reproducible commit. Prepared staging/review instructions only; did not stage, commit or push.
- **Accepted:** The student reported successful panel opening, movement blocking/restoration, Close/Esc closing, out-of-range behavior, repeated/held E handling and the full location round trip. The latest report additionally confirms nearest-target selection for bird/bird and bird/door overlaps, blocked doorway travel while inspecting, and readable unclipped UI at 1280x720. [Student to review the final implementation and documentation.]
- **Changed (and why):** Replaced stale current-status wording that said the scene had no bird/UI. Kept the original implementation session's launch failure as historical evidence, and separated student test reports from agent compilation/static checks. Did not change gameplay or the scene.
- **Rejected (and why):** No new rejection recorded. No additional feature was implemented.
- **Student-reported test evidence:** Spec 03 records the reported passing behaviors and INS-10/readability results. The earlier Console report was no red errors; zero yellow warnings was not stated. Do not describe the entire no-errors-or-warnings clause as passed or invent unreported detailed edge-case results.
- **Agent checks and limitations:** Saved Prototype has exactly one InspectableObject, Mechanical Bird at (0, -1.5, 0), with no Test Bird duplicate. All four doorway positions match the original builder; the shop doorway is (7.2, -1.5, 0), not the temporary x=0.5 position. Only saved data was inspected; unsaved Editor state was not observed. No fresh Play Mode, visual, compilation or build tests were run in this documentation session. Earlier standalone compilation results remain recorded in Session 5.
- **How I verified it:** I tested the feature in Unity Play Mode. I checked that pressing E near the bird opened the inspection panel, movement was blocked while it was open, and closing it with Close or Esc restored movement. I tested repeated and held E, including holding E while closing the panel, and confirmed it did not reopen until I released and pressed E again. Inspection did not open outside the bird’s range. I travelled Shop → Street → Ivo → Street → Shop and inspected the bird again successfully. Using temporary overlapping birds and a doorway, I confirmed only the nearest target activated and doorway travel stayed blocked while inspection was open. At 1280×720, all panel text and the Close button were readable without clipping. No red Console errors appeared.
- **Time spent:** 2 hours
## 2026-11-26 - Session 7 - Mara opens the repair investigation (draft)

- **Goal:** Let the player talk to Mara, accept the request once and receive the bird inspection objective.
- **Model:** ChatGPT/Codex (exact model label not recorded).
- **Key prompt:** Implement the approved Basic Dialogue slice using the existing E interaction and owner-based modal locks. Apply additive scene changes through Unity Editor tools and distinguish agent checks from student verification.
- **What the AI produced:** Added DialogueInteractable for the three opening lines and stage-based reminder, DialogueUI for line advancement, cancellation and modal locks, PrototypeProgress for the guarded transition and objective, and MaraDialogueSceneSetup for additive Editor wiring. Ran the menu command and saved Prototype. The progression object lives outside the location roots so travel uses the same session state. Existing bird observation is available in both opening stages. Diagnosis, Ivo dialogue, inventory and the final report are deferred.
- **Accepted:** The student approved the dialogue and behavior before implementation and later reported the manual results below.
- **Agent verification and limitations:** Standalone Roslyn compilation passed with CS0649 warnings for Inspector-wired fields. Unity imported the scripts and saved the setup. In Play Mode, a disposable probe queued E/Esc through the Input System and invoked button callbacks. It verified opening, all three lines, same-frame Close priority, acceptance, objective update, duplicate rejection and the reminder. Restarting Play Mode restored Talk to Mara. The successful run showed zero Console errors or warnings. An initial Editor-only probe could not attach and was corrected. The probe and its metadata were removed. The Unity compile hook could not reach an Editor Pipeline, and the EditMode hook reported the project open and produced no report. This agent run did not cover the full manual route or Windows build.
- **Student-reported verification:** Opening and one line per Continue click passed, as did movement blocking, final-line Close/Esc cancellation with restart from line one, acceptance changing the objective, bird inspection in both stages, and the reminder and Finish. Travel preserved both stages and a fresh Play Mode session restored Talk to Mara with the panel closed. Held/repeated E caused no duplicate opening, line advancement or world interaction. Readability passed at 1280×720 and the Console showed zero errors and zero warnings. MDT-7 also passed by student report. Both NPCs activated when nearest. Mara won the exact tie with the matching prompt and one panel. Bird and doorway overlap behaved as expected, dialogue blocked background interactions, and stopping Play Mode removed Test Mara while preserving the original objects. The student also confirmed prompt exit and out-of-range E, plus Close and Esc cancellation on lines one and two with the starting objective preserved and dialogue restarting at line one. Remaining checks are tracked in spec 04.
- **Follow-up agent checks:** A disposable Unity Play Mode probe passed same-frame Esc/acceptance in both orders, independent movement and interaction lock ownership, invalid lines and nine missing DialogueUI references, close after disabling Mara, and disable/destroy teardown with acceptance pending. There were 11 intentional validation errors and no failed assertions. Exited Play Mode, cleared probe diagnostics and removed its script and metadata. The scene was not saved during testing.
- **Additional student-reported checks:** Dialogue movement and held E+D passed. The manual falling attempt was inconclusive because the player landed before the panel opened.
- **Agent falling probe:** During Play Mode, opened Mara dialogue directly through DialogueInteractable while the player was falling. Opening preserved vertical velocity. Across two physics steps with dialogue open, player Y fell from -0.282 to -0.381 and vertical velocity from -1.589 to -2.766 units/s. Console showed zero errors and warnings. Exited Play Mode and removed the probe and its metadata. The saved scene timestamp and size were unchanged.
- **Final student-reported Editor checks:** Exactly one location root was active after each transition. Mara's reminder opened and closed with Finish twice and kept Inspect the bird as the objective. A/D, arrow movement, opposing directions, stopping on release, both walls, and Space with no jumping passed. The Console showed zero errors and warnings. Windows-build verification remains pending for the HA02 prototype build milestone.
- **How I verified it:** I tested Mara’s dialogue in Unity Play Mode at 1280×720. I checked that E opened the conversation only within range, Continue advanced one line per click, and Close and Esc cancelled correctly on all three lines. Reopening after cancellation started at line one without accepting the request. Accept request changed the objective from “Talk to Mara” to “Inspect the bird,” and later conversations showed the reminder. I dismissed the reminder twice using Finish.

I verified that dialogue blocked horizontal movement and world interactions, hid the interaction prompt, and restored movement when closed. Held and repeated E did not reopen or duplicate dialogue. Using temporary Play Mode duplicates, I checked nearest-target selection between Mara, another dialogue target, the bird and a doorway, including an equal-distance tie. I stopped Play Mode afterward to discard the temporary objects.

I travelled through all three locations before and after acceptance, checked that exactly one location root was active, and confirmed that the objective and conversation state survived travel. Restarting Play Mode reset the objective. Bird inspection still worked before and after acceptance. I also checked both movement bindings, opposing directions, stopping on release, both walls and no jumping with Space. Text and buttons were readable without clipping, and the Console showed zero errors and warnings.

My manual falling check was inconclusive; Codex verified it separately through an automated Play Mode check. The Windows build has not been tested yet.
- **Time spent:** 3 hours 
