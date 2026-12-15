# Run State and Objectives task plan

- **Specification** — [Spec 13 · Run State and Objectives](../Specs/13-RunStateAndObjectives.md)
- **Backlog item and milestone** — R01, redesigned chapter foundation.
- **Student approval** — On 2026-12-15 the student approved Spec 13 and Plan 03, clarified the Ivo example, split initial-state coverage from draft storage, and confirmed that future puzzles validate solutions. The student authorized R01a only.
- **Open decisions** — None blocking R01a. Presentation and puzzle rules remain for their respective specifications.

## R01a — Guarded run state and objectives

- **Goal** — A single redesigned run instance exposes the current milestone, objective, eligibility, ownership and completion, and accepts only eligible named events.
- **Scope** — Add the independent C# run model and narrow runtime assembly under `Assets/Scripts/Progression/RunState/`. Add deterministic Edit Mode tests and their assembly reference. Record Spec 13, this plan, the specification index and the Dev Log. Preserve Prototype, legacy tests, scene assets, build settings and unrelated files. The R00 closeout is separate.
- **Dependencies** — R00 merged at `16e97f6a9bebc6de6e9415fafcf7df29c830f751` and approved R01a scope.
- **Dedicated branch** — `codex/r01a-guarded-run-state`.
- **Completion status** — Completed with a final independent **PASS** and merged to `main` on 2026-12-15 through [PR #4](https://github.com/naghmashoofi/Repaired/pull/4), merge commit `975821a7c14c5e0defa8d84689afcd6ea92c1036`. The reviewed feature commit `91a1907fe2b67716703e9a0e0d4322ae26d3a0aa` matched all 12 approved paths and Git blob IDs.

| Acceptance criterion | Verification method | Status and evidence |
| --- | --- | --- |
| R01-01, initial state and objectives | Check fresh state and the objective after every named transition. Draft portion belongs to R01b. | Passed in Edit Mode for the R01a portion. |
| R01-02 | Check the full route, conversation gates, early and repeated calls, and locked exit states. | Passed in Edit Mode. The exhaustive wrong-milestone check includes unreachable early Ivo calls. |
| R01-03 | Check component availability and installation, P2's empty award, P4 → P3, and final assembly with and without Mara. | Passed in Edit Mode. |
| R01-07 | Run the legacy Edit Mode suite and check the saved entry scene and legacy files against the base. Manually smoke-test Prototype through Replay at 1280×720. | Passed. All 12 legacy cases passed in the original project, student-reported Prototype verification passed 32/32, and the tracked Prototype runtime, scenes, build entry and legacy test bodies matched the base. |

Compile in Unity 6000.3.28f1, run targeted and full Edit Mode suites, and inspect compiler and Console results. Use a disposable Play Mode fixture with stub consumers where available and remove it before review. Prototype smoke includes nearest-target E, return spawns, notebook priority, and modal control restoration. Windows full-route verification belongs to the integration milestone.

Unity 6000.3.28f1 compiled the disposable project copy. Batch Edit Mode returned exit 0 for the targeted suite (12 passed) and full suite (24 passed), with zero failed or skipped. Neither batch log reported C# compiler warnings or errors. The initial path and sandbox launch attempts did not run tests. The standard Windows temporary directory was used for the successful runs to protect the original checkout's settings.

The temporary Play Mode probe passed (1/1, exit 0) and sampled the isolated Editor Console at 0 errors and 0 warnings. It checked the initial exit gate, rejected early Ivo/P2 events, objective continuity across stub root changes, the P2 handoff and absence of an award, and basic fresh-instance isolation. The first probe attempt failed to compile because its stub used an ambiguous `Component` name. The corrected stub qualified the run-state type. The fixture and its metadata were removed. This earlier verification used the disposable project only.

### Independent review and authorized corrections

The student accepted the prior **PASS WITH MINOR ISSUES** verdict. The correction renamed `ChapterRunState.Component` to `RepairComponent` to avoid ambiguity with `UnityEngine.Component`. The rejection matrix retains all 225 wrong-milestone cases and compares each observable state query before and after rejection. The corrected disposable copy passed 12/12 targeted and 24/24 full Edit Mode cases, with no skips or C# diagnostics on the successful runs.

The review also identified metadata that Unity expands on import. The original project added `folderAsset: yes` and a `DefaultImporter` block to `RunState.meta`, and an `AssemblyDefinitionImporter` block to `Repaired.RunState.asmdef.meta`. Both GUIDs were preserved. Both imported files matched Unity's output in the disposable copy. No other unexpected import-generated source changes were found. The task still contains exactly 12 approved paths.

### Student-reported verification in the original project

Unity 6000.3.28f1 opened and compiled the original project. Full Edit Mode passed 24/24, including 12 R01a and 12 legacy tests, with zero failed or unrun tests. During testing, the Console showed one expected error from legacy `RejectedInventoryGrantDoesNotAddEvidence` and zero warnings. After the student cleared that diagnostic and completed the manual checks, the Console showed zero errors and zero warnings.

The student passed all 32 physical gameplay checks at 1280×720 in the existing Prototype. Movement and interaction passed 6/6, bird inspection and location transitions 8/8, Ivo's measurement and notebook 10/10, and completion and Replay 8/8. Redesigned progression coverage comes from automated tests and the disposable stub probe. The R01-01 draft-storage portion remains pending in R01b.

## R01b — Puzzle drafts and full fresh-run reset

- **Goal** — An unfinished draft survives within its run, accepted completion clears it once, and a fresh run has no prior state.
- **Scope** — Add simple run-owned draft storage and tests using test-only draft data. Verify full reset and isolation. Actual puzzles and Replay UI remain separate.
- **Dependencies** — R01a merged and explicit authorization to begin R01b.
- **Completion status** — Pending and outside the lecturer-approved HA03 submission scope. Draft storage and full redesigned fresh-run reset verification remain deferred.

| Acceptance criterion | Verification method | Status and evidence |
| --- | --- | --- |
| R01-01, draft portion | Query each test puzzle in a fresh run and verify there is no draft. | Not run |
| R01-04, R01-05 | Use two test draft payloads and recreated consumers. Check failed and rejected completion, travel and re-entry, draft isolation, accepted cleanup, and completed revisits. | Not run |
| R01-06 | Create fresh runs from partial and completed states. Verify initial milestone, objective and gates, empty ownership, completion and drafts, and isolation from old callers. | Not run |
| R01-07 | Repeat applicable Prototype regression checks and preserve its entry point. | Not run |

Use one branch and one PR per task. Obtain independent review, student verification, student commit and push, and explicit PR authorization through the project workflow. Confirm each merge before the next task begins.
