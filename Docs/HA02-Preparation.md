# HA02 preparation - 2026-11-25

Status: documentation review only. No gameplay implemented in this session.

## Sources and required scope

Read the actual Home Assignment 02 - Prototype(1).docx, Docs/HLD.md, Docs/Backlog.md, Docs/DevLog.md and all ten existing feature specs. The brief requires a playable loop, root CLAUDE.md, specs written before features, a Windows build zipped on a GitHub Release, and an honest session-by-session Dev Log. The student tests and commits every working step herself. Submission is the repository link before Lesson 7; add the lecturer if private. The brief states 5 points lost per late day and no acceptance beyond 7 days without explicit approval.

The HLD's full chapter ends with Mara taking the bird home unfinished and a bakery epilogue. The Backlog explicitly schedules that for Lesson 10. Lesson 7 demonstrates one complete Explore -> Investigate -> Solve -> Report cycle:

Accept Mara's request -> inspect/diagnose the bird -> travel through Village Street to Ivo -> measure the linkage -> obtain one replacement part -> return and report -> prototype completion screen.

Use three placeholder locations and shortened authored dialogue. Basic inventory, feedback, and state retained across locations are required. Five interiors, the spring/parcel/stand puzzles, full notebook, full menus, save/continue, full story ending and polished assets are later milestones. Replay/Quit are useful existing spec commitments, not a requirement for the full HA03 menu flow.

## Verified repository state

Working repository: C:/UnityProjects/Repaired-Repo, remote https://github.com/naghmashoofi/Repaired.git. The separate Repaired folder was not treated as the working copy.

- Unity 6000.3.28f1. URP 17.3.0 with 2D template assets; Input System 1.20.1 and activeInputHandler: 1 (new system only). Existing log identifies Universal 2D as the original template.
- Scenes: MovementTest, Prototype, SampleScene, plus the URP2D template scene.
- HorizontalMovement uses A/D and arrows, subtracts opposing inputs, writes horizontal velocity in FixedUpdate, preserves vertical velocity, and has no jump action. Saved player settings include speed 4 and locked rotation. MovementTest has the frictionless collider material.
- Prototype has Repair Shop, Village Street and Ivo Workshop roots, four door triggers, destination spawns, one player, location label and interaction prompt. Runtime scripts exist for interaction selection, prompts and location switching.
- No inspection panel, authored dialogue, inventory, progression authority, diagnosis, measurement or completion implementation exists in the inspected runtime scripts.
- Historical Dev Log reports movement and doorway Play Mode successes. These are historical reports, not new passes. No Unity process was visible and no Unity CLI command resolved in this shell. No Play Mode or Console validation was performed this session.

## Findings to resolve before calling the prototype ready

1. SampleScene is the first enabled build scene; Prototype is second. Set the intended entry scene through Unity when preparing the build. Otherwise the executable can start in SampleScene.
2. Prototype's player collider has no physics material, unlike MovementTest; its builder does not assign the frictionless asset. Recheck real movement speed on the ground and both wall collisions in Prototype before accepting MOV criteria. No fix made here.
3. The builder recreates and saves Prototype. Do not rerun Build on an evolved scene without accounting for existing work. Extend scenes through the Editor without losing authored content.
4. The existing spec index says Main Menu on completion while spec 10 says Replay/Quit and defers the main menu. Index corrected to follow spec 10.
5. Spec 01 describes previously implemented movement retrospectively; do not claim it was written before that implementation. Existing Session 3 records earlier work; its date and verification fields require the student's review, not invented corrections.
6. Movement/location acceptance remains partly unverified in the current scene; location preservation of inventory/stage cannot pass until those systems exist.

## Small implementation steps

Each step gets a reviewed spec, one focused implementation session, Play Mode checks, an honest log draft, then the student's own commit. Do not implement any of these during this preparation session.

1. Baseline check: run MOV-1..7 and LOC-1..6 where applicable in Unity; address confirmed movement regressions separately. Keep existing uncommitted location work.
2. Object inspection slice: implement spec 03's next-slice addendum. Reuse E interaction; add one readable object panel, close behavior and input blocking. No quest state yet.
3. Basic authored dialogue UI: add Mara's opening conversation with one-line advancement and safe closing; spec 04. Define incremental checks without pretending later conversations are implemented.
4. Session progression and objective text: connect request acceptance and inspect objective using the single authority in spec 06. Implement transitions incrementally with their actual producers.
5. Diagnosis: add the three observations and retryable fault selection, then direct the player to Ivo; spec 07.
6. Inventory: one visible unique linkage item and reset behavior; spec 05. Verify actual reward integration in the next step.
7. Ivo conversation and measurement: readable ruler, number entry, correct/wrong/invalid feedback, one reward and return objective; specs 04/08. Resolve the existing optional wording for 012 before coding (proposal: accept as integer 12).
8. Report and ending: gate Mara's report on stage and item, show Prototype Complete, Replay and Quit; specs 04/10. Replay resets all state.
9. Whole-loop regression: all spec 09 retries, early visits, repeated interactions, location preservation, and two consecutive playthroughs. Finish deferred criteria and resolve any remaining spec ambiguities before claiming passes.
10. Windows packaging: intended entry scene first, build under ignored Builds/, run outside Editor, zip the entire build folder. Student publishes Release, commits/pushes and submits after reviewing the checklist.

## Context-kit search result

The Lesson 4 context-kit templates were not located in either local Repaired project, unity-kit, or the Library title/content search. unity-kit contains Claude permission settings, not the context-kit templates. Unity scene templates are unrelated. Lesson 4 slides were found as search results, but that is not evidence of having the actual kit. These drafts follow the assignment brief and existing project docs. Compare with the real kit if supplied; do not claim template compliance yet.

## Git preservation and review

At inspection start: modified Docs/DevLog.md and ProjectSettings/EditorBuildSettings.asset; untracked .vsconfig, Assets/Editor plus meta, Prototype scene plus meta, Interaction and Locations folders plus meta, CLAUDE.md and Docs/Specs. HEAD: 8792c64. These were pre-existing, not produced by this session.

This session edits documentation only: AGENTS.md, CLAUDE.md, this plan, spec 03, spec index and an appended Dev Log draft. HLD, Backlog, source code, scenes, settings and existing log text are preserved. No commit, push, scene regeneration or build was performed.

Before submission: test the complete Editor loop with no Console errors; run the Windows build yourself; retest every acceptance criterion; review each script; fill personal Dev Log verification/time; commit and push all intended work yourself; verify a clean Git status; publish the zipped build on a Release and submit the repository link.
