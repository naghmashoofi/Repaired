# HA02 prototype feature specs

These specs define the Lesson 7 prototype and are the authority for implementation and Play Mode checks. The prototype demonstrates one complete Explore to Investigate to Solve to Report loop with placeholder presentation.

## Prototype flow

1. Start in the Repair Shop and accept Mara's request.
2. Inspect the mechanical bird and diagnose the damaged linkage.
3. Cross the Village Street and enter Ivo's Workshop.
4. Measure the reference linkage and enter the correct value.
5. Receive one replacement linkage in the inventory.
6. Return to Mara and report the result.
7. Reach a clear prototype completion screen with Replay and Quit actions (spec 10); the full Main Menu flow is deferred to HA03.

## Recommended build order

1. Horizontal movement
2. Location transitions
3. Interaction and inspection
4. Basic dialogue
5. Prototype inventory
6. Session progression
7. Bird diagnosis puzzle
8. Linkage measurement puzzle
9. Feedback and safe retries
10. Prototype completion

The first movement feature already exists, so its spec records the behavior that must remain true. Every later feature must be implemented only after its spec is reviewed.

2026-11-25 inspection: movement and location/door interaction code already exist; their current Play Mode checks remain pending. The next unfinished slice is the inspection addendum in spec 03. See ../HA02-Preparation.md for the evidence, staged plan and missing context-kit caveat.
