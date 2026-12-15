# Repaired redesign documentation and task plan

- **Specification** — [Spec 12 · R00 redesign documentation migration](../Specs/12-RedesignDocumentationMigration.md)
- **Backlog item and milestone** — R00, redesign documentation migration and Lesson 10 Task 1 closeout.
- **Student approval** — On 2026-12-14 the student approved the revised HLD and MoSCoW direction, incremental roadmap, and P5 combination and order. The student separately approved this R00 specification and plan, including the eight-path scope and verification methods, and authorized R00 only.
- **Open decisions** — None blocking R00. Draft dialogue, puzzle layouts and exact rules, bindings, camera bounds, retrieval and playback timings, and the Replay destination remain for their respective specifications. P5 fairness is a future playtest question. The confirmed combination and order require explicit student approval to change. The fixed-slot gear and circuit fallback remains a proposal requiring student approval.

## R00 — Reconcile active design and close the merged prototype task

- **Goal** — A reader can identify the active design, approved decisions, unresolved details, and historical prototype baseline from the repository documentation.
- **Scope** — Eight documentation files listed below. Preserve the merged, playable prototype baseline, its evidence, and all workflow and test infrastructure.
- **Dependencies** — Approved R00 specification and plan, student-provided design brief, and verified Task 1 merge. Starting main and local origin/main both resolved to `94be9767851e22c6011162a50068e6296c160976`. Starting status contained four modified Unity settings files, untracked `.vsconfig`, and the untracked student design brief.
- **Dedicated branch** — `codex/r00-redesign-documentation-migration`.
- **Completion status** — Completed and merged to `main` on 2026-12-14 through [PR #3](https://github.com/naghmashoofi/Repaired/pull/3), merge commit `16e97f6a9bebc6de6e9415fafcf7df29c830f751`. All six implementation acceptance criteria passed. Independent review and student documentation verification are complete.

| Acceptance criterion | Verification method | Status and evidence |
| --- | --- | --- |
| R00-01 | Compare HLD, backlog, and brief against the student's approvals. Check the fallback label and links to the design reference and roadmap. | Pass — Static document review and local link validation. |
| R00-02 | Compare the brief with its original content. Check the approved P5 combination, order, incorrect permutations, exclusions, and fairness boundary. | Pass — Brief changes are limited to the dated status, confirmed P5 rule, and roadmap consistency. |
| R00-03 | Trace the roadmap dependencies and verification gates from prototype migration through puzzle validation, integration, and cutover. | Pass — P4 → P3, placeholder sequencing, mockups, and separate cutover approval are recorded. |
| R00-04 | Review the spec index, verify historical files against the base, and inspect the exact changed paths. | Pass — Specs 01–11, HA02 evidence, historical Dev Log content, and the playable prototype baseline are preserved. |
| R00-05 | Verify the feature commit and merge parent, and compare Task 1's final evidence against the base. Inspect attribution in the Dev Log addition. | Pass — [PR #2](https://github.com/naghmashoofi/Repaired/pull/2) and both commits are recorded. The existing Task 1 verification history and attribution are preserved. |
| R00-06 | Check tracked and untracked task paths, the empty index, whitespace, and raw SHA-256 for the five unrelated local files. | Pass — Eight task paths only. All five unrelated local hashes matched their starting values. |

Independent review returned **PASS WITH MINOR ISSUES**, which the student accepted. The single low-severity finding was that Spec 11’s historical backlog citation now points to the active redesign backlog. The spec index now links to the historical prototype backlog at the pre-migration commit `94be9767851e22c6011162a50068e6296c160976`. The student approved this correction. Spec 11 and all other historical specifications remain unchanged.

Student documentation verification passed. R00 is documentation-only. No new Unity tests or gameplay verification were performed.

### Approved paths

| Action | Path |
| --- | --- |
| Modify | `Docs/HLD.md` |
| Modify | `Docs/Backlog.md` |
| Add the existing student reference with scoped updates | `Docs/Repaired_Design_Brief.md` |
| Modify | `Docs/Specs/README.md` |
| Add | `Docs/Specs/12-RedesignDocumentationMigration.md` |
| Add | `Docs/Plans/02-RepairedRedesignMigration.md` |
| Modify completion metadata | `Docs/Plans/01-IvoEvidenceAndNotebook.md` |
| Append | `Docs/DevLog.md` |

The approved branch was created in the current checkout from the verified main baseline. Before the student committed R00, the existing design brief was an untracked file and was updated directly within the approved scope. The student committed it with the other seven approved paths in `7d5e0065987198241f1f6f9ea67f7d5abdf3d0c8`. The four unrelated Unity settings files and `.vsconfig` were excluded.

## HA03 submission scope

The student reported lecturer approval to submit the existing playable Prototype and the demonstrated agentic workflow for HA03. The remaining redesigned chapter is deferred to future assignments. R01a has merged through PR #4. R01b remains pending and outside the approved HA03 submission scope. See [Plan 03](03-RunStateAndObjectives.md) and the [Dev Log](../DevLog.md) for verification and closeout evidence.

## Redesign roadmap

The following sequence records approved direction and proposed verification for later slices. Each slice needs an approved specification and task plan before implementation, followed by a separate branch, verification, independent review, student commit and push, and one authorized PR. Keep the merged, playable prototype baseline available on main. Develop the redesigned route separately before explicitly approving the Windows entry-point cutover. Author Unity scene and prefab changes through Unity Editor tooling. Reuse working movement, interaction, locking, progression, and reset infrastructure where appropriate.

| Planned task | Dependencies | Proposed outcome and verification |
| --- | --- | --- |
| R01 · Run state and objectives | R00 | Verify guarded progression, objectives, partial puzzle state, unique rewards, and a fresh-run reset through an approved test slice. |
| R02 · Dialogue and puzzle handoff | R01 state contract | Verify readable speech bubbles at 1280×720, reveal and continue behavior, no held-input leakage, and transfer of owner-scoped locks into a puzzle. |
| R03a · Street and camera | R00 | Walk in both directions and verify camera clamps and clock readability at 1280×720. |
| R03b · Interiors and door mapping | R03a | Verify fixed interior framing, correct return spawns, and the absence of prompts and transitions for blocked doors. |
| R04a · Opening Mara sequence | R01, R02, repair shop from R03b, approved script | Verify a fresh start with Mara, the opening beat with labeled placeholder audio, and exit gating. |
| R04b · P1 inspection | R04a, approved P1 rules | Verify successful inspection unlocks Ivo and the exit, while partial or wrong attempts preserve state and award nothing. |
| R05a · P2 layout and rules | Approved gear mockup before interface work | Verify legal solvable routes, mountable wrong choices, ratio and direction, incomplete placements, and idempotent success. |
| R05b · Ivo and P2 integration | R02, R03b, R04b, R05a | Verify immediate puzzle handoff, retained arrangement, and progression to Mara without an item grant. |
| R06a · Bakery retrieval | R05b, approved timing and input rules | Verify Mara returns once, the gate releases, and the assembly is awarded once. |
| R06b · Gear installation | R06a | Verify a single installation, a successful wing test, and progression to Elin without disclosing the recording. |
| R07 · Elin and P4 clock lock | R03a, R06b, approved clock and PIN | Verify early visits do not award connectors, retries and re-entry preserve digits, and the clue remains recoverable. |
| R08a · P3 circuit rules | Approved board mockup and P4 connector contract before interface work | Verify valid independent circuits and neutral rejection of incomplete, wrong-endpoint, and shorted states without consuming connectors. |
| R08b · P3 panel and board installation | R07, R08a | Verify P4 → P3, arrangement persistence, and one board installation that exposes the final obstruction. |
| R09a · Mara's return and P5 | R08b, approved clue and revisit rules | Verify one box arrival and module award, safe retries, and fairness of the confirmed symbol order with fresh players. |
| R09b · Final assembly and ending | R09a, approved playback sequence | Verify one module snap and one non-interruptible recording and fade with labeled placeholder assets. |
| R10 · Opening menu and Replay | R01, R04a, R09b | Verify Play, complete scene and session reset through Replay, and Windows Quit. |
| R11 · Full route verification and cutover | R01–R10 | Verify two full Windows runs. Switch the default entry only after explicit approval, and migrate only test expectations superseded by approved specs. |
| R12a · HA04 visuals | Stable layouts and approved visual scope | Verify grounding, visual cohesion, and readability at 1280×720. |
| R12b · HA04 audio | Approved script and verified placeholder sequencing | Verify original melody and vocal provenance, audio priority, and final playback in the player. |

R05a and R08a can be prepared in planning before the preceding route is built. The [backlog fallback](../Backlog.md#riskiest-must-and-proposed-fallback) remains a proposal requiring student approval.
