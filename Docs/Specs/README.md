# Repaired feature specifications

## Active redesign planning

Use the [HLD](../HLD.md), [MoSCoW backlog](../Backlog.md), and [detailed design brief](../Repaired_Design_Brief.md) for the redesign direction and decision status. [Spec 12](12-RedesignDocumentationMigration.md) and the [R00 plan](../Plans/02-RepairedRedesignMigration.md) define the documentation migration. Future redesign slices require their own approved specifications and plans. The redesigned route will be developed separately before an explicitly approved default-route cutover.

[Spec 13 · Run State and Objectives](13-RunStateAndObjectives.md) and [Plan 03](../Plans/03-RunStateAndObjectives.md) define the approved R01 foundation and its two implementation slices.

[Spec 14 · Dialogue and Puzzle Handoff](14-DialogueAndPuzzleHandoff.md) and [Plan 04](../Plans/04-DialogueAndPuzzleHandoff.md) define the approved R02 requirements and three sequential tasks for the separate redesigned route. The student approved the plan on 2026-12-22. Gameplay implementation awaits separate authorization.

## Historical prototype baseline

The [historical prototype backlog](https://github.com/naghmashoofi/Repaired/blob/94be9767851e22c6011162a50068e6296c160976/Docs/Backlog.md) records the pre-migration scope referenced by the prototype specifications.

Specs 01–10 define the Lesson 7 prototype and preserve its implementation and Play Mode evidence. The merged, playable prototype baseline demonstrates one complete Explore to Investigate to Solve to Report loop with placeholder presentation. [Spec 11](11-IvoEvidenceAndNotebook.md) and [its task plan](../Plans/01-IvoEvidenceAndNotebook.md) record the merged Lesson 10 Task 1 addition of Ivo's evidence and the minimal notebook. The linkage award, inventory readout, notebook, report, and prototype Replay remain baseline behavior during migration. The [HA02 preparation record](../HA02-Preparation.md) retains assignment verification.

## Prototype flow

1. Start in the Repair Shop and accept Mara's request.
2. Inspect the mechanical bird and diagnose the damaged linkage.
3. Cross the Village Street and enter Ivo's Workshop.
4. Measure the reference linkage and enter the correct value.
5. Receive one replacement linkage in the inventory.
6. Return to Mara and report the result.
7. Reach a clear prototype completion screen with Replay and Quit actions (spec 10); the full Main Menu flow is deferred to HA03.

## Recommended build order

1. Horizontal movement
2. Location transitions
3. Interaction and inspection
4. Basic dialogue
5. Prototype inventory
6. Session progression
7. Bird diagnosis puzzle
8. Linkage measurement puzzle
9. Feedback and safe retries
10. Prototype completion

The first movement feature already exists, so its spec records the behavior that must remain true. Every later feature must be implemented only after its spec is reviewed.

2026-11-25 inspection: movement and location/door interaction code already exist; their current Play Mode checks remain pending. The next unfinished slice is the inspection addendum in spec 03. See ../HA02-Preparation.md for the evidence, staged plan and missing context-kit caveat.
