# Repaired project instructions

- At the start of every session, read root `CLAUDE.md` as shared project guidance, followed by the HLD, Backlog and relevant spec. This is Codex's bridge to the assignment context file.

- Repaired is a 2D side-view Unity game for Windows with no jumping, combat, or 3D movement.
- Use Unity's new Input System.
- Do not modify generated folders such as `Library`, `Temp`, or `Logs`.

## Workflow

### Temporary HA04 workflow (approved 2026-12-27)

Through HA04 this section takes precedence over conflicting serial task rules below, in CLAUDE.md, plans and project skills. All other safeguards remain in force.

- The review and PR unit is one approved package. Preserve roadmap and acceptance IDs. A1 covers R02c and R03a/b, A2 R04a/b, B1 R05a and R08a, A3 R05b through R07, A4 R08b through R10, C1 R12a/b. R11 remains the integration and separately approved cutover gate. Package membership grants no implementation approval.
- Run at most three independent streams on separate package branches and worktrees from verified main. Verify actual dependencies before starting each slice. Within a package verify prerequisites locally. Across packages confirm required merges and integrate the updated baseline before dependent work. Unrelated packages need not wait.
- The coordinator assigns exclusive paths and freezes shared interfaces before dependent edits. A owns shared Unity integration, B puzzle models and C narrative and production assets. Only the coordinator edits shared documentation, consolidating concise specs, plans, evidence and each session's Dev Log draft before review.
- The coordinator grants one Unity lane at a time including imports, compilation, tests and builds. Keep hooks and security controls intact. Run targeted checks per slice and full regressions at foundations, middle chapter, complete route and final Windows integration. Attribute reused evidence to unchanged behavior and report gaps.
- Independently review each package including documentation. Recheck changes against reviewed content before PR handoff. Student approval for changes, student commits, pushes and merges, and explicit PR authorization remain required. Flag dependency blocks and schedule risks immediately.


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
