# Procedural static variants

## Goal

Meet two distinct HA04 code-generated variant methods using the approved palette without depending on generated art.

## Acceptance criteria

- PV-01 Generate one noninteractive planter silhouette with clay and teal palette variants. Geometry, transparency and dimensions remain identical; base colours come from ArtStyle v0.5. Use clean antialiased edges consistent with the approved illustrated style. Resampling may produce documented interpolated edge colours; do not impose pixel-art rendering to force every output pixel to equal a base swatch.
- PV-02 Generate one repeatable two-colour UI border tile. Horizontal and vertical repeat edges are seamless and representative panel layouts retain readable content margins. Procedural tiling is distinct from the planter palette swaps.
- PV-03 Generation is deterministic and repeatable with recorded parameters. No colliders, input, progression or interaction changes. Output filenames distinguish code-produced assets from externally generated art.
- PV-04 Preserve recipe/source, parameters, output hashes and actual code/tool attribution in AssetLog. State production integration separately from isolated generation verification.
- PV-05 Verify dimensions, alpha, palette membership, unchanged planter silhouette across variants, repeat edges and representative 1280×720 samples. Later actual scene/menu use remains the respective owner's responsibility.

## Edge cases

Do not claim final compliance from naming two techniques alone. Both outputs must exist, be usable, logged, and later verified in actual game use. No AI image generation or unsupported third-party provenance.

## Examples

The same planter is rendered in approved clay or teal; a two-colour tile repeats around sample panels with no visible seam.

## Out of scope

Credits, menu access, scene placement, puzzle geometry, clock/flower clues, Celestia animation, sound variants and any change to movement.
