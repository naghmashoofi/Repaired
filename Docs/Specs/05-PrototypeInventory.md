# Prototype inventory

## Goal

Retain the replacement linkage as visible evidence that the measurement puzzle was solved and allow the return conversation to verify it.

## Acceptance criteria

1. INV-1 - Given the measurement puzzle is solved for the first time, when Ivo grants the reward, one Replacement Linkage item is added to the inventory.
2. INV-2 - Given the inventory contains the linkage, when the inventory display is shown, the item name and placeholder icon or text marker are readable.
3. INV-3 - Given the player changes locations, when the inventory is checked, the same linkage remains present.
4. INV-4 - Given the player repeats dialogue or reopens the solved puzzle, when rewards are evaluated, no second linkage is added.
5. INV-5 - Given the player reports back to Mara, when completion eligibility is checked, the inventory confirms the linkage is present.
6. INV-6 - Given a new replay begins, when the prototype resets, the inventory is empty.

## Edge cases

- An attempt to add the same unique item twice is ignored and logs no error.
- Closing and reopening the inventory display does not change item data.
- The item is not removed by an incorrect answer, location transition, or repeated inspection.

## Examples

- The prototype inventory may be a compact on-screen list with Replacement Linkage and a simple square icon.

## Out of scope

- Drag and drop, item combining, quantities, sorting, equipment, dropping items, save persistence, and final artwork.

## Next implementation slice: One unique replacement linkage

Approved and implemented · 2026-11-29. Inventory is a prerequisite for awarding the measurement reward. At 661d159 the live objective exists and Inventory is absent.

- Add a session-scoped Inventory owner and one shared item ID, ReplacementLinkage. Provide membership and an add-if-absent operation that returns whether it inserted the item. A second addition leaves one entry and produces no error. Start empty on a fresh scene session.
- Place the inventory owner and a compact, non-modal readout outside the three location roots. Use “Parts: none” and “Parts: Replacement Linkage” as proposed placeholder text. Show the readout on the existing Canvas during normal movement. It takes no input.
- PrototypeProgress is the only gameplay caller that grants the linkage. A future report can query inventory membership. The measurement UI and Ivo dialogue cannot grant items directly.
- Verify the prerequisite with a disposable Play Mode harness before wiring the reward. Check an empty start, add the ID twice, read the one visible entry, use all four doors and restart Play Mode to confirm empty state. Discard the harness before normal route verification.

Spec 08 includes release-path checks for INV-1 through INV-4 and the fresh-session portion of INV-6. INV-5 and Replay verification are deferred until the report and completion slice.
