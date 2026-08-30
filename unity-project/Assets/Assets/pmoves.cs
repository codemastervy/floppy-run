using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pmoves : MonoBehaviour
{
    public float speed;
    public float jumpForce;
    public float glideForce;
    public float maxGlideSpeed;
    public float gravity;
    public LayerMask groundMask;
    public Transform ground;

    private Rigidbody2D rb;
    private bool isGrounded;
    private bool isGliding;
    private bool isAutoMoving;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        isGrounded = false;
        isGliding = false;
        isAutoMoving = false;
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(ground.position, 0.1f, groundMask);

        if (isAutoMoving)
        {
            rb.velocity = new Vector2(speed, rb.velocity.y);
        }

        // Apply gravity
        rb.AddForce(new Vector2(0f, -gravity)); // Adjusted gravity direction

        // Limit the player's fall speed
        if (rb.velocity.y < -maxGlideSpeed)
        {
            rb.velocity = new Vector2(rb.velocity.x, -maxGlideSpeed);
        }

        // Glide if the player is in the air and gliding is enabled
        if (!isGrounded && isGliding)
        {
            rb.AddForce(new Vector2(0f, glideForce));
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && (isGrounded || isGliding))
        {
            if (!isAutoMoving)
            {
                isAutoMoving = true;
            }

            if (isGrounded)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            }
            else if (isGliding)
            {
                isGliding = false;
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            }
        }

        // Toggle glide state based on input
        if (Input.GetKeyDown(KeyCode.G) && !isGrounded) // Press "G" to toggle glide
        {
            isGliding = !isGliding;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (ground == null) return;

        Gizmos.DrawWireSphere(ground.position, 0.1f);
    }
}
