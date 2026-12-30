---
name: plan-repaired-feature
description: Plan one Repaired Unity feature or implementation slice before coding. Use to refine behavior, define acceptance criteria, or prepare a feature specification and separate task plan for student approval.
---

# Plan one Repaired feature

Through HA04 apply the temporary workflow in AGENTS.md first. Plan independently approved slices on a shared package branch with one PR per package. Send drafts to the coordinator for documentation.

Follow the project workflow in `AGENTS.md` and `CLAUDE.md`.

1. **Read the project.** Read the root guidance, then `Docs/HLD.md`, `Docs/Backlog.md`, `Docs/Specs/README.md`, and relevant specs, runtime code and Editor tooling. Inspect Git status and preserve existing work. Use specs 04 and 03 as examples of the core format and an incremental slice. Verify dated claims in `Docs/HA02-Preparation.md` against current files.
2. **Bound the feature.** Identify the player goal, backlog item, milestone and place in the Explore → Investigate → Solve → Report loop. Keep HA02 within the prototype loop from Mara's request through the bird diagnosis, Ivo's measurement, the single replacement linkage and the return to Mara. Ask the student about unresolved behavior or scope decisions before treating them as settled. Label open decisions and continue independent planning while awaiting answers.
3. **Define behavior and ownership.** Describe entry conditions, input, feedback, success, retries, closing and re-entry as applicable. Verify the current owners before proposing changes. Reuse PlayerInteraction's single E input path and nearest eligible target selection, HorizontalMovement for horizontal movement, PrototypeProgress for stage transitions, Inventory for unique rewards, and the existing dialogue or puzzle UI for presentation. Specify modal input locks, control restoration, duplicate prevention and reset behavior where relevant. Plan scene and prefab changes through Unity Editor tooling.
4. **Write the feature specification in `Docs/Specs/`.** Update the applicable spec or use the next unused number for a new one. Keep the five headings **Goal**, **Acceptance criteria**, **Edge cases**, **Examples** and **Out of scope**. Use stable feature-prefixed IDs and observable Given/When/Then criteria. For an incremental slice, preserve the broader criteria and identify which are covered or deferred. Preserve historical verification evidence and its attribution.
5. **Write a separate task plan in `Docs/Plans/`.** Use [the task plan template](assets/task-plan-template.md). Split the feature into small, independently reviewable tasks and map each to spec criteria. Record prerequisites, expected changes and observable verification. Include relevant regressions such as movement, door transitions, targeting and modal controls. For UI work, include 1280×720 readability where applicable. Distinguish compilation, Edit Mode, Play Mode, Console and Windows-build evidence as applicable. Describe temporary fixtures and cleanup when needed.
6. **Check and hand off.** Confirm every in-scope behavior has a criterion and verification method. Surface conflicts and unresolved decisions. Draft the planning Dev Log entry with personal verification and time left for the student. Present the spec and task plan for explicit student approval before implementation. Plan one branch and one PR per task under the project workflow. Confirm the merge before recording completion through a subsequent authorized documentation change or task branch.

## Don't

- Implement gameplay, edit scenes or settings, or stage, commit or push changes during planning.
- Treat an unresolved decision as approved or expand approved scope without renewed approval.
- Overwrite historical evidence or mark an unrun, blocked or deferred check as passed. Attribute student-reported results separately from current agent checks.
