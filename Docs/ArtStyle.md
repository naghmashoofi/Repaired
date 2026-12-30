# Repaired · Art direction v0.5 — approved NPC and environment direction

The current authoritative direction is [ApprovedArtDirection-v05.md](ApprovedArtDirection-v05.md). It supersedes conflicting older wording below, retained as history. Current exact approved prompts are preserved in [Prompts/StaticAssets-v05.md](Prompts/StaticAssets-v05.md). Mara is 45, Ivo 60, Elin 32 and a florist. NPCs face left. Bird is wooden with teal wings. Interiors require actual side-wall doors/counters. Technical imports and approved sources remain preserved. Notebook preservation is explicitly approved. No new artwork generated.

## Historical v0.4 baseline

## Six parts

1. **Palette** · Ink #293138 for silhouettes and text, linen #FFF0CE for panels and highlights, teal #367570 for Celestia and controls, brass #DDA547 for mechanisms and petals, clay #A95440 for shop details.
2. **Shapes and lines** · Rounded forms, tapered contours, readable teeth, screws, wire ends and silhouettes. Clock and flowers are ordinary scenery.
3. **Size** · Propose 128 PPU for Celestia. Normalize characters to 256×256 cutouts on a consistent foot baseline, bird to 512×512, interiors to 1280×720. Build street width from a 16:9 painted base with code repeats and unique signs. Validate door, counter and clock overlays against A’s camera before commissioning environments.
4. **View and light** · Side-on orthographic, horizontal baseline, upper-left light and contact shadow.
5. **Mood** · Nostalgic, cozy, handcrafted and emotionally expressive.
6. **Never** · Pixel art, watercolour, 3D renders, generated text, accidental puzzle answers, hovering feet or a premature recording reveal.

## Style block

Nostalgic, cozy, handcrafted and emotionally expressive 2D illustration. Use clean rounded outlines, simplified shading, restrained texture and proportions readable at gameplay scale. Preserve Celestia’s curly brown bun, teal ribbon, cream rolled sleeves, teal apron, pouch, dark trousers and brown boots exactly as in the approved revised reference. Side-on orthographic view with soft upper-left light. No redesign, glow, pixel art, watercolour or 3D rendering.

## Tech block · character

One full-body figure in strict right-facing profile on a transparent square canvas. Centre the body horizontally. Leave one sixteenth of the canvas clear above the hair and below the soles. Keep the entire silhouette in frame and readable at 126 pixels tall. No ground shadow, background, labels, palette, border, extra poses, panels or sheet.

## Whole-game list and budget

| Method | Scope | Dependency |
|---|---|---|
| generate | G1–G4 playable Celestia and three shopkeepers, G5 bird, G6–G10 street and four shops | Confirm scale, interior masks and street framing. No enemies or on-screen Lina role. |
| code | Menus and credits, prompts, speech UI, objectives, buttons, signs, doors, benches, counter, planters, clock, flowers, all puzzle geometry and labels, rewards, installation states, fade | Use the approved puzzle layouts only. Generate no clue text. |
| code | Variant 1, palette-swapped planters and awnings. Variant 2, procedural wing and gear motion. Additional subtle step-pitch variation. | Keep speech pitch fixed per speaker under Spec 14. |
| code | Actions, interactions, UI, every repair event and two original jingles listed individually in AssetLog | Propose success for solves and neutral retry for rejected tests. Confirm with student and lecturer that retry meets lose-jingle intent. Never introduce defeat or interrupt final playback. |
| generate | M1 gameplay instrumental | Verify active provider terms and available balance first. |
| pack | Supplied original vocals, spoken message and licensed font | Confirm performer, composer, permission, actual source and credit. |
| code | End-menu instrumental using the approved original vocal melody | Hold until matching source exists. |

The accompanying AssetLog worksheet enumerates planned assets individually. Use one student-approved original melody across Mara’s verse, Lina’s complete song and the ending instrumental. Gameplay bed is separate. Vocal recording route is a proposal requiring approval and available performers.

**Image budget** · One idle first. Ten base images plus six separate walk frames and three retries total 19, or 14 with one walk strip. [ChatGPT Free](https://help.openai.com/en/articles/9275245-chatgpt-free-tier-faq) has separate image limits without a guaranteed daily allocation. No account balance verified. Check the in-product allowance before production, record resets and actual attempts. If short, pause and verify another free provider with publication rights, log the switch and reuse the approved anchor. [Output terms](https://openai.com/policies/terms-of-use/) assign output rights subject to law and input rights. Check the applicable regional terms. Disable training before upload under [Data Controls](https://help.openai.com/en/articles/7730893-data-controls-in-chatgpt).

**Music budget** · [Stable Audio Free](https://stableaudio.com/pricing) lists 50 monthly credits. One track and at most two retries. Read the actual cost per request and remaining credits before generation. A 3-attempt plan fits only when three times the displayed cost fits the remaining balance. [Provider guidance](https://kb.stability.ai/knowledge-base/stable-audio-commerical-and-usage-licensing) permits game embedding on Free subject to applicable terms and AUP. Check current credit obligations, training controls and rights at use. No paid spend or account checks assumed. A verified CC0 gameplay pack is the assignment fallback requiring student selection.

## Prompt rules for project guidance · proposed pending exact kit

Read Docs/ArtStyle.md and the latest approved anchor. Write the complete subject + identical style + identical tech blocks, save exact prompts with version and asset ID. Student pastes unchanged and selects the result. The original concept remains approved history. Use the revised idle reference as the character design anchor once technical checks pass. Await approval before any pixel processing. No automatic edits or regeneration. Keep every untouched original under ArtSource/<asset>/<attempt>/ outside Unity, including rejected attempts. Normalize only copies. Check dimensions, alpha, palette, framing and naming. Show anchor comparisons at play scale. If rejected, change one subject constraint, archive the prompt and record the effect. Never amend the prompt inside the tool. Log each origin, change, credit, training control and significant AI contribution.

## Prompts

Drafts only. Do not generate before approval. Each visual paragraph is one complete prompt.

### G1 · v0.3 historical draft only

The original concept sheet established direction. The revised single figure in ArtSource/Celestia/Idle/ApprovedReference is the v0.4 design anchor. Its actual prompt is unknown. Do not reuse the following historical draft as evidence or regenerate the idle. Walk requests remain on hold until the production idle passes review.

Use the attached concept only as a design reference. Draw a new single idle sprite of Celestia, a quiet repairer with a gentle, attentive expression. Group her curly brown hair into a few large shapes around the bun and retain the tied teal ribbon and one loose face curl. Preserve the cream rolled sleeves, muted teal work apron, simple belt pouch, dark trousers and brown boots. Simplify seams, laces and pocket details. Relax her shoulders, keep both hands empty at her sides and rest both boots on one level baseline.

Nostalgic, cozy, handcrafted and emotionally expressive 2D illustration. Rounded silhouettes, tapered warm dark contours, broad colour shapes, restrained shading and subtle grain. Side-on orthographic view, soft upper-left light. Match the attached concept’s warm brown, muted teal, cream and leather tones. No pixel art, watercolour or 3D rendering.

One full-body figure in strict right-facing profile on a transparent square canvas. Centre the body horizontally. Leave one sixteenth of the canvas clear above the hair and below the soles. Keep the entire silhouette in frame and readable at 126 pixels tall. No ground shadow, background, labels, palette, border, extra poses, panels or sheet.

## Import and motion proposal

A’s ChapterSceneBuilder uses orthographic size 5. At 1280×720 this gives 72 screen pixels per unit. Coat bottom −0.80 to hair top +0.95 equals 1.75 units or 126 screen pixels. Collider 0.8 × 1.6 remains unchanged.

Normalize a working copy only to 256×256 RGBA, visible height 224 px at 128 PPU. Soles y=16 from bottom, hair top y=240. Custom pivot (0.5, 0.0625), visual child local (0, −0.8, 0), unit scale. Sprite (2D and UI), Single, Full Rect, sRGB, alpha from input, bilinear, clamp, mipmaps off, max size 256, uncompressed first comparison. Future strip 1536×256 uses Multiple, max 2048, six fixed 256 cells and identical pivots.

After idle approval, plan six rightward frames covering contact, down and pass for alternating legs. Mirror only the renderer for left. Advance by actual distance excluding teleports. Example two-unit stride at configured 4 units/s gives 0.5 s per cycle, 12 frames/s and 24 screen pixels travelled per frame. Tune stride to drawn planted-foot displacement. Idle when stopped. NPC breathing on visual children around planted pivots only. Preserve roots, colliders, movement and interaction anchors. Verify baseline, alpha edges, both directions, slide, stops, dialogue locks and relocation at 720p.

[Unity sprite import](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-reference/texture-type-sprite), [mirroring](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/spriterenderer/flipx), [walk phases](https://learn.toonboom.com/modules/walk-cycle-animation2/topic/walk-analysis).

G2–G10 require revised prompts after approval.

### M1 · Gameplay · v0.1

Original quiet instrumental loop for walking between small repair shops, soft felt piano and muted plucked strings, sparse steady pulse, space for speech, gentle curiosity, restrained dynamics, clean loop boundary, no vocals, no recognizable tunes.

## Prompt notes

v0.4 approves cleaner contours, reduced shading and restrained texture. The uploaded PNG has faint nonzero background pixels. No correction attempted. Earlier rejected outputs and edits remain unverified. Record attempt ID, mismatch, one change, outcome, student selection and anchor version. Never report an untested fix as effective.

## Import and acceptance

Proposed world sprites use Sprite (2D and UI), Single, sRGB, alpha for cutouts, bilinear, clamp, no mipmaps, maximum size at least source dimensions and agreed PPU. Verify feet pivots, align contacts, inspect compression at 1280×720. Keep short effects responsive, long audio as Ogg Vorbis, loop only beds and end instrumental. Check original sizes before commit against GitHub limits. Preserve masters untouched. Verify voice priority, final message once, complete fade, no repeated voice, clean Replay. Confirm student Inspector samples, full Editor route with no placeholders or Console errors, asset coverage, required credits, two Windows runs under R11 and a clean pushed submission.


Approved deterministic idle processing · Original B5D6BFFD… retained unchanged. A rectangular source crop [305,722) × [72,1490) follows alpha ≥8 bounds, excluding 213 faint alpha 1–7 pixels outside. All in-crop alpha contributed to linear-light premultiplied Lanczos resizing. Rounded width to 66 px for 224 px height, then padded to 256² RGBA. Visible half-open bounds [95,161) × [16,240) at alpha ≥1, ≥8 and ≥128. Set pivot (128,16) from bottom, 128 PPU. Offline 126 px review against black, checker, silhouette, Repair and IvoStreet crops showed no visible glow. Unity import, metadata, runtime appearance and student acceptance pending.
## Walk right · v0.4 draft for student approval only

Attach Celestia-idle-v04.png. Paste the next three paragraphs unchanged only after approval.

Draw exactly six distinct sequential frames of the attached Celestia walking right in place, viewed in strict side profile. Keep the same gentle expression, empty hands, body proportions, costume and hair silhouette. Frame 1 near heel forward touching down, far toes behind. Frame 2 weight settles over bent near knee, far heel lifted. Frame 3 far foot passes forward beneath hips, near leg supporting. Frame 4 far heel forward touching down, near toes behind. Frame 5 weight settles over bent far knee, near heel lifted. Frame 6 near foot passes forward beneath hips, far leg supporting, flowing back into frame 1. Swing each arm opposite its leg. Slight vertical weight shifts only. Keep the planted sole on the shared floor line. No duplicated endpoint.

Nostalgic, cozy, handcrafted and emotionally expressive 2D illustration. Use clean rounded outlines, simplified shading, restrained texture and proportions readable at gameplay scale. Preserve Celestia’s curly brown bun, teal ribbon, cream rolled sleeves, teal apron, pouch, dark trousers and brown boots exactly as in the approved revised reference. Side-on orthographic view with soft upper-left light. No redesign, glow, pixel art, watercolour or 3D rendering.

Output one transparent horizontal 1536×256 PNG strip with six equal 256×256 cells, chronological left to right. Centre each pelvis above local x=128. Set ground 16 px above each cell bottom. Match the 224 px standing height from the reference, allowing slight compression during weight transfer. Keep the entire silhouette inside each cell. No idle pose, left-facing frames, text, numbers, grid lines, background, ground shadows, borders or extra figures.

## Static asset priority decision

Student accepted cutout feasibility findings and rejected the current cutout approach for production. Preserve the approved idle, rejected Walk01, extracted diagnostic poses and feasibility report. Celestia animation is deferred until essential character and environment assets are ready. Movement remains4units/second.2–2.5units/second is a future gameplay test only, not an approved change. Static generation prompt pack is preserved externally in Static-assets-prompts.md. All new artwork requires student approval before generation/integration. No new character details are treated as settled by prompts.

## HA04 execution v0.6 — approved current direction

The student approved the deadline execution plan and Spec18, including strict flat 2D cross-section interiors, separate bakery customer/baking areas, no interior door sprites, a universal square strict side-profile shop counter, and no festival decoration. These decisions supersede earlier shallow-depth/door-generation instructions above; historical prompts remain unchanged. Approved characters, wooden bird, environments and props are reused, not regenerated. Precision puzzle graphics, UI and simple mechanisms are procedural. The original Celestia anchor and existing palette remain authoritative. Preserve existing notebook, click controls, final drag and direct ending/Replay. The neutral retry jingle adds no defeat state. Credits/Back is accessible after the final message beside Replay, without a new ending menu/fade. Course template files remain unavailable; latest explicit user authorization uses the existing assignment and Lesson10 requirements as the working format, without claiming exact template conformity.