# Repaired — Consolidated game design and narrative brief

**Date:** 2026-12-14 | **Status:** Student-approved direction; draft script and detailed puzzle rules for student review. **Not implementation authorization.**

**Decision update · 2026-12-14** — The student approved the revised HLD and MoSCoW backlog direction, the incremental roadmap, and R00 as the first documentation-only task. The merged, playable prototype baseline stays available while the redesigned route is developed separately. The default-route cutover requires explicit approval. Reuse working movement, interaction, owner-scoped locks, progression, and reset infrastructure where appropriate. Validate puzzle layouts and solvability before implementing their interfaces. Use clearly labeled placeholders before HA04 production. P5's combination and order are confirmed in section 6. The remaining script, proposed rule details, and future implementation slices retain their respective approval requirements.

This brief consolidates the design interview. New concrete details are marked **Proposed**; they are not approved specifications. It supersedes the old festival/multiple-customer concept only once the student approves the design migration in the repository. Preserve historical specifications, commits, test evidence and the Dev Log.

## 1. Target experience and scope

**Pitch:** Celestia, a quiet repairer in a small town, restores a grieving mother's mechanical bird and discovers the unfinished gesture of reconciliation left by her daughter.

**Genre/view/platform:** Single-player, side-scrolling 2D narrative puzzle adventure; Windows; existing Unity 6000.3.28f1 Universal 2D project, Input System only (verify against repository).

**Target experience:** Warmth, curiosity and mystery. Grief is treated gently; the game uncovers Lina's personality through ordinary memories, not a mystery about her death. Celestia barely knew her. Neither Mara nor Lina is the villain in their disagreement.

**Core loop:** Converse → investigate → solve → repair (repeat). A discovery or component advances the next objective and occasionally opens a new story interaction.

**Win:** Complete the bird in front of Mara, listen to Lina's recording and reach the end menu. **Lose:** No fail state; incorrect puzzle attempts are reversible and unlimited. Replay resets the full run. Quit ends it. Single sitting, no persistent save/load. A 30–45 minute target is a proposal, not a requirement.

**Player-facing UI:** Only a small current objective (top-left proposed), nearby interaction prompts, speech bubbles during dialogue, and contextual puzzle panels. No visible inventory, notebook, conversation history, hints, countdown or report. Internal component and story state may be reused.

**Controls:** Keep existing A/D and left/right arrows, E for contextual interaction, horizontal movement/no jumping. Mouse clicks and snap-based drag/drop for puzzles. Proposed: E/Continue reveals a partially displayed bubble, then advances on a separate press; Escape/Close exits ordinary puzzle panels. Final playback is non-interruptible by gameplay input. Exact binding and input-release behavior to be specified per feature; don't add unnecessary bindings.

**Out of scope:** Homecoming Festival, seven-day countdown, additional customer chapters, branching dialogue, save system, hints, journal/history, interactive decorative items, cinematic gestures, complex character choreography, physics-based repairs, real-time simulation, additional rooms, voice acting of every line, multiplayer. No invented cause of Lina's death. No letter ending. Only the final sticky note is a required written prop; no collectible documents added for clues.

## 2. Characters and hidden truth

- **Celestia:** quiet, observant, practical. Barely knew Lina. She speaks minimally; no repeated interview-style questions or poetic monologues. Lina knew she was a repairer and planned to ask her to help finish the bird.
- **Mara:** elderly baker. Lina died two weeks ago. Mara regrets their last arguments, centered on Lina's plans to leave town. She shares memories naturally. When Lina was little, Mara sang a special song to make peace after arguments. Mara brings the broken childhood bird to Celestia, unaware of the new recording.
- **Lina:** independent, mechanically curious, dreams of seeing the sea, believes broken things deserve a second chance, loves sunflowers. She never appears physically. Her death is not explained. Before her death, she attempted to restore her childhood bird and modify it to play her own recording of the reconciliation song plus a loving message for Mara. She planned to give it to her mother, but died before completing it. Nobody knows the recording's contents in advance.
- **Ivo:** practical craftsman with dry humor. Recognizes Lina's bird; helped her with mechanical parts. Remembers her insistence on giving broken things a second chance and her habit of sitting by the stopped street clock. No knowledge of the recording.
- **Elin:** clock shop owner who can help with electrical repairs. She never helped Lina repair the bird and knows nothing about the recording. She remembers seeing Lina with the bird outside her window by the sunflowers. Her flowers are visible from the start.

The bird originally played generic music, NOT the reconciliation song. The audio reveal is a surprise to both Celestia and Mara. No early dialogue or puzzle text should disclose it.

## 3. World, visuals and audio

**Continuous street:** one wide, horizontally walkable scene/environment with a camera following Celestia, clamped at the ends. Repair shop in the middle; shops not all visible at once. Walk left/right to reach locations, not click-to-travel. Use spacing, houses, trees, windows, benches, plants and other non-interactive details. Shop signs readable. Stopped clock across from/near the bakery and sunflowers outside Elin's shop are present from the first street visit, never highlighted. Proposed order left to right: Ivo's workshop — decorative stretch — Mara's bakery and clock — decorative stretch — repair shop (near center) — decorative stretch — Elin's clock shop. Exact distances and camera bounds are spec decisions. Door proximity shows E to enter; shop exit returns to corresponding street entrance, not street center.

**Interiors:** repair shop, bakery, Ivo's workshop, Elin's clock shop. Each is small, fully visible in one fixed-camera frame. Player walks from door to counter/front desk. Owners are grounded at their counters; decorative items are not interactive. Only door, NPC and explicitly required workbench/repair/box interactions are active. Simple visibility/state changes replace complex animated entrances, gestures and back rooms. Mara disappears/reappears during the bakery retrieval.

**Art:** stylized 2D illustration (not pixel art or watercolor), warm cohesive palette, distinct silhouettes and shop signage; visual parts of mechanical puzzles resemble screws, gears, wires, boards and locks, not abstract minigames. The street clock must be large/readable at target game resolution without a new inspection interface. Correct floating characters/objects. Placeholder art until HA04 is acceptable.

**Audio:** soft instrumental music during ordinary play, gentle ambient sounds, subtle footsteps/door/puzzle feedback (specific sound list proposed). Speech bubbles reveal words sequentially with short synthetic talking sounds rather than full voice acting; distinct tones proposed. Stop or duck normal music and synthetic speech during actual singing. Opening Mara singing and ending Lina singing are actual vocal audio. Original melody and clean recordings for HA04; use clearly labeled placeholders for sequencing tests, never claim placeholder playback proves emotional quality. Final menu loops instrumental arrangement of the same melody, not Lina's spoken message.

**Menus:** opening: Repaired / Play / Quit. Ending: Repaired / Replay / Quit; slow fade to black after recording, then menu. No score, statistics, chapter summary or additional character dialogue after Lina's message.

## 4. Dialogue design and interaction

NPCs carry the conversation; Celestia replies briefly. Dialogue is linear, one speech bubble above the current speaker, revealed word by word, with synthetic speech. Continue-only, no choices. Long lines split into short readable bubbles; no clipped speech at 1280×720. During dialogue all world movement, doors and other interactions are locked; only dialogue advancement works. Restore only the modal's own locks; preserve physics behavior and other lock owners. Any relevant puzzle can open directly when the dialogue completes, without closing and interacting again. Closing an ordinary puzzle allows walking and revisiting; the NPC contextual dialogue offers the same puzzle again without replaying the entire story. Progress persists. Use input-release safeguards so a held key does not skip dialogue, open a door or reopen a panel.

Important clue recovery is via natural NPC revisits; no clue history or hint buttons. Objectives guide what to look for, not the answer. Early visits are permitted after leaving the first repair shop sequence. NPCs give short greetings/directions rather than revealing future plot, awarding parts or opening future puzzles. Example: “Have you tried the shop with ‘Ivo’s Workshop’ written above the door?” A player who never visits optional shops early must still receive every essential clue in required conversations.

## 5. Draft full story script and route

**Script status:** The story beats and preferences are agreed. Exact dialogue below is a new consolidated draft for student approval; the agent must not embellish or silently rewrite it. Each speaker line is a separate bubble unless split for readability. Stage notes are simple game events, not requirements for detailed animation. Proposed objective wording can be revised with student approval.

### S00 — Main menu

Play begins a fresh run at the repair shop. Mara is already inside, standing near the front desk. Door is blocked with no prompt, message or transition when attempting to leave. Objective: **Talk to Mara.** Approach → E → dialogue starts.

### S01 — Mara's first visit

Mara: Good morning, Celestia. I hope I'm not interrupting anything.

Celestia: Not at all. How have you been?

Mara: Two weeks now. It feels as though time hasn't moved since I got that dreadful call.

Mara: Some mornings I still put out two cups before I remember.

Celestia: I'm so sorry, Mara.

Mara: I found something in Lina's room. I thought you might be able to help.

[Bird is present on the counter or becomes visible via a simple state change. No placing/touching animation.]

Mara: I gave her this little bird when she was a child. It used to play music when you wound it up.

Mara: She took it everywhere for a while. I thought she'd outgrown it years ago.

Mara: I found it beside her suitcase. That's still sitting where she left it, too.

Mara: She always talked about seeing the sea. I used to say we'd go together one day.

Mara: When she made plans of her own, we didn't quite see eye to eye.

Mara: Whenever we argued, she'd go off to her favorite spot. Even as a little girl. Sometimes I'd pretend not to know where she was, just to give her a little time.

[Brief natural pause; Mara absentmindedly sings the first verse of the song in section 8. No Continue skips the sung clip; speech sounds muted.]

Celestia: That's a lovely song.

Mara: Oh, was I singing? I used to sing that to Lina whenever we had a little quarrel.

Mara: She'd fold her arms and try so hard not to smile. Stubborn little thing. Takes after me, I'm afraid.

Mara: We hadn't done that in years.

Mara: I just wish the last time we'd spoken had been a little different.

Mara: Anyway, the bird doesn't work anymore. Do you think you could fix it?

Celestia: I'll do my best.

Mara: Thank you, dear. I'll be at the bakery if you need me.

[Mara becomes absent from repair shop, present in bakery.]

Celestia (thought): That bird looks familiar. Can't quite place it.

Objective: **Inspect the mechanical bird.** Exit stays blocked until diagnosis succeeds.

### S02 — First inspection

Open repair panel by interacting with bird/workbench. Remove screws, open panel, test winding key, identify missing mechanical gear assembly (P1). A visible workshop maker's mark or Celestia recognizing Ivo's work is sufficient; no new document.

Celestia (thought): Someone's worked on this recently. There's a gear missing.

Celestia (thought): I recognize Ivo's work. He might know what fits here.

Unlock repair shop exit. Objective: **Visit Ivo's workshop.**

### S03 — Ivo's workshop

Celestia: Morning, Ivo. Can you take a look at this?

Ivo: Well, I'll be. Lina brought that little bird here a while back.

Celestia: Mara asked me to fix it.

Ivo: Terrible business. She was a good kid. Always trying to rescue something from my scrap pile.

Ivo: Kept telling me that anything broken deserved a second chance. Even that old clock across from the bakery.

Ivo: She used to sit underneath it with her bird. Offered to fix the clock once, but she liked it just the way it was.

Ivo: Anyway, she was trying to get the wings moving properly. Let's see what she left us.

Celestia: The gear assembly is missing.

Ivo: I've got some test gears we can use. The wings need to turn the right way, at a quarter of the winding gear's speed. Give it a try.

[Automatically open P2, a close-up test mechanism representing the bird's gear train; not an unrelated minigame. On close, return to shop and permit reopening.]

After solve:

Ivo: That's the arrangement. Lina made a replacement for that assembly herself. Took it home before she finished fitting it.

Ivo: Ask Mara if she's come across it. Two gears fixed together, brass, one smaller than the other.

Celestia: Thanks, Ivo.

Ivo: No trouble. Glad someone's finishing the job.

Objective: **Ask Mara at the bakery about the missing part.** No item awarded by Ivo.

### S04 — Mara's bakery

Celestia: Ivo helped Lina make a part for the bird. Two brass gears fixed together. Have you seen it?

Mara: She made it herself? I didn't know she'd been working on the bird.

Mara: I spent years telling her she could be anything she wanted. Funny how frightened I became when she started making plans to leave.

Mara: She was always taking things apart. Ruined my kitchen clock once; never did find all the screws.

Mara: Wait here, dear. I think I know where to look.

[Mara disappears briefly; dialogue closes, player can walk, exit blocked. Proposed wait: 2 seconds using gameplay time; automatic resumed dialogue after Mara returns, even if Celestia walked toward door. No leaving/retrigger while waiting.]

Mara: Here we are. Is this the one?

Celestia: That's it. Thank you.

Mara: I'm glad it's getting some use.

[Award gear assembly once; unlock exit.]

Objective: **Continue repairing the bird.**

### S05 — Repair shop second repair

Player installs the gear assembly into its mounting point, tests wings; next stage reveals a damaged circuit. Celestia observes the electronics without calling them a recorder or revealing the audio twist.

Celestia (thought): The wings are moving now. But this board's damaged.

Celestia (thought): Elin might have the right parts for it.

Objective: **Visit Elin's clock shop.**

### S06 — Elin's clock shop

Celestia: Hello, Elin. Could you help me with this?

Elin: Oh, I recognize that bird. It belonged to Lina, didn't it?

Celestia: Yes. Mara brought it in.

Elin: I used to see her through my window, standing by my sunflowers with that little bird of hers.

Elin: Sunflowers were her favorite. Always telling me I ought to plant a few more.

Elin: Such a lovely girl. She'll be dearly missed.

Elin: Anyway, what can I help you with?

Celestia: There's a damaged circuit inside the bird.

Elin: Let's have a look. I've got some spare connectors in that little box.

[Proposed order: the box must be opened first to obtain connectors for P3 circuit repair. This avoids repairing with unavailable parts. Box belongs to Elin, no special backstory for its combination. Elin does not give a direct combination clue or explain the clock. Clock symbol and four-digit lock are visible.]

Objective: **Search the town for clues to the combination.** P4 street clock puzzle can be closed and reopened. Required previous dialogue contains the clue; clock is non-interactive and readable. Correct code unlocks spare connectors once.

Elin: Ah, there they are. Try these on the board.

[Automatically open P3 circuit repair.]

After solve:

Elin: There we are. That should do it.

Celestia: Thank you, Elin.

Elin: You're very welcome, dear.

Objective: **Continue repairing the bird.**

### S07 — Repair shop, final obstruction

Celestia installs the repaired board and finds one remaining empty connector/socket. Test cannot complete the bird yet. Do not identify the missing recording contents or play an audio preview.

Celestia (thought): Almost. There's still something missing here.

[Mara appears near entrance/front desk via simple visibility change; no complex movement or cinematic sequence. Proposed: automatically trigger her dialogue after panel closes, keeping other interactions gated until the dialogue completes.]

Mara: Celestia? I found something else in Lina's room.

Mara: This little box had a note stuck to it. It's got your name on it.

[Show sticky note attached to box: “Bring to Celestia.” No other writing on the box.]

Mara: I suppose she meant to bring it here herself.

Celestia: Let me take a look.

Mara: I couldn't get it open.

Objective: **Unlock Lina's box.** P5 three symbol wheels, no labels, riddles, headings or inscriptions on the box. Player already knows the answers from Mara → Ivo → Elin. They need not leave the shop to solve it. Optional revisits remain possible to recover memories if needed (proposed: keep exit available until final playback; Mara stays in repair shop; repeat clues available there).

### S08 — Final assembly and ending

Box opens; a small removable module fits the last empty socket. No preview of recording. Celestia inserts it via a simple snap drag while Mara is present; no animated hands. On successful insertion, final playback starts once, without a separate dialogue or arbitrary reinteraction. Lock movement, exits and puzzle inputs. Fade ordinary soundtrack out before singing. Lina sings full song, then silence ~1 second, then the spoken message:

**Lina (recording): I love you, Mama. Even seas apart.**

Slow fade to black after the message; no additional dialogue. End menu with instrumental loop, Replay and Quit. Proposed fade 2–3 seconds, refine with playtest. Replay starts fresh repair-shop run directly (proposed); no prior clues, awards, NPC positions or puzzle states survive. Quit exits Windows player; Editor test behavior specified separately.

### S09 — Contextual early visits and revisits (draft)

- Wrong shop while looking for Ivo: Owner: “Morning! Looking for something?” Celestia: “Ivo's workshop.” Owner: “Have you tried the shop with ‘Ivo’s Workshop’ written above the door?” Celestia: “Right. Thanks.” Adapt names to actual destination. For other objectives, short welcome/“I'm just looking” rather than nonsense directions.
- Ivo repeat: Ivo: “Did you see that old clock across from the bakery? I still want to fix it, if I ever find the time. Lina always said broken things deserved a second chance.” Celestia: “I'll keep an eye out.”
- Mara repeat after retrieval, or in repair shop during final lock: Mara: “She was always dreaming about seeing the sea. That suitcase is still there, you know.” Celestia: “I remember.”
- Elin repeat: Elin: “I'll have to plant some more sunflowers. They were Lina's favorite.” Celestia: “They're lovely.”
- If puzzle unfinished: brief owner line, resume same puzzle. If solved: no replay of award, new clues or puzzle start; short contextual conversation only. Never let early conversation consume the required version.

## 6. Puzzle specifications — proposed details and confirmed P5 rule

All puzzles use readable 2D close-ups, clicks and/or drag/drop with snap zones. No physics simulations, timers, penalties or hint buttons. Incorrect tests show neutral mechanical feedback (e.g. no rotation, open path, lock remains shut), never a solution hint. Close/reopen preserves all unfinished arrangement state, including PIN digits and wheel selections, across travel and dialogue. Success is idempotent and can't be undone by revisiting. Reset everything on Replay. Use deterministic models separate from Unity views where practical. Agent must prove any layout is solvable and fair before implementing it.

### P1 — Inspect the bird (introductory)

Proposed 3 screws on rear panel; click each once in any order. Panel opens only after all 3 are removed. Click winding key to test: input rotates, output/wings remain still. Select the empty gear mount among visible components (other selectable areas: winding spring, intact gears). Require panel open + tested + empty mount selected; wrong selection gives neutral observation and no progression. No random multiple-choice quiz. On success, activate Ivo objective and door; no actual gear award. Partial screw/test state persists. Student verifies presentation feels like real bird disassembly.

### P2 — Ivo's gear train (medium, spatial + math)

Goal: output rotates same direction as input at 1/4 input speed. Pre-authored snap sockets and visually plausible two-stage compound gear test rig; no real physics. Proposed tooth counts, to validate with layout before approval:

- Input A: 12 teeth, clockwise, 120 rpm (test reference).
- Two compound options with common 24-tooth driven gear and either 12- or 24-tooth coaxial driver. The compound shaft rotates counterclockwise at 60 rpm. Two same-axis gears rotate at the same speed. Place the compound part on its keyed mount; one of two output paths is available depending on shaft position/compatible sockets.
- Output gear D: 24 teeth. Direct mesh from 12-tooth driver yields clockwise 30 rpm, correct. Direct mesh from 24-tooth driver yields clockwise 60 rpm, incorrect. Optional reversing idler path (12-tooth idler) between driver and output gives opposite direction, ratio unchanged. Idler is used only on a distinct pre-authored route, not squeezed into a fixed gap. The visual rig must have separate valid socket geometry or selectable route, and show actual meshes. Gear diameters and tooth count labels legible. Avoid a design in which wrong ratios cannot even be mounted; both compound choices should have a valid mounting route with compatible center distances. **Detailed socket coordinates and alternate compound geometry still require a validated mockup; this is a concrete rule proposal, not a finished layout.**
- Player drags gear assemblies and (if relevant) idler into sockets, tests winding key, observes direction arrows and rpm (or turns over fixed duration). Test feedback shows actual result, not which part to change. Reject invalid placements safely and keep prior state. Success requires connected valid path + correct direction + exact ratio. Award identification of missing assembly; Mara supplies it later. Test all alternative legal routes and combinations, plus incomplete/invalid placement, reopen and duplicate solve. If complexity threatens schedule, retain ratio + direction using a small set of pre-authored valid gear train routes, not simulated teeth collisions.

### P4 — Elin's spare-parts box (environmental)

A four-digit clock-style display (HH:MM), engraved clock icon; no written clue or explanation. Proposed stopped clock time **08:35**, shown from first street visit; hour hand lies between 8 and 9, minute hand at 7. Use ordinary 12-hour face and 12-hour code convention, so no 20:35 ambiguity. Clock must be readable without zooming or interaction. Earlier Mara favorite-spot memory and Ivo's broken-clock memory are required. Elin simply directs player to her box; no line about time or location. Objective invites finding a clue, not the solution. Incorrect PIN leaves locked and editable, no limit; correct unlock awards spare connectors once. Preserve partially typed digits on close. No need for a narrative explanation of the code.

### P3 — Circuit repair (medium, spatial + logic; occurs after P4)

Proposed small 4×4 board; two independent circuits with distinct terminal markings (colors plus shapes). Input A at left of row 1, output A at right of row 2; input B at left of row 4, output B at right of row 3. Grid indexed row/column 1–4. Pre-authored path model:

- A: (1,1) W–E straight → (1,2) W–S elbow → (2,2) N–E elbow → (2,3) W–E straight → (2,4) W–E straight. W entry at (1,1), E exit at (2,4).
- B: (4,1) W–E straight → (4,2) W–N elbow → (3,2) S–E elbow → (3,3) W–E straight → (3,4) W–E straight. W entry at (4,1), E exit at (3,4).
- Make (1,2), (2,2), (4,2), (3,2) rotatable; include several rotatable straights and decorative fixed component blocks at unused cells. Two missing connections: edge (2,3)–(2,4) and edge (3,3)–(3,4), filled by drag/drop short loose wire connectors obtained from box. Proposed added challenge: two alternate legal connector sockets per row (only one bridges each actual broken trace), shown by endpoint markings; no cross-circuit matching. Validate visual and logical clarity with a paper/mock board before approval. Player clicks 90° to rotate; drags wires to snap pairs; test button indicates each circuit's powered/not-powered status without showing answer. Success requires both complete independent networks, no shorts or illegal edges. Reject incomplete/wrong paths, wrong endpoints, crossing/shared connections where forbidden; do not consume connectors on failures. The path set above is a solvable baseline; exact initial orientations and alternatives must be agreed to make the challenge neither trivial nor unfair.

### P5 — Lina's final box (narrative deduction)

**Confirmed · 2026-12-14** — The required combination is **Sea → Repair tool → Sunflower**, left to right. The order corresponds to the chronological conversations with Mara, Ivo, and Elin. Other permutations are incorrect. The symbol lock has no inscriptions, labels, explicit hints, or riddles. Do not add a notebook, conversation history, or clue highlighting. Fresh-player testing assesses fairness. Changes to the required combination or order require explicit student permission.

Three rotating symbol wheels, no words or labels on the box. Proposed six options each: sea/waves, repair tool (wrench), sunflower, star, book, bird. Initial selection is wrong. Cycle by clicking, check by pressing lock latch (or automatic check proposed; approve one). All distractors must be visually distinct. No writing such as “what I dream of” or “a little of who I am”; sticky note separately says only “Bring to Celestia.” No hint system. The player need not leave the repair shop if they recall prior conversations. If they forgot, allow natural repeat conversations, without showing a transcript. On solve award final module once; insertion triggers ending exactly once.

## 7. Proposed progression / objective map

| State | Objective | Required action / gate |
|---|---|---|
| Opening | Talk to Mara | First conversation; exit blocked |
| Inspection | Inspect the mechanical bird | P1 success unlocks exit |
| Ivo | Visit Ivo's workshop | Required conversation, P2 solve |
| Bakery | Ask Mara at the bakery about the missing part | Retrieval wait/return; exit blocked only during retrieval |
| Mechanical repair | Continue repairing the bird | Insert part, test wings, reveal circuit problem |
| Elin | Visit Elin's clock shop | Required dialogue, then P4 box |
| Clock clues | Search the town for clues to the combination | Correct code obtains connectors |
| Circuit | Repair the damaged circuit | P3 solve, return to repair shop |
| Final obstruction | Continue repairing the bird | Install board; discover empty socket; Mara arrives |
| Final box | Unlock Lina's box | P5 solve |
| Final assembly | Finish repairing the bird | Insert module; trigger recording/fade |
| End | None | Replay / Quit |

Progression order matters; no early reward or future conversation triggers. Internal ownership: use a single chapter/run state authority (inspect actual code before choosing). Derived objective/UI/locations from that state. All required clues remain available until finish; no softlocks, duplicate rewards, stale modal locks or incorrect spawns. No visible inventory/journal. Menu state and full Replay reset verified end to end.

## 8. Approved original song lyrics

Mara sings first verse during opening; Lina sings both verses in the final recording. Melody not yet composed. Lyrics are original draft from the design interview, accepted by student.

> Little heart, don't turn away,
> We can try another day.
> Even when we disagree,
> There's a place for you with me.
>
> If the world should call your name,
> And our roads don't stay the same,
> Near or far, wherever you go,
> You're still loved, I hope you know.

After the song: about one second silence, then “I love you, Mama. Even seas apart.” Fade afterward. No other dialogue. End menu uses instrumental melody on loop. Produce assets with documented origin and usage rights during HA04.

## 9. Existing implementation and migration boundaries

Keep existing movement, New Input System, safe interaction dispatch, location transition infrastructure, owner-scoped input locks, chapter/run state where suitable, automated test assemblies and Replay reset mechanisms. Inspect before choosing refactors. Adapt HUD objective, NPC conversation sequencing, scene authoring and state transitions. Replace obsolete player-facing notebook/inventory/report and original measurement/award route intentionally, not by silently deleting working systems. Existing tests must remain until an approved replacement spec justifies changing expectations; keep independent lock, replay and interaction regression coverage. Preserve completed Task 1 (PR #2, b72e02f, merged main reported 94be976) as historical achievement, not a failed task. No changes to old commits or evidence. Later specs may supersede earlier behavior explicitly. Avoid broad rewrite; preserve a playable baseline on main between tasks wherever practical.

## 10. Draft scope priorities and roadmap

These are proposed logical task groups, not approved branches or deadlines. Use current repository backlog IDs, split groups into small feature tasks with dependencies, and choose one at a time. Each implementation task has a one-feature spec, plan, acceptance criteria, tests, fresh review and PR. Keep the old playable route until replacement is integrated; use a controlled transition plan rather than leaving main unplayable.

The [R00 task plan](Plans/02-RepairedRedesignMigration.md#redesign-roadmap) records the approved incremental direction as an actionable dependency sequence. It separates run state from the menu and Replay task, and separates final assembly and playback from full-route verification and cutover. P4 supplies P3's connectors. Future slice specifications and implementation still require approval.

| Group | Priority | Goal / dependency | Effort |
|---|---|---|---|
| R00 | Must | Documentation-only reconcile HLD, backlog, completed Task 1, this design brief and migration strategy | S |
| R01 | Must | Run-state and objective migration; menu/Replay baseline; remove obsolete UI only with an approved transition | M |
| R02 | Must | Speech bubbles, word reveal/continue, modal locks, speaker sequencing and placeholder audio hooks | M |
| R03 | Must | Continuous street camera and doorway mapping; new fixed bakery/Elin interiors; ground objects | M/L (split) |
| R04 | Must | Opening Mara dialogue, exit gate, P1 inspection and Ivo objective | M (split) |
| R05 | Must | Gear P2 rules/UI, Ivo dialogue and natural transition | L (split model/UI/route as needed) |
| R06 | Must | Bakery retrieval and mechanical installation; correct state gates and repeat dialogue | M |
| R07 | Must | Elin dialogue and P4 street clock lock with recoverable clues | M |
| R08 | Must | P3 circuit board rules/UI and installation; test model first | L (split) |
| R09 | Must | Final obstruction, Mara arrival, symbol lock and final assembly | M/L (split) |
| R10 | Must | Recording/fade/end menu/Replay/Quit; placeholder clips for functionality | M |
| R11 | Must | Integrated route, regression tests, Windows build and student full playthrough | M |
| R12 | Must | HA04 coherent AI visuals, music, SFX, UI, song vocals; asset provenance | L (split by asset group) |
| R13 | Should | Extra decorative variety, additional ambient sounds, visual polish beyond baseline | S/M |
| R14 | Could | Extra short nonessential shop banter | S |

**Riskiest Must:** gear/circuit puzzle correctness and UI integration plus end-to-end migration. **Proposed Plan B, requiring student approval:** use smaller fixed-slot gear and circuit models with deterministic validation rather than physics or a generalized puzzle engine. Do not remove the story, final recording or essential clue route without student approval. If time is short, reduce decorative variety/optional banter first. Keep the HA02/HA03 historical submission evidence; don't claim revised game was previously submitted or tested. Revised HA04/final scope feasibility must be checked with actual deadlines and course documents.

## 11. Verification targets (to split into specs)

- Start Play, talk to Mara, block early door with no text, unlock only after P1; no early clue or item awards.
- At 1280×720 read speech bubbles, prompts, small objective, board symbols and clock face. Continue reveal/advance; movement, doors, world interaction blocked throughout dialogue; restoration handles held keys and owner-specific locks. No extra HUD.
- Walk both directions from middle of street, observe scrolling and bounds; all shops not visible at once; enter correct doorway and return to its corresponding location; fixed interiors, grounded sprites and no decorative interactions.
- Early visit/revisit branches, bakery wait gate, automatic return, persistent puzzle attempts, invalid attempts without penalties, unique rewards and no out-of-order progress.
- Deterministic puzzle tests from approved spec: negative/positive cases, accepted solutions, invalid states, duplicate calls, reset. Gear ratio/direction, circuit graph validity, code and symbols independently checked. Keep relevant legacy input/replay regression tests.
- Complete whole path twice; confirm recording starts once, original melody isn't confused with reconciliation song, audio priority and silence/fade correct; only Replay/Quit on end screen. Verify Windows build outside Unity and Quit behavior. No console errors/warnings in original project. Distinguish actual player checks from agent automated and fixture evidence; do not claim unperformed tests.

## 12. Source and approval notes

Design decisions derive from the student/assistant interview. Course alignment checked against the available files: Lesson 01 (slides 4, 7, 9: student ownership, HA deadlines, disclosure); Lesson 02 (slides 23, 30, 33–38: interview, keep/change/reject, MoSCoW, one-page HLD, Dev Log); Lesson 04 (slides 8, 19, 21–27: focused sessions, spec-first, Unity verification); Lesson 06 (slides 22–28, 35–39: deterministic retained tests, red-before-green, student commit); supplied SPEC-template.md and CLAUDE-template.md. Supplied HLD.md.pdf and Backlog.md.pdf are blank course templates, not the current repository design. The latest repository and later lesson/assignment sheets were not inspected for this brief; agent must read the live project and available instructions. No code, Unity scene, repository or GitHub change has been made in this design session. Exact puzzle layout, script, scope breakdown and timing proposals require student review. No implementation authorization is implied.
