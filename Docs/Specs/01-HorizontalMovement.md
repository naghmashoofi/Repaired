# Horizontal movement

## Goal

Let the player explore the 2D side-view prototype with responsive horizontal movement that supports the warm, deliberate investigation experience without adding platforming.

## Acceptance criteria

1. MOV-1 - Given the player is standing in a playable location, when D or Right Arrow is held, the player moves right at 4 Unity units per second.
2. MOV-2 - Given the player is standing in a playable location, when A or Left Arrow is held, the player moves left at 4 Unity units per second.
3. MOV-3 - Given the player is moving, when all horizontal keys are released, horizontal velocity becomes zero while vertical physics remains unchanged.
4. MOV-4 - Given both left and right inputs are held, when physics updates, the player remains horizontally still.
5. MOV-5 - Given the player reaches a wall or the ground, when movement continues toward it, the collider prevents the player from passing through it.
6. MOV-6 - Given the player is in Play Mode, when Space or Up Arrow is pressed, the player does not jump and no jump action occurs.
7. MOV-7 - Given movement has been exercised in Play Mode, when the Console is checked, it contains no new errors or warnings from movement.

## Edge cases

- Mixed opposing bindings such as A plus Right Arrow also cancel.
- Disabling the movement component stops horizontal motion safely.
- Movement does not remove gravity or overwrite vertical velocity.

## Examples

- Holding D on open ground produces a horizontal Rigidbody2D velocity of positive 4.
- Holding A and D together produces a horizontal velocity of zero.

## Out of scope

- Jumping, climbing, sprinting, crouching, slopes, animation, controller input, and touch input.
