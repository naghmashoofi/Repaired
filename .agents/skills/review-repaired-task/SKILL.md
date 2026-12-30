---
name: review-repaired-task
description: Independently review one approved Repaired Unity task against its specification, plan and verification evidence. Use after implementation, after approved fixes, or for the PR handoff after the student verifies, commits and pushes the task.
---

# Review one approved Repaired task

Through HA04 apply the temporary workflow in AGENTS.md first. Independently review the complete package against each approved slice. Use its package ID and coordinator-designated plan for one review record including consolidated documentation.

Follow `AGENTS.md` and `CLAUDE.md`. Prefer a fresh Codex session for independent review. Report when one is unavailable.

## Review

1. **Identify the task and review baseline.** Read the root guidance, `Docs/HLD.md`, `Docs/Backlog.md`, the approved task in `Docs/Plans/`, its linked specification and the implementation evidence. Confirm exactly one task ID and its approved scope. Inspect the branch, base revision, HEAD, Git status and the full task diff, including committed, staged, unstaged and new files. Identify pre-existing unrelated work. Report any uncertainty about the baseline or which changes belong to the task.
2. **Review the implementation.** Check every acceptance criterion against the code, assets and evidence. Inspect all changed paths for scope expansion, regressions, missing or weakened tests, and unsafe Unity changes. Check Repaired's existing ownership boundaries for input, movement, progression and inventory as applicable. For scene and prefab changes, inspect evidence of Unity Editor tooling and verify the resulting wiring where possible.
3. **Verify independently.** Inspect Unity compilation output, Edit Mode and relevant regression results, Play Mode evidence and Unity Console warnings and errors. Rerun applicable checks or run targeted checks when possible. Record actual commands and outputs separately from Editor actions. Attribute implementation evidence, independent checks, student reports and historical results to their sources. Record any coverage limits, failed checks or unavailable evidence. Leave gameplay, scenes, prefabs and project settings free of persistent verification changes. Use disposable or Play Mode-only fixtures when needed and clean up your fixtures. Inspect Git status after verification, compare it with the initial status and report unexpected changes. Preserve unrelated student work.
4. **Record the reviewed changes.** Capture the task ID, branch, base commit, reviewed HEAD, and the exact task change set against that base. Include paths, file modes and content fingerprints for changed and added files, plus deletions and both paths of renames. Include the Dev Log draft and relevant Unity `.meta` files. Exclude identified unrelated work from this record and report it separately. Use Git blob fingerprints as they would be staged, accounting for Git's line-ending normalization. After reviewing the final Dev Log draft, save the record as `<git-common-dir>/repaired-reviews/<task-key>.json`. Locate the common directory with `git rev-parse --path-format=absolute --git-common-dir` and derive the task key from the SHA-256 of the plan's repository-relative path, task ID and full branch ref, joined by newlines. Request scoped command approval if the directory is protected. This location persists across local chats and linked worktrees and stays outside the working tree. Keep the record outside its own change set and report its path and SHA-256 in the review handoff. During PR handoff, retrieve it and verify its digest against that handoff. Require another review if the record is missing or cannot be verified.
5. **Report findings and a verdict.** List findings in severity order with file and line references where applicable, supporting evidence, impact and a suggested correction. Give each acceptance criterion one result and cite its evidence or remaining check:
   - **Passed** — Evidence covers the criterion for the reviewed changes.
   - **Failed** — Observed behavior or test output contradicts the criterion.
   - **Pending student verification** — The plan assigns a manual check to the student. Give its setup, action and expected result.
   - **Unverified** — Required evidence is missing, blocked or inconclusive.

   Give one overall verdict:
   - **Changes required** — An unresolved blocking finding or confirmed failure requires correction.
   - **Verification incomplete** — Required evidence or the exact reviewed change set cannot yet be established.
   - **Ready for student verification and commit** — Blocking findings are resolved and required agent checks are supported. List any remaining student manual checks, which must pass before PR handoff.
6. **Check the Dev Log and hand off.** Check the implementation entry and draft the review session entry using the existing template. Preserve historical evidence and attribute current checks accurately. Leave **How I verified it** and **Time spent** for the student. Include the review-entry draft in the change record before finalizing it. If findings require fixes, wait for student approval, return the approved fixes to `$implement-repaired-task`, rerun affected checks and repeat review before PR handoff.

## PR handoff

1. **Confirm prerequisites.** Begin after a successful review, completed student verification and the student's own commit and push. Confirm the repository, task branch and intended target branch.
2. **Compare the reviewed, committed and pushed changes.** Compare the student's committed task diff against the recorded review using the recorded base revision. Verify that the remote task branch contains the same task commits and that the proposed PR diff contains only the reviewed task changes. If any additions or changes appear, including edits to the Dev Log, review them and refresh the record before proceeding. Stop if any comparison or branch check is inconclusive.
3. **Obtain explicit PR approval.** Present the verified branch and target, review result and any limitations. Obtain the student's explicit approval to open the PR after verification and any required re-review. Recheck the remote head and target if either has changed before opening one PR for the task.
4. **Open and hand back.** Immediately before opening a PR, check GitHub for an existing PR for the selected task branch, including closed and merged PRs, and confirm the head repository and branch. If one exists, report its link and status. If the lookup is inconclusive, stop. Include the task ID, specification and plan references, change summary, acceptance-criterion results, verification evidence and remaining limitations in the PR description. Return the PR link for the student to review and merge.

## Don't

- Automatically fix findings, modify gameplay code during review or expand the approved task scope.
- Invent verification evidence or treat skipped, blocked or unrun tests as passed.
- Approve changes with unresolved blocking findings.
- Commit or push on the student's behalf.
- Open a duplicate PR, open a PR without the student's explicit approval or open one before all handoff checks pass.
- Merge pull requests.
