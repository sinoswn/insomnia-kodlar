// === DOUBLE JUMP SİSTEMİ ===

using UnityEngine;
using UnityEngine.InputSystem;

public class DoubleJump : MonoBehaviour
{
    public float jumpForce = 10f;

    private Rigidbody2D rb;
    private bool canDoubleJump;

    public Transform groundCheck;
    public LayerMask groundLayer;
    public float radius = 0.2f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, radius, groundLayer);

        if (isGrounded) canDoubleJump = true;

        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
            else if (canDoubleJump)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                canDoubleJump = false;
            }
        }
    }
}