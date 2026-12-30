# Chapter notebook migration · approved 2026-12-29

The student approved NB-C1..4 and the successful-P2 acquisition mapping, preserving original wording, controls, locks, reset and Prototype regression. Implementation proceeds in the existing A1 branch under the explicitly expanded approved scope, with final complete-package review. No further design approval is required for this scope.

Preserve the approved Prototype NotebookUI, clue wording, controls and tests. Latest student preservation decision supersedes the redesign exclusion. Chapter migration is now wired alongside Ivo/P2; current focused evidence and limitations are recorded in Plan09.

## Goal and acceptance

- NB-C1 Preserve N/Esc/Close, current objective, one read-only existing clue entry, 1280×720 readability, owner locks, same-frame E/N priority, held-input safeguards and no stacking with dialogue, puzzles or ending. No new history, hints, tabs or editable notes.
- NB-C2 Approved acquisition mapping: show the existing Lina earlier-repairs clue after successful P2 GearTest, derived from ChapterRunState.IsPuzzleComplete(GearTest). Do not grant on Ivo introduction, failed test or notebook open. The student approved this exact mapping on 2026-12-29.
- NB-C3 Read current ChapterWorld.Run and objective without duplicate mutable progression. Revisit/travel preserve collection. Replay/new-run clears collected status and closes the panel. Instance replacement and disabled objects release only owned locks. Final ending remains undisturbed.
- NB-C4 Add deterministic availability/reset and Play Mode modal/input checks. Retain historical notebook/Prototype tests. Test one failed P2, successful P2, travel, reopen, fresh run, Replay integration when available, dialogue/puzzle locks and visual legibility.

## Scope, ownership and dependencies

Proposed A-owned presenter/adapter and chapter scene wiring through Editor tooling, retained tests and coordinator documentation. Prefer narrow existing input-lock interface if necessary; preserve Prototype API and behavior. No puzzle-model changes or new clue content. Depends on approved mapping, existing R01/R02c/R03 and later actual P2 integration. Test fixtures distinguish seeded state from full route evidence. Decide package placement before implementation to preserve one task/branch/PR and reviewed content. Not folded silently into original R03 scope.

## Implementation plan

1. Confirm acquisition mapping and package boundary.
2. Author isolated state reader/presenter and tests.
3. Wire panel through Editor tooling, verify locks, controls and reset.
4. Independent review, student checks, exact review record and student Git handoff.

Status: implemented and functionally verified in the existing A branch. Exact clue wording and successful-P2-only mapping retained. Fresh-run reset, input locks, same-frame N/E priority, close/reopen, owner replacement and travel persistence have focused evidence in Plan09. Student manual acceptance, complete-package independent review and committed-content comparison remain pending. Editor Replay/final playback are now integrated and verified in Docs/Verification/ChapterRoute.md; production audio and Windows route acceptance remain pending.
