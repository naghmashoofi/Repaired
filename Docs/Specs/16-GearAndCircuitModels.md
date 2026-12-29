# B1 · Gear and circuit deterministic models

## Goal
Evaluate the approved P2 and P3 arrangements deterministically for later presentation and story integration.

## Acceptance criteria
- R05a-01 Four approved keyed compound configurations retain correct geometry and optional idler. At120rpm clockwise input only direct12T driver produces30rpm clockwise. Other mounted configurations yield60clockwise,30counterclockwise or60counterclockwise. Missing parts are incomplete, incompatible malformed inputs rejected.
- R05a-02 Evaluation preserves input arrangement, supports unlimited attempts, reports observable signed output speed and connectivity. No reward or story change. Future UI clearly distinguishes input/output and compound layers, animates actual direction/speed without requiring ratio knowledge, does not expose axle coordinates or four answer choices.
- R08a-01 Approved4x4 board retains seven clockwise-rotatable cells, two interchangeable connectors, isolated pads and independent A/B networks. Correct solved arrangements power both; reciprocal connected ports are required. Return each powered result independently.
- R08a-02 Incorrect rotations, absent or isolated-pad links, malformed drafts and illegal endpoints cannot solve or mutate arrangements. No automatic answer reveal. Future UI uses colour+symbols and fixed/rotatable distinction.
- B1-01 Pure models do not mutate caller arrays, hold progression state, consume parts or call Unity runtime. Later callers own current-draft persistence and guarded completion. Circuit eligibility remains after P4; model evaluation alone grants nothing.

## Edge cases
Validate lengths, legal routes/counts/quarter-turns/socket choices; reject unknown values safely. Test incomplete configurations separately from malformed ones. Equivalent valid arrangements can succeed based on connectivity, not comparison to a single answer.

## Examples
Direct12T passes,24T direct too fast; idler reverses direction. Wrong circuit connector only disables its own network when other network valid.

## Out of scope
Scenes, final artwork, input presenters, dialogue, shared run state and reward integration.
