# Repaired project context

## HA04 asset prompt rules

Read Docs/ArtStyle.md and its current approved-direction addendum before writing an asset prompt. Include the approved subject, style and technical requirements and specify the approved reference image. The student pastes the exact prompt unchanged with that reference. Preserve each original output untouched in ArtSource, including rejected candidates, and normalize working copies only with the authorized method. Review against the anchor at gameplay size. If an output drifts, revise one prompt constraint and record the change. Log every asset's file, source/tool, exact prompt and style version, actual licence/credit, edits and date in Docs/AssetLog.md. Mark missing facts unknown. Verify free allowance and publishing terms before production, and disable training where supported. These rules are verified from HA04 and Lesson 10; exact CLAUDE-assets.md template alignment remains unverified until the kit file is available. Preserve approved notebook functionality and all accepted gameplay scope.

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

Through HA04 apply the temporary HA04 workflow in AGENTS.md before the standard rules below. It governs package scope, parallel worktrees, verification and documentation ownership.

Follow these steps for every feature. Preserve existing uncommitted work and keep implementation limited to one approved task at a time.

1. **Plan - $plan-repaired-feature**
   - Read the project guidance, Docs/HLD.md, Docs/Backlog.md and relevant existing specifications and code.
   - Create or update the feature specification in Docs/Specs/ and write a separate task plan in Docs/Plans/.
   - Divide the feature into small tasks. Give each task an explicit scope, acceptance criteria and a verification method.
   - Ask the student about unresolved design decisions before treating them as settled.
   - Present the specification and task plan for approval. Do not implement until the student approves the plan. Changes to approved scope or behavior require renewed approval.

2. **Implement - $implement-repaired-task**
   - Implement exactly one approved task on its own Git branch. Inspect Git status first and preserve unrelated uncommitted work.
   - Use the approved specification and task plan as the task boundary.
   - Modify Unity scenes and prefabs through the Unity Editor or Editor tooling.
   - Recompile, run Edit Mode tests and applicable regression checks, test gameplay acceptance criteria in Play Mode, and inspect the Unity Console for errors and warnings.
   - Report changed files, actual commands executed and their outputs, acceptance-criterion results and verification limitations. Identify manual Editor actions separately from commands.
   - Mark skipped, blocked or unrun checks explicitly.

3. **Review - $review-repaired-task**
   - Whenever possible, perform the review in a fresh Codex session for an independent review of the implementation. If unavailable, report that limitation explicitly.
   - Review the task's changes against its acceptance criteria, approved specification and plan, AGENTS.md and CLAUDE.md.
   - Check compilation and test evidence, Unity Console results, regression coverage and every file changed outside the task scope.
   - Record the reviewed base revision and exact changes, including added files and the Dev Log draft, so they can be compared with the committed task later.
   - Report findings and unresolved verification gaps without automatically fixing them.
   - If fixes are approved, implement only those fixes within the task, rerun affected checks and repeat the review before PR handoff.

4. **Pull request - student handoff**
   - Draft the session's Docs/DevLog.md entry before review and commit.
   - Wait for the student to review the changes, perform manual verification, complete her Dev Log fields, and commit and push the task branch herself.
   - Before opening a PR, compare the committed task changes against the recorded reviewed changes and verify that the pushed branch contains those same commits. If additional changes were made, require another review before proceeding.
   - Obtain the student's explicit approval to open the PR after verification and any required re-review. Plan approval or a pushed branch alone is not PR approval.
   - Only then may the agent open one GitHub pull request for that task. Include task/specification references, changes, verification evidence and remaining limitations.
   - The student reviews and merges the pull request herself.

5. **Repeat**
   - Confirm the task has been merged before beginning the next task.
   - Update the plan's task status and continue from an updated main branch, preserving unrelated local work.
   - Create a separate branch for the next approved task and repeat Implement, Review and Pull request.
   - Return to Plan and obtain approval if the next work requires decisions or scope changes not covered by the approved plan.

### Dev Log

- Include an entry in Docs/DevLog.md for every work session, including planning, implementation, review and workflow/tooling changes.
- Draft the entry before the associated review and commit, using the existing template. Record significant AI contributions and explain changes to skills, hooks, AGENTS.md or CLAUDE.md.
- Leave "How I verified it" and "Time spent" for the student to complete.
- Separate current agent evidence, student-reported verification and historical results. Never invent verification, decisions or time.
- The student checks and corrects the entry and commits it with the work it describes. Review any additions made after the earlier review before opening the PR.

### Never do

- Implement an unapproved plan or unapproved changes to that plan.
- Implement multiple tasks together.
- Commit or push on the student's behalf.
- Push directly to main.
- Merge pull requests.
- Open a pull request without the student's explicit approval or with committed changes that have not been reviewed.
- Skip workflow steps.
- Fix review findings without approval.
- Treat skipped, blocked or unrun tests as passed.
- Edit Unity scene or prefab files directly as text.
- Expand beyond the approved task scope.

If a required skill is missing or unavailable, report the blocker. Do not silently skip that workflow step or claim the skill was used.

## Project constraints (decisions, not claims of past mistakes)

- Never add jumping, combat, 3D movement, a timer, or permanent failure.
- Never use the legacy Input Manager or add a second input path beside the new Input System.
- Never consume or duplicate an inventory reward on an incorrect answer or repeated interaction.
- Never let dialogue or location objects independently advance the same story stage.
- Never edit Library, Temp, Logs or generated project files manually.
- Never place passwords, API keys, tokens, or personal settings in the repository.

## Never do - documented AI mistakes

- Do not recreate the movement test's friction problem: Session 2 records ground friction reducing measured speed to about 3.92 instead of 4. Verify physics materials and actual movement before claiming 4 units/second.
- Do not treat long asynchronous input-injection trials as proof of movement; Session 2 records invalid trials. Separate input injection from observation and report test limitations.
- No other past mistakes are asserted here. Add rules only when supported by actual work.
