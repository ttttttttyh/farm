using UnityEngine;

// Ensures this object has a Rigidbody2D component
[RequireComponent(typeof(Rigidbody2D))]
public class MeController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;      // Speed of movement

    private Rigidbody2D rb;           // Reference to the physics body
    private Vector2 movement;         // Stores input direction (X, Y)
    private Animator animator;        // Reference to the animation controller

    void Start()
    {
        // Get the Rigidbody2D component attached to this object
        rb = GetComponent<Rigidbody2D>();

        // Get the Animator component (if exists)
        animator = GetComponent<Animator>();

        // Prevent the character from rotating (rolling)
        rb.freezeRotation = true;

        // Disable gravity for pure 2D planar movement
        rb.gravityScale = 0;
    }

    void Update()
    {
        // 1. Get Input (WASD or Arrow Keys)
        // GetAxisRaw returns -1, 0, or 1 instantly (no smoothing)
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");

        // Normalize vector so diagonal movement isn't faster
        movement = new Vector2(inputX, inputY).normalized;

        // 2. Handle Sprite Flipping (Left/Right)
        // Only flip based on horizontal input
        if (inputX > 0)
        {
            // Face Right: Set X scale to positive
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (inputX < 0)
        {
            // Face Left: Set X scale to negative
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }

        // 3. Update Animation Parameters
        if (animator != null)
        {
            // Check if the character is moving (magnitude > 0.1)
            bool isMoving = movement.magnitude > 0.1f;

            // Send "IsMoving" signal to Animator
            animator.SetBool("IsMoving", isMoving);

            // Optional: Send exact direction for Blend Trees (Up/Down/Left/Right)
            // Uncomment below if you use a 2D Blend Tree in Animator
            // animator.SetFloat("Horizontal", inputX);
            // animator.SetFloat("Vertical", inputY);
        }
    }

    void FixedUpdate()
    {
        // 4. Apply Movement in Physics Step
        // Directly set velocity. Y-axis won't drop because gravityScale is 0.
        rb.velocity = movement * moveSpeed;
    }
}
