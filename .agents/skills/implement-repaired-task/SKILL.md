---
name: implement-repaired-task
description: Implement and verify exactly one student-approved Repaired Unity task from Docs/Plans/. Use after planning approval to make scoped changes on a dedicated branch, record verification evidence, and hand off for independent review.
---

# Implement one approved Repaired task

Through HA04 apply the temporary workflow in AGENTS.md first. Verify merged dependencies across packages and local prerequisites within the approved package. Reserve the Unity lane and report targeted evidence to the coordinator.

Follow `AGENTS.md` and `CLAUDE.md` for the project workflow and ownership rules.

1. **Confirm the task.** Read the root guidance, `Docs/HLD.md`, `Docs/Backlog.md`, the selected task in `Docs/Plans/`, and its linked specification. Identify exactly one task by ID. Confirm explicit student approval covers its current scope and behavior, verify its dependencies are satisfied, and confirm the acceptance criteria, exclusions and verification method. Stop before implementation if approval, a prerequisite or a design decision is missing. Return scope or behavior changes for renewed approval.
2. **Establish the branch and baseline.** Inspect Git status, the current branch and the base revision before making changes. Confirm any preceding task has merged and use the appropriate updated baseline under the project workflow. Create or resume the dedicated branch for the selected task. Preserve unrelated staged, unstaged and untracked work. Stop and report the blocker if you cannot establish the task branch safely.
3. **Implement the approved scope.** Read the affected code and Editor setup before editing. Reuse the existing owners where relevant, including `PlayerInteraction` and the new Input System for world interaction, `HorizontalMovement` for movement, `PrototypeProgress` for stage transitions and `Inventory` for unique rewards. Make scene and prefab changes through the Unity Editor or Editor tooling. Prefer additive setup for the existing `Prototype` scene and confirm that wiring changes preserve existing content. Create or extend meaningful automated regression tests where appropriate to the approved task. Retain useful tests in the repository for future runs.
4. **Recompile and run Edit Mode checks.** Use the Unity version in `ProjectSettings/ProjectVersion.txt`. Recompile in Unity and inspect compiler errors and warnings. Run the project's Edit Mode tests and applicable regression checks. Use the running Editor when a second Unity invocation would conflict with it. Record each outcome and any fallback used. A standalone C# compile provides separate evidence from Unity compilation and Console inspection.
5. **Verify gameplay in Play Mode.** Exercise applicable acceptance criteria through the normal player flow and check affected regressions such as movement, door transitions, interaction targeting and modal controls. Check 1280×720 readability for affected UI where applicable. Inspect the Unity Console for errors and warnings after normal use, and identify errors deliberately triggered by negative tests. Use Play Mode-only or disposable fixtures when needed, clean them up, and confirm test changes were not saved into the authored scene. Preserve useful permanent test coverage during cleanup.
6. **Resolve verification failures.** Investigate failures in required checks, fix the cause within the approved task scope and rerun the affected checks. If a fix requires a scope change or resolution of an open design decision, stop and request student approval. If a required check still fails or is blocked, report the blocker and keep the task out of ready-for-review status. Record pending student manual verification separately from failed or blocked automated checks.
7. **Record the work and evidence.** Check the final diff against the task and list changed files, including additions. Report actual verification commands and their outputs, with exit codes or test counts where available. List manual Editor actions and observed results separately. Report a result for each acceptance criterion and explicitly mark failed, partial, skipped, blocked or unrun checks. Give the student the setup, actions and expected results for remaining manual checks. Update the task's verification evidence in `Docs/Plans/`, preserve historical results and their attribution, and leave completion for a subsequent authorized update after the merge is confirmed.
8. **Draft the Dev Log and hand off.** Draft the session entry in `Docs/DevLog.md` using its existing format. Record significant AI contributions and current verification evidence. Leave **How I verified it** and **Time spent** for the student. Once required checks pass, stop implementation and hand off to `$review-repaired-task` with the task ID, spec and plan references, branch, base revision, exact changed-file list, Dev Log draft, evidence and gaps. Prefer a fresh session for independent review. If a fresh session is unavailable, report that limitation. If the review skill is unavailable, report the blocker and keep review pending.

## Don't

- Implement an unapproved task, combine tasks or add unrelated features.
- Settle unresolved design decisions or make unapproved architectural changes.
- Edit Unity scene or prefab files directly as serialized text.
- Overwrite unrelated work.
- Invent evidence or claim skipped, blocked or unrun checks passed.
- Delete, weaken or disable existing tests merely to obtain passing results.
- Commit, push, open a pull request or merge during implementation.
- Skip independent review or mark the task complete before its merge is confirmed.
