# C HA04 production evidence and integration contract · 2026-12-30

Expanded C1 scope is explicitly student-approved under Spec18/Plan10. Entire expanded package needs renewed independent review. No commit/push/merge/PR. No shared Chapter scene/controller, global DevLog or workflow edits by this execution.

## Actual current implementation

- Original deterministic runtime effects in ChapterAudioSynthesis: 31 named cue recipes, including success and neutral retry jingles. No source samples or protected musical material. Runtime clips are generated on demand; this is not a claim that every scene event has been bound.
- ChapterAudioPresentation owns three 2D sources (music/effects/recording), procedural cue cache, music priority, Mara playback, song→one-second silence→spoken message, cancellation and destruction cleanup. No progression/input authority. Missing media returns false, never a silent substitute.
- ChapterCreditsOverlay owns a read-only scrollable credits surface and Back. Show refuses missing/blank text. It has no run-state or Replay authority. A must expose the approved post-message Credits action.
- HA04AudioSetup is explicit/additive/idempotent for a given host; no on-load scene mutation/save. It binds existing expected .ogg paths only. Credits export uses actually cleared TSV rows, deduplicates identical notices, supports @file for verbatim multiline text, and rejects missing/uncleared rows. The current exported HA04Credits.txt includes C project-code/decor notices only; final shipping-art/font/audio notices must be consolidated before submission.

## Integration contract (A-owned changes only)

1. Add/configure one ChapterAudioPresentation via HA04AudioSetup.CreateOn(host). Call StartGameplay once when the fresh Chapter begins.
2. Bind actual accepted actions/events to PlayCue: Footstep, DoorEnter, DoorExit, Interact, Button, Continue, PanelOpen/Close, ScrewTurn, PlateLift, Wind, Inspection, DragStart, Snap, Return, GearTest, Pickup, MaraReturns, Install, WingTest, DigitChange, BoxUnlock, Rotate, WireAttach, CircuitTest, SymbolTurn, Latch, FinalSnap, SuccessJingle, RetryJingle. Do not play reward sounds on rejected or duplicate grants. Dialogue SpeechPulse can use GetCueClip while preserving its current per-speaker pitch/cadence.
3. Replace only the silent vocal timer with PlayMaraVerse(completed), preserving the existing owned locks and authored finish. If HasMaraVerse is false, mark source intake blocked; do not claim production readiness.
4. Final sequence: PlayFinalRecording(messageStarted, completed). Set the existing exact message when messageStarted fires; make Replay and approved Credits available only at completed. Gameplay music stays paused after final. StopAllForReplay cancels callbacks. Preserve existing Mara/component/progression guard and noninterruptible playback.
5. Add ChapterCreditsOverlay; SetCredits(final exported TextAsset). Credits button invokes Show; Back invokes Hide and returns to the unchanged final message. Existing completion locks remain A-owned.
6. Unity configure audio imports explicitly after source intake: Music Streaming/Vorbis; voice clips DecompressOnLoad/Vorbis initial quality .8. Student checks listening/mix and actual settings. Originals never re-encoded in place.

## Commands and outcomes

C lane: external process query found no Unity.exe, so installed6000.3.28f1 was launched hidden on C, PID68316; log ../C-HA04-editor.log. Initial full import compiled successfully. No duplicate Editor launch.

- `script recompile_status`: completed, failed=false, errors=[], compilationFailed=false.
- Initial `test run --mode EditMode --filter DecorSampleTests --async-tests true`: 3/3 failed because the approved helper had not yet configured imported PNG settings. This is retained as a real initial failure.
- `script eval` called existing `DecorSampleImport.Configure()`, touching only the three pilot imports. Repeated focused DecorSampleTests: 3 total, 3 passed, 0 failed/skipped/inconclusive.
- Initial `test run --mode EditMode --filter HA04AudioCreditsTests --async-tests true`: 3 total, 3 passed, 0 failed/skipped/inconclusive. Covered all deterministic/bounded cue samples, invalid inputs and credits Show/Hide. Current Console ground truth then0errors/0warnings.
- Final recording message-start API and a retained lifecycle probe were added; compilation completed cleanly. A fourth focused regression now checks verbatim multiline/duplicate/uncleared credit export.
- A later verification-order error entered Play Mode while an asynchronous EditMode rerun still reported running. Unity TestRunner then raised missing test-tree/PostbuildCleanup/scene-restoration errors. That rerun and lifecycle probe are invalid/incomplete, NOT passes and not diagnosed as a gameplay defect. At that exit Console ground truth9framework errors/0warnings. The earlier completed3/3 is separate historical evidence, not a final four-check result.
- `editor.playmode stop`; readback playing=false, active scene dirty=false. `editor quit` returned exitCode0, saved=[], discarded=[]. External process query afterward returned no Unity.exe. Lane released to B.
- Required next C slot: complete only the four-check EditMode group and wait for status completed; separately enter Play Mode and invoke HA04AudioCreditsTests.VerifyInPlayMode; wait for HA04_AUDIO_LIFECYCLE_PASS; stop without runtime save; inspect Console. No comprehensive suite is requested here.

No in-game variant use, Chapter audio binding/listening, final credits completeness, full route/regression or Windows pass is inferred from isolated C results.

## Media/source status

One original60s instrumental gameplay take was generated with Sound from the exact preserved Docs/Prompts/GameplayMusic-v06.md caption. Cloud WAV11520044bytes and continuation819531bytes exist. Prescribed nonterminal local save failed for both; no local WAV/continuation or shipping Gameplay.ogg is claimed, no unsafe retry/provider switch/regeneration performed. Python helper metadata checks pass; failure cause is not established. Required final listening, loop, export and account-appropriate publication confirmation remain pending.

Official OpenAI Terms of Use was read2026-12-30 at https://openai.com/policies/terms-of-use/ (effective January1,2026). It assigns output rights as between the parties to the extent permitted by law, notes nonuniqueness and third-party output exceptions, and references applicable service/publication terms. This general reading does not establish the student's regional/account/audio-specific clearance or training setting. No unverifiable licence or opt-out history was entered.

User originals still required: ArtSource/Audio/Voices/MaraVerse.wav (or original FLAC/OGG), LinaSong.wav, LinaMessage.wav, plus composer/performer/source permissions and exact original records. Working outputs expected at Assets/Audio/Voices/MaraVerse.ogg, LinaSong.ogg, LinaMessage.ogg. No new voice/lyrics/melody invented. These source dependencies do not block code/credits/variant work.

## Session notes for coordinator DevLog

Goal: approved C production audio/credits/provenance and pilot closure. Model: ChatGPT/Codex, one C agent. Accepted: student approved C scope, neutral retry and Credits/Back placement. Produced: isolated code, focused checks, updated real-source ledger/prompt/direction/compliance, partial C notices export. Preserved all old sources/dirty work. Initial failures and invalid overlap are reported above. Remaining final focused rerun/runtime probe, scene binding, source/media clearance and independent review are pending. How I verified it and Time spent remain for the student. No shared DevLog edit.
Editor binding convenience: HA04AudioSetup.CreateCreditsOn(host) is additive/idempotent and binds the current exported TextAsset if present; it never saves a scene. This final source addition remains within the scheduled clean compile/focused verification slot.

## Coordinator final corrected verification — 2026-12-30

This section supersedes earlier statements that the final four checks and lifecycle were pending, without erasing the initial failures/invalid overlap. No source correction or valid test was restarted after recovery. Coordinator took the sole lane after confirming no Unity.exe and paused the pending C turn; launched one hidden Unity6000.3.28f1 C Editor, PID69536, with fresh external log C-HA04-final-editor.log. Initial Pipeline lookup during startup was unavailable; no test ran then. After ready, compilation status reported failed=false, errors=[], compilationFailed=false.

Actual commands: `unity command --project-path . script recompile_status`; `test run --mode EditMode --filter HA04AudioCreditsTests --async-tests true`; `test status --detail full` (explicit completed4/4 before any PlayMode); `editor.playmode start`; `--result-only script eval` invoking retained HA04AudioCreditsTests.VerifyInPlayMode; `console get --tail8`; readback of playing/probe count/scene dirty; `editor.playmode stop`; readback; `editor quit`.

Final four cases passed4/4, zero failed/skipped/inconclusive, duration0.39s: cue recipe determinism/bounds/coverage, invalid inputs, real Inter-backed credits Show/Hide, and verbatim multiline notice export/rejection. Valid pilot3/3 was not rerun. Separate PlayMode emitted `HA04_AUDIO_LIFECYCLE_PASS: playback sequence/message cue, final music priority, cue validity and Replay cancellation.` Both disposable probe objects were removed (count0); active scene dirty=false. The separate host prevents target StopAllCoroutines from cancelling its own test.

One Editor Search startup ArgumentOutOfRangeException occurred entering PlayMode, exclusively UnityEditor.Search.SearchDatabase/GetDefaultSearchDatabase/SearchInit.IndexationOnStartup; no game frame. Preserve that diagnostic and do not claim a completely clean Console: live final ground truth1error/0warnings. The lifecycle pass is independently observed; no cosmetic rerun or Console clearing was performed. Stop confirmed playing=false, dirty=false. Quit returned exitCode0, saved=[], discarded=[]. External evidence beside worktrees: C-HA04-tests-final.xml, C-HA04-final-console.txt, C-HA04-final-editor.log. Final in-game/production/Windows clean acceptance remains required later.

Exact paired font fingerprints (runtime and untouched ArtSource copies match): Inter-Regular.ttf SHA256 FC87DAEF80EBD62CA64506A7BCB999172FCB57F2AB3B022899DA2F23FE3CB46C; Inter-LICENSE.txt SHA256262481E844521B326F5ECD053E59B98C8B2DA78C8EE1BDBB6E8174305E54935A. Existing non-credit LegacyRuntime usage is not assigned an invented identity/licence. The approved Inter source can be bound across shared UI by A during integration if needed.
Final data-export correction: independent re-review found HA04Credits.txt still held only the two pre-font notices. Coordinator completed the already-approved Inter/notice correction by validating all seven real cleared TSV rows, resolving each @notice-file verbatim, ordinal-deduplicating in input order and writing the text with LF-separated notice blocks, matching the tested exporter rules. This was a standalone data export while A held the Editor lane, not a Unity helper invocation. The entire exact Inter licence text is now included; no notices were invented. No source or test rerun was required. Partial C credits still do not certify final external art/audio/shared-font coverage.
