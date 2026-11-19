using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class HorizontalMovement : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 4f;
    private Rigidbody2D body;
    private InputAction left;
    private InputAction right;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        left = new InputAction("Left", InputActionType.Button);
        left.AddBinding("<Keyboard>/a");
        left.AddBinding("<Keyboard>/leftArrow");
        right = new InputAction("Right", InputActionType.Button);
        right.AddBinding("<Keyboard>/d");
        right.AddBinding("<Keyboard>/rightArrow");
    }

    private void OnEnable() { left.Enable(); right.Enable(); }

    private void FixedUpdate()
    {
        float direction = (right.IsPressed() ? 1f : 0f) - (left.IsPressed() ? 1f : 0f);
        body.linearVelocity = new Vector2(direction * speed, body.linearVelocity.y);
    }

    private void OnDisable()
    {
        left.Disable();
        right.Disable();
        body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
    }

    private void OnDestroy() { left.Dispose(); right.Dispose(); }
}
