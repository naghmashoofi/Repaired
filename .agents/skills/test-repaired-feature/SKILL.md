---
name: test-repaired-feature
description: Write and run reusable Unity Edit Mode regression tests from an approved Repaired feature specification and task plan. Use within one approved task to verify behavior that can be exercised deterministically in Edit Mode.
---

# Test one approved Repaired feature

Through HA04 apply the temporary workflow in AGENTS.md first. Confirm the approved slice on its package branch and reserve the single Unity lane. Report targeted tests and milestone regressions separately.

Follow `AGENTS.md` and `CLAUDE.md`. This skill authors and runs targeted Edit Mode tests. `$implement-repaired-task` owns the approved feature changes and full verification workflow. `$review-repaired-task` independently assesses the changes and evidence.

1. **Confirm the task and branch.** Read the project guidance, `Docs/HLD.md`, `Docs/Backlog.md`, the approved task in `Docs/Plans/` and its linked specification in `Docs/Specs/`. Check Git status and confirm that the tests are within the approved scope and that work is on the task's dedicated branch. Preserve unrelated work. If approval, scope or branch setup is unresolved, stop and return to the implementation workflow.

2. **Choose what to test.** Inspect the relevant runtime code, existing tests and test assembly before proposing tests. Map each test to a spec criterion or a concrete regression. Where applicable, prioritize puzzle validation, guarded progression, inventory, safe retries, duplicate rewards and reset behavior. Cover meaningful boundaries and rejected actions. Assert what must remain intact after rejection, such as the current stage, collected clues or inventory.

3. **Use the project's test conventions.** Place Editor-only NUnit tests under `Assets/Tests/EditMode` in the existing `Repaired.EditMode.Tests` assembly. Verify which behavior the assembly can access before choosing a test seam. Exercise existing APIs and observable outcomes where possible. If meaningful coverage requires production code or assembly changes beyond the approved task, report the gap and request approval before proceeding.

4. **Keep tests deterministic and independent.** Give each test fresh state and explicit inputs. Use parameterized cases when they clarify boundaries or invalid inputs. Avoid timing assumptions, test-order dependencies and saved changes to the authored `Prototype` scene. Clean up temporary objects, assets and their metadata even if assertions fail. Keep useful regression tests and preserve existing coverage.

5. **Run the tests.** Use the Unity version pinned in `ProjectSettings/ProjectVersion.txt`. Before executing tests, verify the commands and arguments against the installed CLI help and, for in-Editor commands, the connected Pipeline command listing. If they differ, discover the supported equivalent. Report a blocker if there is no supported route and obtain approval before any CLI update. Run the targeted tests and the existing Edit Mode suite. If batch execution is blocked because Unity already has the project open, use the connected Editor's Pipeline. Run `unity command --project-path <project> test run --mode EditMode --async-tests true`, then poll `unity command --project-path <project> test status --detail full` until completion. If verification remains blocked, report the blocker.

6. **Report the evidence.** Record actual commands and outputs, discovered and completed test counts, failures, skips and limitations. Map results back to criterion IDs. List remaining Play Mode or student checks separately, including actual input, scene replay and UI readability when relevant.

7. **Hand off to the Dev Log.** Summarize the tests created, the acceptance criteria they cover, any defects they actually exposed, and any repeated manual checks observably replaced or reduced by the tests. Report only observed benefits. If no defect or reduction was observed, record that result.

## Don't

- Work outside the approved task or modify unrelated gameplay or architecture.
- Expose private state or restructure production assemblies merely to make a test convenient.
- Delete, weaken or disable useful tests to obtain a pass.
- Invent results, count an unrun or blocked check as passed, or claim an Edit Mode assertion proves manual gameplay behavior.
- Commit, push or merge.
