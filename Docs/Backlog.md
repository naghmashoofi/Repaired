# Repaired · Feature backlog and scope plan

The [HLD](HLD.md) summarizes the approved redesign direction. The [design brief](Repaired_Design_Brief.md) distinguishes confirmed decisions from draft script, detailed puzzle rules, and other open details. The [redesign task plan](Plans/02-RepairedRedesignMigration.md#redesign-roadmap) records dependencies and proposed verification. Each implementation slice requires its own approved specification and plan.

## Backlog (MoSCoW)

| Priority | Scope |
| --- | --- |
| Must | R00 documentation migration and controlled prototype cutover. Horizontal travel, four interiors, a clamped street camera, correct return spawns, and stage-aware doors. |
| Must | Linear speech bubbles, contextual revisits, direct puzzle handoffs, one run-state authority, current objectives, persistent partial puzzle state, and unique component awards. |
| Must | P1 bird inspection, P2 gear test, Mara's retrieval and mechanical installation, P4 clock lock, P3 circuit repair and board installation, P5 symbol lock, and final assembly. |
| Must | Opening menu, recording and fade, Replay and Quit, and verification of two complete Windows runs. HA04 requires coherent readable assets, an original melody and vocals, and a verified ending mix. |
| Should | Extra decorative variety, additional ambience, and visual polish beyond the readable baseline. |
| Could | Short nonessential shop banter that leaves the required clue route and pacing intact. |
| Won't for this redesign | Festival, countdown, extra customers or rooms, branching dialogue, hints, notebook or conversation history, visible inventory, save/load, pause menu, letter ending, physics-based repair simulation, complex choreography, and full voice acting. |

## Scope plan

| Milestone | Scope |
| --- | --- |
| HA02 and completed Lesson 10 Task 1 | Retain the merged, playable prototype baseline and its [historical specifications](Specs/README.md#historical-prototype-baseline), [HA02 evidence](HA02-Preparation.md), and [Task 1 verification](Plans/01-IvoEvidenceAndNotebook.md#final-verification--2026-12-14). |
| Redesigned chapter integration | Build the redesigned route separately with readable placeholders and verify start to Replay in the Windows player. Switch the default route only after explicit cutover approval. |
| HA04 | Produce coherent art, original melody and vocals, music, and sound effects. Record provenance and verify readability and audio sequencing in the integrated route. |

## Riskiest Must and proposed fallback

The highest risk is a gear or circuit design that is logically correct but hard to read, mount, or connect in the authored layout. Validate a readable mockup and solvable alternatives before building each interface.

**Proposal requiring student approval** — Use a small set of pre-authored fixed-slot gear routes that preserve ratio and direction, and fixed circuit traces with limited authored rotations and connector sockets. Keep meaningful incorrect attempts, safe retries, the part sequence, and the narrative payoff. If time tightens, reduce optional decoration, ambience, and banter first.
