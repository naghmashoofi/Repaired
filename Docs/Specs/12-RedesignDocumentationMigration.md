# R00 · Redesign documentation migration

## Goal

Establish one active documentation set for the approved redesign, with a dependency roadmap and clear decision status. Preserve the merged, playable prototype baseline, historical specifications and verification evidence, and approved project workflow.

## Acceptance criteria

1. **R00-01 — Active direction.** Given the approved redesign, when the HLD and backlog are read, then they describe Celestia's single-chapter repair story, approved scope and priorities, and a gear and circuit fallback explicitly identified as a proposal requiring student approval. The HLD links to the detailed design brief and the backlog links to the dependency roadmap.
2. **R00-02 — Decision status.** Given the brief contains confirmed direction and draft details, when it is incorporated, then approved creative decisions and migration principles are distinguishable from unresolved details. P5 requires **Sea → Repair tool → Sunflower**, left to right, inferred from the chronological Mara → Ivo → Elin conversations. Other permutations are incorrect. The lock has no inscriptions, labels, explicit hints, or riddles. The route has no notebook, conversation history, or clue highlighting. Fresh-player testing assesses fairness. The required combination and order change only with explicit student approval.
3. **R00-03 — Dependency roadmap.** Given the approved incremental direction, when a later task is selected, then its dependencies, outcome, and proposed verification are identifiable. Puzzle layout and solvability validation precedes interface implementation. P4 supplies P3's connectors. Clearly labeled placeholders precede HA04 production. Future implementation and the default-route cutover require explicit approval.
4. **R00-04 — Historical prototype.** Given the merged, playable prototype baseline, when the spec index is read, then the linkage, notebook, inventory, and report route is identifiable as prototype behavior. Historical specifications, plans, Dev Log entries, assignment verification, and Git history remain available. The index identifies the documents governing redesign planning.
5. **R00-05 — Task 1 closeout.** Given the verified Task 1 merge, when its plan and the new Dev Log entry are read, then they record [PR #2](https://github.com/naghmashoofi/Repaired/pull/2), feature commit `b72e02f88e8f0fa13421838b38d4a54e974314a4`, and merge commit `94be9767851e22c6011162a50068e6296c160976`. They preserve attribution for all seven acceptance passes, 12/12 full Edit Mode passes, 32/32 student-reported manual Play Mode checks, and agent gravity, independent lock ownership, and clean Console checks.
6. **R00-06 — Documentation-only diff.** Given the approved eight-path list and starting working tree, when the R00 diff is reviewed, then all task changes are limited to those paths. Gameplay, scenes, build settings, historical evidence, workflow instructions, skills, hooks, tests, and unrelated local files are preserved.

## Edge cases

- The brief retains its original script and draft technical detail. The confirmed P5 combination and order do not approve wheel distractors, submission interaction, or exact clue-recovery details.
- If fresh players struggle with P5, record the difficulty and bring proposed changes back to the student. Puzzle identifiers remain stable, including the P4 → P3 dependency.
- The fallback is a proposal for a later approval. It preserves the puzzle goals and story dependencies.
- Task 1's original planned checks and historical evidence retain their context. Its completion status records the verified merge. Prior HLD and backlog content remains available in Git at the pre-migration baseline.

## Examples

- **Confirmed:** Sea, Repair tool, Sunflower is the single valid P5 order.
- **Proposed:** Exact wheel distractors, how the player submits an answer, and Mara's retrieval timing.
- **Historical:** In the merged, playable prototype baseline, Ivo's measurement awards a linkage and Ivo's evidence can be viewed in the notebook.
- **Future approval:** Switching the default Windows entry from the prototype to the redesigned route.

## Out of scope

Gameplay changes, scenes, prefabs, UI, asset production, build configuration, puzzle implementation, new tests, workflow or hook changes, prototype retirement, and the redesigned route cutover. R00 leaves draft dialogue and unresolved puzzle layouts, timings, and bindings for later approval.
