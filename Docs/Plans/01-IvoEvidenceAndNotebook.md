# Ivo’s evidence and minimal notebook task plan

- **Specification** — [11 · Ivo’s evidence and the minimal notebook](../Specs/11-IvoEvidenceAndNotebook.md)
- **Backlog item and milestone** — Lesson 10 roadmap Task 1. Linkage measurement’s story reveal, evidence-dependent dialogue, and the first notebook slice.
- **Student approval** — On 2026-12-07 the student approved the roadmap, narrative wording, reveal placement, notebook controls, modal input rules, task boundaries, and branch name. On 2026-12-14 the student approved the final spec and plan and authorized implementation.
- **Open decisions** — None.

## 01 — Reveal and retain Ivo’s evidence

- **Goal** — A successful measurement reveals Lina’s earlier repairs once, and the player can reread the clue until Replay.
- **Scope** — Implement the three steps below as one reviewable slice. Preserve the existing prototype route and keep the specification’s exclusions. Expected touchpoints are the progression and measurement scripts, a small notebook presenter, the existing input-lock integration if needed, the Prototype scene, and retained Editor-only tests.
- **Dependencies** — Approved spec and plan, current main with the HA02 measurement and Replay route available, Unity 6000.3.28f1. Preserve the unrelated Unity settings line-ending changes and untracked `.vsconfig`. Recheck status before branch creation.
- **Dedicated branch** — `codex/lesson10-task-01-ivo-evidence-notebook`. Create after approval. One PR after student verification, commit and push, independent review of the exact committed changes, and explicit PR authorization.
- **Completion status** — NB-1 through NB-7 verified. The independent follow-up review returned Pass with minor issues, the original-project Edit Mode suite passed, the student reported 32 of 32 manual Play Mode passes, and the remaining agent fixture and Console checks passed. Student commit and merge are pending.

### Implementation steps

1. In `PrototypeProgress`, extend the guarded measurement reward to record the clue once after the inventory grant succeeds. Expose the chapter clues and derived objective to the notebook. In `LinkageMeasurementUI`, present the approved Ivo line with the existing success length and receipt. Preserve Ivo’s existing solved revisit and keep the notebook view read-only.
2. Wire a minimal notebook into the existing Prototype Canvas and Input System EventSystem using the Unity Editor or narrowly scoped Editor tooling. Keep its controller outside location roots. Implement N and Esc, Close, modal priority, and lock cleanup. Extend the saved scene in place. The existing full prototype builder recreates the scene and is unsuitable for this addition.
3. Use `$test-repaired-feature` to add retained NUnit cases plus run the existing scene smoke test. Keep tests in `Repaired.EditMode.Tests` under `Assets/Tests/EditMode`. Runtime scripts are currently in the predefined `Assembly-CSharp`, which the test asmdef cannot directly reference. Use a small test-side reflection adapter for existing runtime boundaries and temporary fixtures as needed. Exercise real award, progression, and location behavior. Avoid a runtime assembly migration or public test-only state. Surface any remaining testability gap before expanding scope.

### Verification

| Acceptance criterion | Verification method | Status and evidence |
| --- | --- | --- |
| NB-1, notebook reads current state | Manual Play Mode at 1280×720. Before accepting Mara’s request, verify **Talk to Mara** and **No clues collected yet.** After accepting it, verify **Inspect the bird** and the same empty message. After earning the clue, verify **Return to Mara** and the clue. At each step compare with the HUD and check text and button readability. | Not run |
| NB-2, input and close | Manual Play Mode. Try A/D, both arrows, and E near a door, NPC, and bird while open. Check the hidden prompt and stationary horizontal position. Close separately with N, Esc, and Close click. Hold N across frames, and hold E while closing, then release and press E again. Check restored movement, prompt, and nearest-target behavior. | Not run |
| NB-3, modal priority | Manual Play Mode. Press N during each listed UI, including measurement with the answer field focused and during completion. Try N with Esc on an existing panel and N with E next to a target. Verify one panel, correct priority, and no queued reopen. In a disposable fixture, acquire a separate movement and interaction lock while the notebook is open. Close it with each supported control, then repeat by disabling it. Movement and E stay blocked until the other owner releases its locks, then both work again. | Not run |
| NB-4, acquisition | Edit Mode with fresh fixtures. Drive valid stages up to measurement and invoke the production award. Assert one clue with the stable ID, one linkage, and ReturnToMara. In Play Mode submit 12 and check the actual ruler, receipt, Ivo text, and notebook after closing immediately. | Not run |
| NB-5, retries and duplicates | Edit Mode. Exercise wrong-stage and rejected inventory awards, then repeat after a successful award in a fresh fixture. Assert clue count, inventory and stage before and after each attempt. Manual Play Mode. Visit Ivo early, try incomplete and wrong diagnosis, then blank, letters, 10 and 14 cm. Check existing feedback, unchanged state, and retained bird observations. Submit 12 and revisit Ivo’s read-only ruler twice. | Not run |
| NB-6, persistence | Edit Mode. Use a temporary configured location manager and roots to switch locations through the production location API. Assert the same clue, stage, and linkage across switches. Manual Play Mode. Traverse all four real E doorways after success and check spawns, active location, and the notebook on both ends of the route. | Not run |
| NB-7, fresh state and Replay | Edit Mode. Earn the clue, dispose of that session fixture, then create a fresh fixture through the same initialization path. Check empty clues and inventory and the opening stage. This covers fresh-session state. Manual Play Mode. Report to Mara, click actual Replay while holding N, verify the initial spawn and clean UI, then use fresh N and complete a second run. Recheck held-E and held-movement Replay safeguards and early Ivo gating. | Not run |
| Compilation, Edit Mode suite, and Console | Recompile in the pinned Editor and inspect the Console. Verify installed CLI commands, run the retained cases and existing suite, and record results and counts. If the Stop hook or batch runner hits an open-Editor lock, use the connected Editor’s Pipeline or Test Runner and record the separate outcomes. Check for new unexpected errors or warnings after Play Mode. | Not run |
| Windows player | Record Windows verification separately. Plan a focused launch, notebook, report and Replay smoke check if a current task build is produced. The full Lesson 10 Windows playthrough belongs to chapter integration. | Deferred unless a task build is produced |

Use isolated objects with deterministic setup and teardown for Edit Mode. Destroy fixtures even after failures. Discard Play Mode fixture changes on exit and check that the saved scene contains only authored additions. Report actual commands, outputs and manual actions separately, with unrun checks clearly identified.

### Implementation evidence · 2026-12-14

- Base revision `34e1a44`. The original Editor was connected on 6000.3.28f1 with a clean blank scene and zero Console errors or warnings before implementation. The connected Editor saved the additive Notebook wiring in Prototype. The connected recompile command returned an HTTP 400, but script import completed and the Editor successfully executed the typed setup script. The final batch runs compiled the retained code in the pinned Editor.
- The connected targeted run remained at `running` and the original checkout’s batch run reported an Editor lock. In a disposable project copy, the targeted command `unity test <copy> --mode EditMode --filter Repaired.Tests.NotebookProgressTests --output <targeted.xml> --timeout 150 --non-interactive` exited 0 with 5 passed. The same command without the filter and with `full-suite.xml` exited 0 with 6 passed. Both runs had zero failures, skips, and inconclusive results. The initial full run identified an invalid additive scene setup in the fixtures, which was corrected by isolating the test objects in preview scenes.
- A disposable probe used `unity test <copy> --mode EditMode --filter Task01PlayProbe --output <play-route-locks.xml> --timeout 120 --non-interactive -- -logFile <play-route-locks.log>`. The test entered Play Mode and exited 0 with one pass and zero failures, skips, or inconclusive results. Earlier probe attempts needed batch keyboard focus settings and a fix to the probe’s reflection for UI callbacks. The temporary probe was kept outside the working checkout’s Assets.

| Criterion | Evidence and remaining checks |
| --- | --- |
| NB-1 | Play Mode probe passed the empty and collected views and matching objective values. Check 1280×720 readability and the empty view after accepting the request manually. |
| NB-2 | Probe passed synthetic N and Esc, the Close callback, horizontal blocking, and restoration. Check physical keys, held E and N, all direction bindings, hidden prompts, and actual targeting manually. |
| NB-3 | Probe passed N during dialogue and verified that closing left an independent movement and interaction lock in place. Check remaining panels, same-frame combinations, and disable cleanup manually. |
| NB-4 | Edit Mode award test and Play Mode ruler submission passed. Check success text and ruler readability and solved Ivo revisit manually. |
| NB-5 | Edit Mode award rejection and repeat tests passed. Probe verified wrong diagnosis and short measurement followed by success. The remaining input matrix and solved revisits are pending. |
| NB-6 | Edit Mode passed the four location switches. Probe used doorway callbacks and checked the clue after reaching the shop. The actual E route, destination spawns, and prompts are pending manual verification. |
| NB-7 | Edit Mode fresh-session reset and Play Mode report and Replay passed. The probe reopened a clean notebook after Replay, including holding synthetic N through scene reload. Run the second full playthrough and physical held-key checks manually. |

The original Editor’s last Console snapshot reported zero errors and warnings. Later reads returned the same timestamp while its test job was stalled. The isolated Play Mode run produced no test-failing runtime logs, but a fresh original-Editor Console inspection and a Windows player build were not completed.

### Independent review and approved corrections · 2026-12-14

- The independent review returned **Changes required**. Simultaneous N/E relied on the notebook's earlier script execution order. The review also found an unrelated completion title best-fit maximum change, an outstanding original-project verification run, and nine empty `m_Name` lines flagged by Git.
- With student approval, `PlayerInteraction` now lets the registered notebook process its input before dispatching E. The notebook processes input once per frame even if its own update reaches the handler first. The existing modal and release checks still determine whether the notebook opens. The retained Edit Mode fixture sends real Input System key state into both update orders with Mara and the repair shop exit, and checks E alone for each target.
- Restored the completion title maximum from 52 to 40 through Unity Editor tooling. The saved scene diff retains the notebook wiring and measurement feedback height adjustment. The nine empty `m_Name` lines are Unity serialization output and the only findings from `git diff --check HEAD`. They remain as a scene serialization exception.

The final fixture ran against the pre-fix runtime in an isolated copy. Four cases passed and two failed. With world interaction processed first, E opened Mara's dialogue or travelled from Repair Shop to Village Street. Both E-only controls and both notebook-first cases passed. In the original project with the correction, all six targeted cases and all twelve full-suite Edit Mode cases passed. Both original runs reported zero failures, skips, or inconclusive cases.

| Criterion | Status after corrections |
| --- | --- |
| NB-1 | Notebook display and objective checks from the initial probe remain historical. Verify the post-Mara objective and readability at 1280×720. |
| NB-2 | Retest physical N, Esc, Close, held N and E, all movement bindings, gravity, and prompt restoration. |
| NB-3 | Both processing orders pass in the retained original-project regression for Mara and the shop exit. The manual modal, same-frame close, and second-owner close and disable matrix remains pending. |
| NB-4 | The award assertion passed in the original full suite. Verify the rendered success text, immediate notebook access, and solved ruler revisit. |
| NB-5 | Early, repeated, and inventory-rejected awards passed in the original full suite. Verify the remaining puzzle and dialogue retry matrix in Play Mode. |
| NB-6 | Location persistence passed in the original full suite. Verify physical E through all four doors, the destination spawns, and the prompts. |
| NB-7 | Fresh-session state passed in the original full suite. Verify actual Replay with held keys, fresh N, early Ivo gating, and the second full run. |

The first connection check found no reachable Editor. Unity was then opened on 6000.3.28f1 and the original project connected. The CLI recompile wrapper returned HTTP 400 on an intermediate attempt. A later connected test job stalled with a Unity unsaved-scene prompt, and the original batch runner correctly refused while PID 21696 held the project. The prompt was cancelled. A temporary Unity-saved copy of the in-memory scene matched the disk scene, so the Editor saved it, removed the temporary asset, and quit normally. The successful original-project batch commands were `unity test C:/UnityProjects/Repaired-Repo --mode EditMode --filter Repaired.Tests.NotebookInputTests --output <original-targeted-verified.xml> --timeout 90 --non-interactive` and `unity test C:/UnityProjects/Repaired-Repo --mode EditMode --output <original-full.xml> --timeout 90 --non-interactive`. The isolated baseline used the same targeted command with the isolated project and `before-verified.xml`.

After reopening the original Editor, `unity command --project-path . script recompile` reported `up_to_date`. A clean script compilation was requested through `script eval` using `CompilationPipeline.RequestScriptCompilation(RequestScriptCompilationOptions.CleanBuildCache)`. The Console reported compilation in progress and then completed without failure. The final fresh `unity command --project-path . console status` sample at 14:06:07 Israel time reported zero errors and zero warnings. Prototype entered Play Mode and displayed the opening Repair Shop HUD in the 1280×720 Game view. The automated and synthetic Play Mode key probes did not visibly open the overlay, so this session has no live notebook input or layout pass. Temporary input routing and the virtual keyboard were restored and removed, and Play Mode was exited. The Edit Mode regression and the student gameplay checklist remain separate evidence. No Windows build was run.

### Final verification · 2026-12-14

- The independent follow-up review returned **Pass with minor issues**. It confirmed the N/E correction and retained regression, restored title maximum, original-project verification, and nine documented Unity-generated whitespace lines. The corrected base and reviewed HEAD were both `34e1a44e61b53d3cbe11212acfc940a485ddc994`.
- The student reported **32 of 32 manual Play Mode checks passed**. This student result supplies the physical keyboard, 1280×720 layout, end-to-end gameplay, and second-playthrough evidence.
- The agent used `unity status --json --non-interactive` and `unity command --project-path . console status --result-only` on the original Unity 6000.3.28f1 project. Fresh samples after the student's manual run at 14:46:58 and after the fixture at 14:51:33 Israel time both showed zero Console errors and warnings. Compilation was idle and the failure flag was clear.
- In an unsaved Prototype Play Mode session, the agent used `unity command --project-path . editor.playmode start`, `script eval`, and `editor.playmode stop`. The successful fixture seeded the notebook open and used the real movement and interaction lock APIs. Opening with a downward velocity of −1.000 units/s preserved it. Over three 0.02-second 2D physics steps, Y fell from 2.065 to 1.934 and vertical velocity reached −2.766 units/s. Horizontal velocity stayed at zero.
- The same fixture invoked the actual Close button callback and separately disabled `NotebookUI` with a different owner holding both locks. Both paths closed the notebook, removed only its two lock entries, and preserved both of the other owner's locks. The remaining movement lock kept horizontal velocity at zero, and releasing the other owner left empty lock sets. This fixture checked the production close, disable, and lock behavior with seeded state. Earlier key-injection attempts were inconclusive. The student reported the N and Esc checks separately.
- The agent removed the fixture owner, restored simulation state, and exited Play Mode. The original Editor reported a clean Prototype scene with no fixture owner, and the saved scene and approved specification matched their reviewed Git blobs. The original-project 6/6 targeted and 12/12 full Edit Mode results are from the correction session. No new Edit Mode run or Windows build was needed for these fixture and documentation checks.

| Criterion | Final result | Evidence |
| --- | --- | --- |
| NB-1 | Pass | Student verified opening, empty and collected content, objective updates, and readability at 1280×720. |
| NB-2 | Pass | Student verified N, Esc, Close, blocked movement and interaction, and held keys. Agent measured continuing gravity with horizontal velocity held at zero. |
| NB-3 | Pass | Student verified modal priority and same-frame N/E and N/Esc. The original-project tests covered both processing orders. Agent verified independent lock ownership after Close and disable. |
| NB-4 | Pass | Student verified successful measurement, clue acquisition, and solved revisit. The original-project award test verified one clue, one linkage, and Return to Mara. |
| NB-5 | Pass | Student verified diagnosis and measurement failures and duplicate prevention on revisits. Original-project tests covered early, repeated, and rejected linkage grants. |
| NB-6 | Pass | Student verified clue, inventory, and objective persistence across locations. The original-project location fixture corroborated the retained state. |
| NB-7 | Pass | Student verified completion, Replay, held-key safeguards, and a second successful playthrough. The original-project reset test covered fresh session state. |

Student playtesting also identified future narrative and visual improvements. They are recorded in Session 24 of the [Dev Log](../DevLog.md), outside Task 1 acceptance.
