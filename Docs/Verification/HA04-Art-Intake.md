# HA04 isolated approved-art intake — actual evidence, 2026-12-30

Branch codex/ha04-world-art, base c84bbda9abc69ae4d5dd62fa9f391c492578b5d7, short worktree C:/UnityProjects/Repaired-HA04-Art. Scope is intake and scoped import verification only, not Chapter integration. No scene, prefab, controller, approved painting, frozen A1/B/C file, commit, push, merge or PR was changed by this author. Coordinator owns the separate Dev Log change.

## Completed data and normalization

-24 supplied files decoded as genuine PNG;24 untouched originals archived under ArtSource/HA04/<role>/Original/<original filename>, exact source hashes preserved.22 selected Unity PNGs:21 deterministic new copies plus existing Celestia derivative reused byte-exact. The two shop-specific counters are archive-only; UniversalShopCounter is the sole selected shop counter. Bakery customer/baking areas remain separate assets, not a new room/travel mechanic.
- Source and derived dimensions, alpha ranges/bounds, hashes, roles/status, crop/resampling, pivots/PPU/max targets and provenance unknowns are recorded in Assets/Art/HA04ArtIntakeManifest.json and Docs/AssetLog-ArtIntake.md. Actual imported GUID/settings are separately recorded in Docs/Verification/HA04-Art-ImportSettings.json (22 rows).
- NPCs use the previously approved significant-alpha>=8 crop rule, full RGBA retained inside the crop, uniform linear-light premultiplied Lanczos to224 visible pixels on256square with16px sole baseline. Mara content77x224/bbox(89,16,166,240), Ivo71x224/(92,16,163,240), Elin65x224/(95,16,160,240). Removed peripheral alpha1..7 counts are1362,46936,263 respectively, recorded exactly; no anatomy stretching. Sources unchanged.
- Bird/props/exteriors trim alpha==0 padding only, retaining every nonzero alpha/glow; bird maximum alpha254 preserved. Closed bird painted accents do not alter the approved three separate interactive P1 screws. Street layers retain native2172x724 with4096max size. Five interior images normalize1280x720 through negligible (<0.5%) proportional cover crop; transparent exteriors retain their full silhouettes, not a forced16:9 crop.
- Celestia source SHA256 matches the prior approved original; outputPNG is the prior C derivative. Existing C metadata was NOT correctly configured (100PPU/center/Tight/default compression/fallback physics). Only the isolated copy is corrected to128PPU/pivot(.5,.0625)/FullRect/Bilinear/no compression/no mipmaps/no fallback physics, retaining GUID7c95f8e7ecf151543a63f62041ca171d. Old C image/meta remain untouched. Existing C Art/Characters/Celestia folder GUIDs are preserved; new child GUIDs are distinct.
- World/cutout72PPU is a reference import scale; native unit footprints are logged, with final scene placement deliberately unassigned. No artificial opacity was applied to sources with alpha254.
- Format-detected WebP input is supported/tested, but all actual sources are PNG and no unnecessary WebP conversion occurred. Actual tool/model/prompt/licence/generation dates remain UNKNOWN; no historical prompt pack was fabricated as actual provenance. Original bytes/user source path/hash/intake date are known. Source publishing clearance remains pending.

## Actual checks and failures retained

1. Offline first four-check run:3 passed/1 failed. The fixture incorrectly expected alphaMin1 inside a rectangular crop containing transparent holes; corrected expected minimum0 while retaining an explicit alpha1 pixel preservation assertion. No image/algorithm defect was concealed. Next4/4 passed.
2. Final focused offline tests after significant-alpha alignment regression added:5/5 passed in0.300s. Covers nonzero-alpha/glow preservation, immutable originals, format-detected WebP, NPC baseline/aspect and peripheral specks, negligible crop and rejection of destructive crop.
3. Read-only in-memory re-derivation of all21 new selected PNGs reproduced every recorded derived SHA256; no files rewritten by that check. Independent B reviewer separately verified24 archived hashes/22 selected hashes/counts and no duplicate GUIDs.
4. One hidden Unity6000.3.28f1 Editor launched on the short worktree after Win32 found no Unity.exe; PID10696, raw external log C:/UnityProjects/Repaired-HA04-Art-editor.log. Initial Pipeline lookup while startup compiled was unavailable; no duplicate Editor launched.
5. Initial Configure stopped because a minimal fresh TextureImporter defaulted to Cubemap even though type/mode were Sprite/Single. Initial scoped EditMode group1/4 passed,3 failed; actual loaded object was UnityEngine.Cubemap. Corrected the required scoped Configure step to explicit Texture2D. Fresh minimal PNG metadata still does not emit that default; every fresh intake MUST run Configure before sprite use (known nonblocking limitation N01). Source/derived image bytes never changed for this correction.
6. Compilation status then completed with failed=false,errors=[],compilationFailed=false. Scoped Configure applied/validated all22 sprites and wrote actual settings report. Final HA04ArtIntakeTests4/4 passed (0 failed/skipped/inconclusive), duration0.17s. Checks all22 actual imports, reused Celestia GUID/256size/128PPU/(128,16)pivot, native street dimensions/max>=4096 and excluded counters/22selected count.
7. Final Console ground truth0errors/0warnings; no cosmetic clearing performed. Final readback playing=false/dirty=false; editor quit exit0 saved=[],discarded=[]. Subsequent Win32 query returned no Unity.exe. Exclusive lane released. No PlayMode, broad regression, Chapter wiring, production route or Windows run was performed or inferred.
8. Verification-only HA04-NPC-Normalization-Preview.png compares Celestia/Mara/Ivo/Elin at126px visible height on cream/ink. Author inspected it: coherent proportions/baseline and no obvious alpha halo. This is an offline diagnostic, not a student GameView acceptance or a shipping asset.

## Commands actually executed

Bundled Python26.1221 runtime:
- python -B Tools/test_ha04_art_intake.py -v (initial fixture failure; corrected4/4; final added-case5/5).
- python -B Tools/ha04_art_intake.py --source <approved Repaired_assets folder> --reuse-root <existing C worktree> --intake-date2026-12-30.
- Read-only Python source/derived hash checks and in-memory deterministic21copy re-derivation; no original writes.

Existing Unity CLI, project-path . at this short worktree:
- script recompile_status; script recompile; script recompile_status.
- --result-only script eval --code 'HA04ArtImportSetup.Configure();' (first Cubemap failure; corrected22pass).
- test run --mode EditMode --filter HA04ArtIntakeTests --async-tests true; test status --detail full, waited for completed.
- console get --tail3/4; readback of playing/active-scene dirty; editor quit.

Raw focused output: HA04-Art-Tests-Final.xml, HA04-Art-Compilation.txt, HA04-Art-Console.txt. The XML was copied only after confirming the final4/4 and exact test-group name. Generated artifacts remain uncommitted for independent review. git diff --check passes; Unity incidental normalized EditorBuildSettings/ShaderGraph line-ending churn and .vsconfig are excluded/preserved. Coordinator's Docs/DevLog edits are separately owned.

## Remaining gates and coordinator session notes

Independent final review; student actual-size/import review; student Dev Log personal fields and own commit/push/PR gates. A1 must merge before actual Chapter integration; no merge approval is inferred. Missing actual generator/source/licence records remain explicit. Later integration must preserve existing controls, three-screw P1, all puzzle/story gates, notebook and Replay.

Session notes: approved24-source intake, reused Celestia PNG/GUID with corrected isolated import,22verifiedsprites, two excluded counters, exact hashes/alpha/baseline/PPU report; offline5/5 and finalUnity4/4/Console0/0 after retained initial failures; Editor cleanly quit, lane released; no source painting/gameplay/scene changes or provenance invented. How I verified it and Time spent remain for student completion. Source/Editor scripts are now frozen for review; later explanatory ledger/manifest annotations did not alter selected image bytes or import settings.
## N01 — nonblocking fresh-metadata limitation

Independent review found the generator prepares a textureShape string but does not interpolate it into fresh metadata. No additional source fix was approved or performed after review. Existing22 sprites are correctly configured/validated by the mandatory explicit Configure step and final4/4 remains valid. Future fresh batches must run that same required Configure step before sprite use; do not claim the initial metadata template is corrected. This limitation is deferred under the deadline instruction; no new test or Editor action is implied.
