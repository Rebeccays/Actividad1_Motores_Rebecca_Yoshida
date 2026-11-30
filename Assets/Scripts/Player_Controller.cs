using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;

    public InputActionReference moveAction;
    public InputActionReference jumpAction;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        moveAction.action.Enable();
        jumpAction.action.Enable();
    }

    void Update()
    {
        float move = moveAction.action.ReadValue<Vector2>().x;

        rb.linearVelocity = new Vector3(
            move * speed,
            rb.linearVelocity.y,
            0
        );

        if (jumpAction.action.WasPressedThisFrame())
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                jumpForce,
                0
            );
        }
    }
}