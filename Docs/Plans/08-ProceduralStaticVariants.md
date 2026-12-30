# C1 procedural pilot · approved 2026-12-29

Student approval covers Spec17 PV-01..05, one noninteractive planter with palette swaps and one seamless two-colour UI border. This is a bounded slice of C1/R12a; keep one branch/PR for the approved C1 package, retaining slice criteria.

Prerequisites are approved ArtStyle v0.5 and palette only. No generated artwork required. C owns isolated generator code, retained tests, generated derivatives and metadata in its own worktree. Coordinator owns shared plan/log consolidation. A owns later scene/menu placement; B owns puzzle geometry.

Implement deterministic generation, inspect output sheets, test dimensions/alpha/palette/silhouette/repeat edges, and compile/run targeted Unity checks only with the serialized lane. Report isolated samples separately from actual game integration. Preserve recipes, source and generated files in AssetLog; actual generation dates and hashes only after execution. Independent review and student visual approval required before release. No commits, pushes or PR without existing student workflow.

Status implementation authorized. Credits remain separately pending approval. Final HA04 acceptance requires both methods visibly used and verified in game, not only generated files.
