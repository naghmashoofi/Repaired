# R02 · Dialogue and Puzzle Handoff task plan

- **Specification** — [Spec 14 · Dialogue and Puzzle Handoff](../Specs/14-DialogueAndPuzzleHandoff.md)
- **Backlog item and milestone** — [Must · linear speech bubbles, contextual revisits and direct handoffs](../Backlog.md), [R02 · redesigned chapter integration](02-RepairedRedesignMigration.md#redesign-roadmap). Depends on [R01](03-RunStateAndObjectives.md).
- **Student approval** — The student approved the five documentation paths on 2026-12-21 and all 15 Spec 14 criteria and the sequential R02a → R02b → R02c plan on 2026-12-22. That approval covered documentation only. On 2026-12-23 the student separately authorized R02a. On 2026-12-25 the student approved the R02b design revision and implementation. R02c was subsequently authorized under A1 on 2026-12-27.
- **Open decisions** — The player controls are settled. Exact story text, individual puzzle entry points beyond the R01 contract, scene placement and production audio remain with their later tasks.
- **Historical planning baseline · 2026-12-21** — Local `main` and `origin/main` were both at `f4a6078b7a894cf8594090d6d841c72d71d7bd3c`. R00, R01a and R01b are merged. Preserve the pre-existing untracked `.vsconfig`. Recheck status, base and task authorization before each branch.
- **Revalidation · 2026-12-22** — Local `main` and `origin/main` matched at `7bf3c0c56ad9c5155b3f3a23311d0ba7475c092c`. PR #7 changed the Stop hook, its tests and documentation, and the Dev Log. The shared input, Prototype and R01 code and tests were unchanged.

## Shared boundaries

Use the existing [PlayerInteraction](../../Assets/Scripts/Interaction/PlayerInteraction.cs) and `IInteractable` for nearest eligible E dispatch. [HorizontalMovement](../../Assets/Scripts/HorizontalMovement.cs) owns horizontal velocity. Both components already expose `SetInputBlocked(owner, blocked)`. Acquire and release movement and interaction locks independently with the owner overload on each. Leave their source, notebook priority and startup key guards intact.

[Prototype dialogue](../../Assets/Scripts/Dialogue/DialogueUI.cs) displays one speaker, supports cancellation and closes before its final callback. [Ivo's existing interaction](../../Assets/Scripts/Dialogue/IvoDialogueInteractable.cs) uses another E for measurement. Preserve those behaviors. Reuse the project's uGUI controls, new Input System event handling, validation and owner cleanup patterns in a separate presenter. Do not run the Prototype scene builder or setup commands.

The presenter needs only ordered lines, speaker anchors, player references, a camera and a completion action. Keep the caller responsible for selecting content and reporting the appropriate event to [ChapterRunState](../../Assets/Scripts/Progression/RunState/ChapterRunState.cs). Give each opening a distinct identity. Check that identity, the run, milestone and intended destination before accepting a callback. No global manager, new input map, graph editor, assembly migration or shared puzzle engine. Leave `PrototypeProgress`, `Inventory`, R01, legacy tests, saved scenes, packages and build settings unchanged.

### Reusable test setup

For each task use the same small **unsaved Play Mode fixture** in the Editor or a disposable project copy. Use a 2D camera, ground, a player with the existing movement and interaction components, two distinguishable speaker anchors, an NPC trigger, a nearby doorway and another eligible object. Include a prompt, temporary objective for layout checks, one EventSystem with `InputSystemUIInputModule` and the proposed dialogue prefab. Use brief, clearly marked test content. No real shop, story or puzzle is needed.

Use Unity Editor operations or Editor tooling for the prefab and temporary objects. Record setup and teardown steps for student reproduction. Discard the fixture, temporary scripts and their metadata after checks. Restore test devices and input settings, remove temporary listeners and verify the saved project diff. Keep the authored prefab and retained Edit Mode tests. Never save a fixture over Prototype.

## R02a — Read and close a conversation

- **Goal** — Start a conversation with E, follow alternating speakers and finish with a fixed, clickable Continue button while the world stays blocked.
- **Scope** — Add the small presenter and line data under `Assets/Scripts/Dialogue/Chapter/`, a reusable `Assets/Prefabs/Dialogue/ChapterDialogue.prefab` and `Assets/Tests/EditMode/ChapterDialogueTests.cs` with corresponding Unity metadata. Use a test caller for the NPC. Author the bubble and button through the Editor. Use complete lines in this first isolated slice. R02b adds reveal and sound. R02c adds run-aware handoff.
- **Dependencies** — Merged R01, approved specification and plan, explicit R02a implementation authorization.
- **Proposed branch** — `codex/r02a-speaker-bubbles`
- **Completion status** — **Complete and merged on 2026-12-25** via [PR #9](https://github.com/naghmashoofi/Repaired/pull/9). The first two independent reviews failed. Approved corrections resolved F01, F02 and F01-R. The third independent review passed all eight applicable criteria (R02-01 through R02-07 and R02-15). At R02a closeout both later tasks still required separate authorization.

### Final review and merge evidence · 2026-12-25

The student staged and verified the changes, committed and pushed the approved implementation, authorized the draft PR and personally reviewed and merged it. Pre-PR and post-merge integrity verification passed. All 15 approved paths, normalized Git blobs and file modes were preserved. The reviewed diff contained 1,419 insertions and 11 deletions.

- Previous main (first parent) — `6286d4ec06c77e85049c223344a4933c899cbe0e`
- Approved implementation (second parent) — `a1577685a351000932b6dbd6a15ab9cb87dd93b8`
- Merge commit — `1940abae53aad64143a27d5ae7b71c19d43a610c`
- Identical implementation and merge tree — `b173d2a9969938b391a8ed24b6d9f805d09e4b52`

Codex fast-forwarded local main and confirmed that HEAD, main, origin/main and live GitHub main matched the merge commit. The identical trees made a gameplay rerun solely for the merge unnecessary. The automated counts below overlap and must be read separately.

| Verification | Result | Evidence |
| --- | --- | --- |
| Targeted Edit Mode | 42/42 | Automated tests |
| Complete Edit Mode | 75/75 | Automated tests including the targeted suite |
| Corrected AssertPoint | 26/26 | Automated reproduction assertions |
| Automated Play Mode regression | 161/161 | Dialogue and Prototype through Replay |
| Extended F01-R | 78/78 | Automated input and recovery assertions |
| Latest targeted student verification | 5/5 | Physical input, Session 46 |
| Historical manual dialogue verification | 8/8 | Student-confirmed, Session 42 |
| Historical manual Prototype regression | 48/48 | Student-confirmed, Session 42 |

The full manual Prototype regression was not repeated after F01-R. Input validation remains bounded to the approved compatibility contract. Codex observed zero Unity errors and one known Visual Studio UDP messaging warning after synchronization, with no demonstrated gameplay impact. Windows build verification remains deferred. Final chapter integration remains future work.

### F01-R correction evidence · 2026-12-25

The second reviewer showed that Point could resolve to the correct mouse while a processor returned zero for every position. In a disposable project, the retained AssertPoint fresh click worked, then three clicks missed, both locks remained held and an invalid opening succeeded (exit 2). With the correction the same probe passed 26/26 (exit 0). The wrapper now expects the rejection diagnostic. Active loss released both dialogue locks without completion. A restored fresh click reached line two.

For R02-07, check both enabled PassThrough actions before taking locks, during dialogue and before advancing or finishing. Require Vector2 for Point and Button for Left Click when declared. Reject action and effective binding processors or interactions, composites, duplicate and unknown paths. Require one mouse position and one left button on the same enabled mouse. Allow the existing optional Pen position/tip, Touchscreen touch*/position and touch*/press, and XRController trigger paths. A missing layout declaration still requires all other checks. Report one error per rejected opening and interrupt silently on active loss. This policy does not detect OS failures, custom device behavior, overlays or arbitrary external interference.

Unity 6000.3.28f1 compiled and passed 42/42 targeted and 75/75 full Edit Mode tests. The previous 161/161 Play Mode checks passed, including F02 in both orders and Prototype through Replay. A separate overlapping probe passed 78/78 using the actual default and project UI assets, processed Point and Left Click, final-line and between-press-and-release faults, independent owners, progression and recovery. Two earlier probe runs sampled raw input after yielding and failed. The corrected probe sampled in the same input update. The warmed input check measured zero managed bytes across 10,000 calls on the calling thread. See the external F01R-Dec25 package for commands, source, XML, traces and logs.

**Student verification · Session 46 · 5/5 passed** — Physical clicks advanced one line. Processed Point and processed Left Click each rejected opening and silently interrupted the final line. Restoring valid input recovered interaction and fresh entry. Simultaneous E and mouse-down left line one visible. A fresh press after opening advanced once on release, consistent with F02 and automated checks 23–34. Held movement resumed after closing and interaction required a new E press. No unexpected errors or warnings were reported.

**Final inspection** — Codex observed both actions OK, the interaction prompt and 12 opens / 10 finishes after two interruptions. Play Mode ended without saving. The temporary scene, helper and metadata were removed from the disposable project. See F01R-Dec25-evidence-cleanup/inspection.md. Session 42’s 8/8 and 48/48 are historical. The F01-R Prototype rerun through Replay was automated only. The targeted and full suites overlap, as do the Play Mode probes. Read each count separately.

### Correction evidence · 2026-12-23

The first review found that a missing Left Click action could leave both controls locked (F01, R02-07). It also raised an unverified opening-frame ordering issue (F02, R02-04). Its headless fresh-click control failed, so the review could not establish F02. Session 39 and the original results below describe the earlier implementation only.

**Before editing.** In a disposable Unity 6000.3.28f1 project the original 12 targeted tests passed. Removing Left Click mid-conversation left the presenter open with one movement and one interaction lock. Opening without it succeeded with visible UI and both locks. The subsequent input probe first demonstrated that a fresh click advanced exactly one line. With E and mouse-down queued together, processing PlayerInteraction before EventSystem advanced to line two on release. Processing EventSystem first or holding the mouse from a previous frame kept line one. This confirmed F02 before any correction.

**Corrections.** ChapterDialogue checks the current active UI module and enabled Point and Left Click actions for position and left-button bindings on the same enabled mouse. Invalid openings log once before locking. Input loss uses the existing interruption path, including on the final click. ChapterContinue discards presses delivered on the frame it becomes visible. Six new Edit Mode cases cover missing, disabled and incorrectly bound actions and restoration. A seventh models a press on the opening frame and a later release.

| Corrected check | Result and evidence |
| --- | --- |
| R02-01–03 | Automated fixture passed target selection, approaches, held E, duplicate opening, line order and both 1280×720 edge geometry checks. Bubble bounds were 16–492 and 788–1264, with Continue fixed at (640, 61). The student confirmed readability at both edges on 2026-12-25. |
| R02-04 | A virtual mouse and keyboard drove real Input System actions. The probe explicitly ordered player and EventSystem updates. Earlier press, simultaneous player-first and simultaneous UI-first all stayed on line one after release, advanced once on a fresh click and ignored the stale callback. Retained tests cover duplicate notifications. |
| R02-05–07 | Missing and disabled Point and Left Click each interrupted a one-line exchange without finishing, preserved external owners, rejected reopening without locks or visible UI and recovered at line one. Walking, gravity, independent releases, both closing E orders, fresh E and anchor loss passed. |
| R02-15 | A rebuilt automated route passed through Replay at 1280×720, including all four doors, both puzzle retries, solved revisit, notebook, report and held-key reset. The 33 existing Edit Mode cases passed. |

**Commands and evidence.** The external Corrections folder contains commands, source, XML and logs. Unity ran with `-batchmode -projectPath <copy> -runTests -testPlatform EditMode -testResults <xml> -logFile <log>`. The graphics run used `-screen-width 1280 -screen-height 720 -testFilter CorrectionTests`. Its temporary UnityTest entered Play Mode and passed 161/161 assertions (81 fixture, 80 Prototype, including button and target preconditions). This replaces the earlier 112-check probe for this correction. The Editor Console started at zero errors and warnings and finished with four expected invalid-opening errors and zero warnings. The targeted `-nographics -testFilter ChapterDialogueTests` run passed 19/19. After removing probe files and comparing copied assets, the unfiltered `-nographics` run passed 52/52, zero failed, skipped or inconclusive. All three exited 0. The full log contained eight expected validation errors and the existing rejected inventory grant. No final C# errors or warnings. Batch licensing logged a token refresh failure without blocking execution.

**Earlier correction attempts and limits.** A missing UnityEngine import caused CS0103 and was corrected. The first two probes sampled gravity too early. Waiting for physics time and using a collider fixed the fixture. A frame-count timeout then expired before the wall check, so the probe used a real-time timeout. A 640×480 run passed 158 checks. Setting a custom view without graphics produced three Editor errors. Graphics-enabled runs passed 81 fixture checks alone and then 161 combined. Tests injected input, populated fixture candidates directly, positioned the Prototype body near targets and assigned measurement text. Physical checks followed in Session 42. No Windows build was run.

### Corrected R02a student verification · 2026-12-25

**Dialogue fixture · 8/8 passed.** The student used a physical keyboard and mouse. Fresh clicks advanced once. A held mouse press and simultaneous E and mouse-down left the first line visible. Removing Point or Left Click before opening produced the expected rejection without locking movement. Removing either on the final line interrupted the conversation without a finish. Restoring both actions allowed door and object use and a fresh conversation at line one. Held movement resumed after closing and E required a new press. At both screen edges the text and pointer were clear, Continue stayed fixed and the bubble followed the speaker.

**Prototype · 48/48 passed.** The student repeated movement, boundaries, targeting, notebook priority, Mara cancellation and acceptance, diagnosis and retry, travel and Ivo's introduction. Manual entry of 10 gave short-measurement feedback. Entry of 12 awarded one linkage. The solved revisit gave no duplicate reward. The notebook retained the clue. The student completed the return, report and Replay and verified held-key safeguards, fresh input and reset. The original UI remained intact without R02a bubbles. The student reported no unexpected Console errors or warnings.

**Editor inspection.** Codex discarded the runtime fixture and removed its helper and metadata. After the student's Replay, Prototype alone was active at 1280×720 with Talk to Mara, no linkage or clue and no chapter presenter. Compilation succeeded. The live Console reported 0 errors and 0 warnings after Replay and again after exiting Play Mode. Prototype returned to Edit Mode without unsaved changes. Session 42 distinguishes earlier diagnostics from these live readings. All 15 files matched the correction inventory before finalizing the two documents. The automated totals above come from the correction run.

### Original implementation results · before independent review

| Acceptance criterion | Verification method | Status and evidence |
| --- | --- | --- |
| R02-01 · entry | Play Mode. Approach from both sides, swap nearest NPC and door, test a tie, inactive NPC and out-of-range E. Match prompt to the sole action. Hold E across entry and retry opening. Expect one exchange at line one. | Passed in Play Mode. Both approaches, nearest door, door tie, inactive NPC, range and held entry matched the prompt. |
| R02-02, R02-03 · speakers and fit | Edit Mode. Assert the supplied line order and speaker changes. Play Mode at 1280×720. Use NPC → NPC → Celestia → NPC, a single line, wrapped text and a split turn. Move anchors and camera, including left and right margins. Check one simple placeholder bubble with a pointer toward the current speaker even at the edges, legible contrast, complete text, clear faces and objective, and a stationary bottom-center button. Capture both edges and review the NPC-led exchange. | Passed. The agent checked line order and both edge captures at 1280×720. The student confirmed all five visual checks at both edges. |
| R02-04 · completed lines | Edit Mode. Count advances and final callbacks, including duplicate notifications and reopening. Play Mode. Click with the mouse and try holding, clicking outside, E, Esc, Enter and Space, including after focusing Continue. Require a fresh mouse press on Continue. Verify that keyboard submission and repeated notifications for one click cannot advance another line or finish twice. | Passed. Mouse down and release, focus, keyboard rejection, pre-open press, duplicate and stale delivery checked. |
| R02-05, R02-06 · controls | Play Mode. Open while walking. Try A, D, Left, Right, doors and objects. Check hidden prompt, zero horizontal velocity and continuing gravity in a falling fixture. Hold D and E through close. Separately press E on the closing frame in both input orders. D resumes, E needs release and a fresh press. Repeat with an independent owner on movement alone, interaction alone and both. Release each separately. | Passed in Play Mode. Both input orders, separate owners, gravity and recovery checked. |
| R02-07 · invalid or interrupted | Edit Mode and Play Mode. Try empty lists, whitespace, missing references and duplicate opens. Disable or destroy the presenter or current anchor mid-line and before finish. Expect a single diagnostic for invalid setup, no unintended finish, no residual locks or listeners and clean re-entry at line one. | Passed. Eight invalid Edit Mode cases plus interruption and re-entry in both modes. |
| R02-15 · baseline | Run the shared checks below for R02a. | Passed. The automated probe reached Replay. Separately, the student passed 48/48 manual Prototype checks. |

### R02a agent verification · 2026-12-23

The student authorized R02a only. Local main, origin/main and remote main matched `6286d4ec06c77e85049c223344a4933c899cbe0e`. The only prior change was untracked `.vsconfig`, unchanged by SHA-256. Unity 6000.3.28f1 on Windows created the prefab through `PrefabUtility.SaveAsPrefabAsset` in a temporary preview scene. This section covers agent checks. Student results are recorded separately below.

**Commands and results.** The connected Editor commands below followed `unity command --project-path C:/UnityProjects/Repaired-Repo`. The installed help and Pipeline listing were checked before testing.

| Command | Agent evidence |
| --- | --- |
| `script recompile` | After Unity rebuilt the assemblies, Pipeline reported `up_to_date` and `compilationFailed=false`. No compiler errors or C# warnings in Editor.log. |
| `test run --mode EditMode --async-tests true --filter ChapterDialogueTests` then `test status --detail full` | Final 12/12 passed. Order and speaker, duplicate and stale delivery, eight invalid cases, two anchor loss cases. |
| `test run --mode EditMode --async-tests true` then `test status --detail full` | Final 45/45 passed, including 21 run-state and 12 legacy tests. Both final runs had zero failures, skips or inconclusive tests. |
| `editor.playmode start`, `script eval` invoking temporary `R02Probe.Go()`, `editor.playmode stop` | 112 successful probe assertions across the unsaved fixture and Prototype, including button preconditions. These were coroutine checks outside the NUnit suite. |
| `console status` and `console get --tail 100` | Four intentional Play Mode errors for empty, blank, missing camera and missing UI input. Eight expected validation errors per final Edit Mode run plus the expected inventory rejection in the full suite. No warnings. After probe removal a fresh Play Mode load returned `Prototype Talk to Mara`. Live Console reported 0 errors and 0 warnings there and after stopping. |

**Earlier attempts.** Editor discovery initially failed. Some automatic compile hooks returned HTTP 400 during reload. Standalone `unity recompile --project-path C:/UnityProjects/Repaired-Repo --strict` exited 0 but its unsupported `console_status` query produced a tooling error on both attempts. The separate Pipeline commands above supplied the compiler and Console checks. The first targeted run passed 8/9 because the preview overlay had no sized view. Giving only the preview test a fixed canvas and camera yielded 9/9 and 42/42 before adding three more validation cases. An initial movement-release probe sampled before physics updated. Waiting for a fixed step resolved that probe failure. No measured speed claim is made.

**Reproduce the temporary fixture.** In an unsaved empty scene at 1280×720, use a 2D orthographic camera (size 4, z −10), ground at y −2, a dynamic player with frozen rotation, collider, HorizontalMovement and PlayerInteraction, a wired InteractionPromptUI, a top objective and one EventSystem with InputSystemUIInputModule. Instantiate ChapterDialogue. Put distinct 2-unit tall player and NPC placeholders at x 0 and 1 with head anchors just above them. Add overlapping trigger targets for the NPC, door and object (x 1, −1.5 and 2.1). Use temporary IInteractable callers with prompts and counts. Only the NPC's Interact calls `presenter.TryOpen(lines, player.GetComponent<HorizontalMovement>(), player, camera, () => finishes++)`. Use ChapterLine pairs with NPC “I heard a faint ticking by the window. Did you hear it too?”, NPC “It stopped when I came closer.”, player “Yes.” and NPC “I'll help you look.” Repeat with one line.

Follow the R02a rows above with physical controls. For the edge checks move the NPC and camera to x −6.85 and −0.4, then +6.85 and +0.4. The agent inspected both captures. The bubble spanned x 16–492 and 788–1264, pointers tracked x 59.5 and 1220.5, and Continue stayed at (640, 61). Try a separate blocker via each owner's SetInputBlocked overload and release movement before interaction. Disable the presenter, remove a head anchor and retry with valid references. Discard the scene and any temporary caller and metadata. The agent removed the virtual keyboard and mouse, temporary authoring and probe scripts and metadata. No input settings were changed.

**Prototype regression.** The probe loaded the saved scene in Play Mode, checked A/D, arrows, opposing directions, walls, no jump, prompt matching, N+E priority, Close and Esc, acceptance, incorrect casing then wing linkage, all four doors with one active root, ±5.2 spawns and objective continuity. It completed Ivo's introduction, used fresh E, submitted 10 then 12, checked the linkage, clue and solved revisit, reported to Mara and used Replay. The fresh objective, empty parts and notebook, closed panels, held D/N/E safeguards and fresh E passed. The probe positioned the body near targets and walls, queued Input System keys and mouse clicks, and assigned measurement field text directly. The automated probe did not exercise continuous walking between targets or physical typing. Prototype stayed first in build settings. Tracked assets, packages and settings matched the base. No Windows build or chapter integration was attempted.

### R02a student-reported manual verification · 2026-12-23

- **Dialogue fixture** — The student confirmed the conversation controls, readable text, bubble and Continue placement, and working door and object interactions after closing. All five visual checks passed at both edges. The student was satisfied with the placeholder appearance.
- **Prototype** — The student reported 48/48 manual checks passed, including physical keyboard and mouse input, manual measurement entry, travel, completion, Replay, startup input safeguards and final Console inspection. The student encountered no unexpected problems. These checks are separate from the 45 Edit Mode tests and 112 automated Play Mode assertions.

## R02b — Reveal characters and play temporary speech sounds

- **Goal** — Read a gently paced character-by-character exchange or finish revealing the current bubble without losing the next line.
- **Scope** — Extend ChapterDialogue, ChapterContinue, the dialogue prefab and ChapterDialogueTests. Add ChapterCharacterReveal for full-layout text visibility, ChapterSpeakerVoice on speaker anchors and one original placeholder under `Assets/Audio/Placeholders/` with Unity metadata. Preserve ChapterLine callers and the R02a input contract. No song, mixer system, final voices, narrative or puzzle work.
- **Dependencies** — R02a merged through PR #9 with documentation PR #10. Student approved the revised design, D1–D10 and this implementation only on 2026-12-25. Base `fb73fe6568eda621ad7ea23db9bec79d96c34580`.
- **Task branch** — `codex/r02b-character-reveal-and-sound`
- **Completion status** — Implementation and the approved F01 diagnostic correction are complete within the 15-file scope. The first independent review failed R02-07 (10/11 passed). After F01, 11/11 applicable criteria passed automated verification (R02-01 through R02-10 and R02-15). The prior 8/8 student results remain valid because the correction changed only the diagnostic. Cleanup is complete. **Merged 2026-12-27 via [PR #11](https://github.com/naghmashoofi/Repaired/pull/11).** Session 53 records the independent 11/11 re-review and student merge of b054e04 into 69ea7f2.

| Acceptance criterion | Verification method | Status and evidence |
| --- | --- | --- |
| R02-08 · timing | Step elapsed time across uneven frames. Check the immediate first character, 22–25 characters/s, fallback to 24, fractional carry and indefinite wait. Verify 25 unpunctuated characters take 1 s at default speed. | Passed. See evidence below. |
| R02-08 · punctuation | Check 100, 180 and 300 ms additional delays, both ellipses, adjacent punctuation, contractions, terminal punctuation and instant reveal during pauses. | Passed. See evidence below. |
| R02-08, R02-03 · layout | Compare visible glyphs and vertex positions through reveal at 1280×720. Check spaces, explicit breaks, centered wrapping and both edges. | Passed. See evidence below. |
| R02-09, R02-04 · clicks | Capture completion at pointer-down. Release after the last timed character, including on the final bubble. Require a fresh click to advance or finish. Check early, middle and late clicks, both opening orders, held presses, duplicates and stale callbacks. | Passed. See evidence below. |
| R02-10 · speech | Count deterministic cues on letters 2, 5, 7, 10 and so on. Check playback, catch-up, silence, interruption, missing audio and persistent pitch across reversed speaker order. Verify transfer silence in R02c. | Passed for R02b. Student accepted the placeholder. |
| R02-01–07, R02-15 · regressions | Repeat targeting, placement, movement, input faults, independent lock ownership, cleanup and re-entry. Run the shared Prototype checks through Replay. | Passed. See evidence below. |

**Placeholder provenance.** Codex synthesized `ChapterSpeechPulse_Placeholder.wav` locally from a short descending oscillator with two quiet harmonics and a smooth envelope. No recording or third-party sample was used. Mono PCM, 48 kHz, 16 bit, 60 ms. The prefab uses a single non-looping 2D AudioSource at volume 0.10, with Play On Awake off. Replace or refine this temporary speech effect in HA04.

### Automated evidence · 2026-12-25

Unity 6000.3.28f1 compiled successfully. The connected Editor passed 81/81 targeted Edit Mode cases. The isolated project repeated 81/81 targeted and passed 114/114 full, including the other 33 cases. No failures, skips or inconclusive results in those runs. Counts overlap.

Separate automated Play Mode probes used disposable helpers and simulated input. The regression passed 170/170 assertions (90 chapter and 80 Prototype through Replay). The input fault probe passed 87/87. The reveal and audio probe passed 69/69 after correcting the test stimulus. At time scale zero, 25 characters took 1.0914 s at 22, 1.0001 s at 24 and 0.9603 s at 25 characters/s. The two-line mesh kept all 188 vertex positions at both edges. AudioSource playback and cancellation were observed programmatically. The first two attempts incorrectly expected a pulse after a letter and a space. Using two letters corrected the probe without a runtime change.

The three passing probes reported 4, 6 and 0 errors respectively, all expected input diagnostics, and zero warnings. The original Editor reported eight expected invalid-opening diagnostics and one Visual Studio UDP 56890 messaging warning. No unexpected gameplay errors observed. Later student results and final cleanup are recorded below.

### Student verification · 8/8 passed · 2026-12-25

The student used the actual prefab in an unsaved fixture with physical keyboard and mouse input. Each row records a student-confirmed pass.

| Check | Result |
| --- | --- |
| 1. Reveal speed | Compared 22, 24 and 25 characters/s and preferred 24. Complete lines waited for Continue. |
| 2. Punctuation and formatting | Accepted the pauses, both ellipsis forms, contractions, spacing and explicit line breaks. |
| 3. Instant reveal | A reveal click stopped speech and displayed only the current line. A fresh click was required to finish. |
| 4. Mouse timing | Held, simultaneous and late-release inputs could not skip a line. Keyboard submission and unrelated clicks were ignored. |
| 5. Speech | Confirmed playback, waiting silence, cancellation, resumption, both speaking orders and closure after restoring the original configuration. Accepted the sound for placeholder use. |
| 6. Layout | Stable glyphs, wrapping, bubble dimensions, pointers and Continue at the center and both edges. An extra opening with Celestia first accounted for 6 opens / 5 finishes after restoring Visitor first. |
| 7. Missing audio and recovery | Missing or removed audio allowed silent progression. Interruption released controls without finishing. A fresh conversation restarted normally. |
| 8. Movement and interaction | After the fixture correction, held movement resumed, held E stayed suppressed, fresh E worked, both boundaries stopped movement and the object, door and final conversation worked. |

The Game view read 885 × 896 at the inspection following Check 6 and 1280 × 720 before cleanup. The manual checks did not establish a fixed resolution throughout. The automated mesh measurements used 1280 × 720.

### Investigations and cleanup · 2026-12-25

- **Audio auditions** — The student preferred 0.95/1.15 of three pitch pairs but found pitch alone insufficient. Temporary audio previews used the original and two synthesized alternatives at 0.20, 0.25 and 0.30. Playback passed 18/18 checks and immediate cancellation passed 18/18 separately. After restoring the original clip and settings, 25/25 additional assertions passed in both speaker orders. These checks overlap. HA04 should improve audible presence and use more distinctive, pleasant and expressive voice textures.
- **Probe limitations** — Preview buttons failed hit testing, so the student used keyboard shortcuts. Temporary probe compilation and timing issues, a paused background audio clock, sample-zero readings and overlapping callbacks required retries. A single probe with temporary focus-independent input measured nonzero sample positions across all 18 combinations. The four historical Console errors comprised three opening rejections without a usable common mouse while unfocused and one null reference argument when Unity had destroyed its transient input settings object. Restoring the original settings values, removing the virtual mouse and restarting the fixture resolved the issue. The restored fixture had zero errors and warnings.
- **Physical boundaries** — The student reported walking off screen during Check 8. The fixture had no side walls, with ground extending to ±20 beyond the camera edges at ±7.11. Its dynamic body used Discrete collision detection and gravity scale 1. Prototype used Continuous and gravity scale 3. Both froze rotation and used the Default layer. An isolated investigation passed 10/10 assertions, reproducing the missing boundaries before and after dialogue and confirming actual Prototype wall contact at x ≈ ±8.035. No Prototype collision regression was found.
- **Temporary correction** — The student authorized two static, solid 0.30 × 8 boxes at x = ±6.95 in Play Mode only. Each stopped the player at x ≈ ±6.425 in a 40-step physics check. The student resumed at Opens 13 / Finishes 11 and verified both walls. Final counters were **Opens 15 / Finishes 13**.
- **Cleanup** — Discarded the fixture without saving. Removed the helper, metadata, runtime walls, audition clips and controls. Verified original input settings, native devices and a clean Prototype scene. All 15 task fingerprints matched before documentation finalization. Post-cleanup compilation **passed**. The final Editor Console showed **0 errors and 1 previously documented Visual Studio UDP 56890 warning**. The full manual Prototype walkthrough and Windows build were not repeated. Final chapter integration remains deferred.

### Independent review and F01 correction · 2026-12-27

**First review — FAIL.** The reviewer passed 10/11 criteria. F01 failed the diagnostic part of R02-07. A missing reference, a disabled effect or an effect assigned from the Continue label rejected safely, but the generic checklist did not identify the reveal fault. No independent approval was issued. The reviewer used a short disposable project path and fresh probe writes after an import problem and stale helper results. The original checkout hook exited 7 during review finalization because no Editor Pipeline was connected. That failure was separate from the successful isolated compilation and test runs.

**Authorized correction.** Only ChapterDialogue, ChapterDialogueTests, this plan and the Dev Log changed. On rejection the presenter now identifies the required enabled ChapterCharacterReveal on the line Text GameObject and the Reveal field that must reference it. The same predicate still guards active dialogue without logging on interruption. Locks, callbacks, timing, audio and input handling are unchanged.

These checks overlap. Each result below belongs to its own run or subset. Each Play Mode total counts assertions within one UnityTest wrapper.

| Verification | Result | Evidence from isolated Unity 6000.3.28f1 |
| --- | --- | --- |
| Original reviewer probe before correction | 1/4 passed | EveryGlyph passed. All three expected diagnostic failures were reproduced. Each attempt produced one error and left no locks. Restoring the effect allowed a fresh conversation. |
| Corrected reviewer diagnostic cases | 3/3 passed | Each missing, disabled or misassigned reveal reference now triggers an actionable diagnostic. |
| New permanent regression cases | 3/3 passed | Each requires exactly one expected error, closed UI, no residual movement or interaction locks, no callback and a successful fresh open and finish. |
| Independent glyph control | 1/1 passed | EveryGlyph still passed after correction. |
| Combined focused verification | 7/7 passed | Includes those three subsets. The six rejected openings produced six expected errors. |
| Targeted Edit Mode | 84/84 passed | Eleven expected invalid-opening errors. |
| Complete Edit Mode | 117/117 passed | Includes the targeted suite. Same eleven errors plus one expected legacy inventory rejection. |
| Chapter and Prototype regression | 170/170 passed | 90 chapter and 80 Prototype assertions through Replay. Four expected input errors, zero warnings. |
| Extended input-fault regression | 87/87 passed | Six expected input errors, zero warnings. |
| Character reveal and audio regression | 69/69 passed | Zero Console errors or warnings. |
| Isolated Unity compilation | PASS | No C# errors or warnings. |

**Verification limits.** No skipped or inconclusive cases. The shared reveal check justified rerunning all three Play Mode probes. Fresh helper writes and distinct assertion traces confirmed the intended probes ran. Startup logs contained licensing messages, a package monitor overflow and graphics info queue failures. None prevented the runs. Playback was observed at sample zero on the start frame, without a new listening test. The original Editor Pipeline remained unavailable, so no live checkout Console result is claimed for the correction. The student approved proceeding to independent re-review without repeating the eight manual checks. The full manual Prototype route and Windows build were not repeated.

**F02 · inventory handoff.** The reported SHA-256 for the original inventory.json used E instead of D at one-based hex position 23. The verified value is `E2822AF9075A5C31B8ABF5D7447ED09DEE8EDDC25877AE7C2AC15D56A447B184`. The release record, original file, internal checksums and inventory extracted from the original ZIP agree. All 77 payload checksums and 15 pre-correction paths matched. Historical evidence was preserved. This digest belongs to the original candidate only.

## R02c — Transfer directly to an eligible puzzle

- **Goal** — Finish one conversation, enter the intended puzzle without a second interaction, and resume unfinished work safely on a later visit.
- **Scope** — Add a narrow handoff path under `Assets/Scripts/Dialogue/Chapter/` and retained `Assets/Tests/EditMode/ChapterDialogueHandoffTests.cs` with metadata. Use a caller-supplied guarded finish and panel-open action. Test with the real run and an instrumented stand-in only. Do not wire chapter NPCs, implement a puzzle, change R01 or move story decisions into the bubble.
- **Dependencies** — R02b merged and confirmed on updated main, [Spec 13](../Specs/13-RunStateAndObjectives.md) and explicit R02c authorization.
- **Proposed branch** — `codex/a1-chapter-foundations`
- **Completion status** — Implemented; automated evidence reviewed. Student verification, final review record and Git handoff pending.

### Test routes

Drive a fresh run through existing named events in order. Use the route setup pattern in [ChapterRunStateTests](../../Assets/Tests/EditMode/ChapterRunStateTests.cs). Only test setup or the stand-in simulates puzzle success. No dialogue action validates, solves or awards a puzzle.

| Fixture starting point | Final Continue | Expected outcome |
| --- | --- | --- |
| Fresh run, opening conversation, no destination | `TryFinishMaraIntroduction()` | Bird inspection becomes eligible. No panel opens. The repair shop exit stays locked. |
| After P1, `AwaitingIvoIntroduction` | `TryFinishIvoIntroduction()` | Open `GearTest` once. Objective becomes `TestGearTrain`. No component awarded. |
| After P4, `AwaitingElinConnectorHandoff` | `TryFinishElinConnectorHandoff()` | Only now open `CircuitRepair`. Objective becomes `RepairCircuit`. Existing connectors remain available. |
| Revisit to the NPC linked to an eligible unfinished attempt | Short owner line, no repeated finish event | Open only the linked puzzle and read its current `GetDraft` result, including no draft before the first edit. |

| Acceptance criterion | Verification method | Status and evidence |
| --- | --- | --- |
| R02-11 · accepted finish | Edit Mode and Play Mode. For each route count finish calls and opens. Verify zero on reveal, interruption and waiting. On a fresh final click check the named result, exact `IsPuzzleEligible` and `IsPuzzleComplete` queries, objective and expected panel count. Assert no extra E or world frame. | Passed at authorized stand-in scope; see consolidated evidence below. |
| R02-12, R02-05, R02-06, R02-09, R02-10 · transfer | Trace both incoming locks being held before either outgoing release. Check ownership during transfer and after close, including an independent owner on each input. In Play Mode hold D, E and Esc, position a test control beneath Continue and vary update order. Expect no horizontal step, prompt flash, travel, click-through, inherited dismissal or speech. Fresh panel input works. Close, disable and repeat with separate external locks. | Passed at authorized stand-in scope; see consolidated evidence below. |
| R02-13 · context | Test an early visit, then the required exchange. Repeat without the early visit and compare essential information and progress. Visit an unrelated NPC with a P2 draft. Expect no panel, story change or draft change. After test completion, revisit the original NPC and expect context only, no repeated event or award. | Passed at authorized stand-in scope; see consolidated evidence below. |
| R02-13 · resume | Edit Mode and Play Mode. Close the stand-in before edits and revisit. Record two changes with `TryRecordDraft` using the current snapshot, withhold success, close, switch temporary roots and recreate the receiver. Revisit via a short line. Compare the latest snapshot and `CopyValues()`. Complete through the test caller with the latest snapshot. | Passed at authorized stand-in scope; see consolidated evidence below. |
| R02-14 · rejected or stale | Edit Mode. Test wrong ID, early or rejected finish, duplicate callback while still eligible and late P4 during P3. Interrupt and reopen at the same milestone, then deliver the old finish. Repeat across a fresh run. Compare all Spec 13 story queries, draft identity and contents immediately after each rejection. Neither the current exchange nor the new run may be affected. | Passed at authorized stand-in scope; see consolidated evidence below. |
| R02-14 · receiver failure | Edit Mode and Play Mode. Remove the receiver before finish and expect no event. Separately fail the open after acceptance and one acquired lock. Expect one diagnostic, the accepted state intact, no leaked locks and successful retry via a short revisit. | Passed at authorized stand-in scope; see consolidated evidence below. |
| R02-01–10, R02-15 · regressions | Repeat ordinary conversations and the reveal, sound and owner checks without a destination. Run the shared checks. | Passed at authorized stand-in scope; see consolidated evidence below. |

## Required evidence for each task

| Check | Method and expected result | Status and evidence |
| --- | --- | --- |
| Compilation and Edit Mode | Recompile with Unity 6000.3.28f1. Use the existing `Repaired.EditMode.Tests` assembly, direct R01 references and the existing test-side reflection approach for `Assembly-CSharp` where needed. Run targeted cases and the full suite. Preserve all 21 R01 and 12 legacy cases present at planning. Record actual totals, failures, skips and inconclusive results. | F01-R passed 42/42 targeted and 75/75 full with zero failures, skips or inconclusive results. Earlier correction passed 19/19 targeted and 52/52 full, zero failed, skipped or inconclusive. Original run 12/12 and 45/45. |
| R02-15 · Prototype at 1280×720 | Compare the saved scene, Prototype and R01 scripts and tests, and build settings to the task base. Prototype stays first. In Play Mode check A/D and arrows, opposing directions, walls, no jump, nearest E and N+E priority. Cancel Mara via Close/Esc, then accept. Retry diagnosis. Traverse all four doors, check one active root, return spawns and objective continuity. Finish Ivo's introduction, use fresh E, try 10 then 12, confirm one linkage and clue through revisit, report and Replay. Verify fresh objective, empty parts and notebook, closed panels and held-key safeguards. | F01-R automated route passed through Replay at 1280×720. The prior corrected route also passed. The student passed 48/48 again on the corrected version in Session 42, separately from Session 39. |
| Console and evidence | Inspect compiler output and Console after import, tests, Play Mode and cleanup. Distinguish expected validation diagnostics and the legacy `RejectedInventoryGrantDoesNotAddEvidence` error from unexpected errors or warnings. Record commands, outputs, manual Editor actions, environment and limitations separately from student reports and earlier evidence. | Corrected Play Mode Console showed four expected invalid openings and zero warnings. See the correction evidence above. The student reported no unexpected issues. Session 42 ended at 0 errors and 0 warnings. F01-R regression, AssertPoint and extended runs logged 4, 5 and 6 expected errors respectively with zero warnings. Original Editor showed 0 errors and 1 VS messaging warning. The disposable Editor showed the known Search startup exception and two expected processor diagnostics with 0 warnings before cleanup, then 0 live errors and 0 warnings afterward. |
| Later integration | Recheck real conversations, anchor placement and real panels in R04–R09. R10 wires Replay. R11 verifies two complete Windows runs before separately approved cutover. HA04 replaces placeholder audio. A fixture or Prototype run cannot establish these results. | Deferred |

## Approval and handoff

Use `codex/r02-planning-and-documentation` for Spec 14, Plan 04, the [spec index](../Specs/README.md), the R01b merge status in [Plan 03](03-RunStateAndObjectives.md) and the reconciled [Dev Log](../DevLog.md), including Session 38. Keep the five files unstaged for student review. After independent review and verification of any later edits, the student will make one documentation-only commit, `docs: finalize R02 planning and verification records`. Exclude `.vsconfig`, hooks, Unity assets, gameplay code and project settings.

After the documentation PR merges, confirm the merge and obtain explicit authorization for R02a. R02c is authorized in A1 under the temporary HA04 workflow in AGENTS.md. R03a/b are approved under Spec 15 and Plan 05; the student accepted all five R02c manual checks before authorizing implementation. Include task evidence in this plan and draft its Dev Log entry before review. Seek renewed approval for scope or behavior changes. Request independent review in a fresh session where available, record the base and exact changed paths and contents including additions and log, and flag any unavailable checks. Fix only approved findings, rerun affected checks and repeat review.

The student verifies manually, completes her log fields, commits and pushes. Compare the committed and pushed changes with the review record and re-review additions before requesting explicit PR approval. The student reviews and merges. Confirm the merge and record completion in a subsequent authorized change before proceeding from updated main.

## R02c consolidated implementation and review evidence · 2026-12-27

Agent A compiled in the A worktree using Unity 6000.3.28f1. Final targeted Edit Mode results were 10/10; full results 127/127, with no failures, skips or inconclusive tests. The successful Play Mode retry passed 233 fixture checks at 1280×720, including Prototype through Replay. The first run failed on UnityEditor.Search startup with no game stack frames; the unchanged retry passed. Independent inspection supports an environmental cause, without claiming that first run passed.

The independent reviewer inspected all 16 task paths against 69ea7f2, including workflow documentation, and found no blocking runtime defect. R02-11–14 are supported at stand-in scope. R02-01–10 and R02-15 regression evidence was accepted. Real NPCs and puzzle interfaces remain later integration work. Startup package import errors and expected negative-test diagnostics are recorded in A-evidence.md and the external logs, separately from compilation success. No student manual verification is claimed. Disposable fixtures were removed and authored scenes, R01, hooks and settings preserved. Untracked .vsconfig is excluded.

Evidence is preserved beside the A worktree in A-evidence.md, A-target-final.txt, A-full-final.txt, A-play2.txt, A-play-probe.txt, A-play-wrapper.txt, A-console.json and R02c-review.md. The provisional review manifest requires refresh after this documentation update. Student checks need an agent-prepared disposable fixture. Review covers R02c only; R03 is separately approved but not implemented.
Student R02c acceptance — All five manual checks accepted in this conversation. Check 1 confirmed X 0.00 and Speed 0.00 during transfer. Check 2 confirmed no inherited click/Esc and fresh dismissal after correcting only the disposable fixture callback from Editor input polling to Dynamic input updates. Check 3 preserved an independent blocker. Check 4 preserved Edits 2 and Intros 1 across travel/recreation. Check 5 recovered from failed opening with movement and objective intact and no repeated introduction. These are student-reported results, separate from automated evidence. Fixture cleanup and R03 implementation authorized; no student time inferred.
