using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float holdTime = 0.15f;

    Rigidbody2D rb;
    Animator animator;

    Vector2 facingDirection = Vector2.down;
    Vector2 moveDirection = Vector2.zero;

    float pressTime;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        animator.Play("MeIdle");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            HandleDirection(Vector2.up);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            HandleDirection(Vector2.down);
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            HandleDirection(Vector2.left);
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            HandleDirection(Vector2.right);
        }

        if (Input.GetKeyUp(KeyCode.W) ||
            Input.GetKeyUp(KeyCode.S) ||
            Input.GetKeyUp(KeyCode.A) ||
            Input.GetKeyUp(KeyCode.D))
        {
            StopMoving();
        }
    }

    void FixedUpdate()
    {
        bool holding =
            Input.GetKey(KeyCode.W) ||
            Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.D);

        if (holding && Time.time - pressTime > holdTime)
        {
            rb.velocity = moveDirection * moveSpeed;
        }
        else
        {
            rb.velocity = Vector2.zero;
        }
    }

    void HandleDirection(Vector2 dir)
    {
        if (facingDirection != dir)
        {
            facingDirection = dir;
            PlayIdle(dir);
            moveDirection = Vector2.zero;
            return;
        }

        moveDirection = dir;
        pressTime = Time.time;
        PlayWalk(dir);
    }

    void StopMoving()
    {
        rb.velocity = Vector2.zero;
        PlayIdle(facingDirection);
    }

    void PlayIdle(Vector2 dir)
    {
        if (dir == Vector2.up)
            animator.Play("UpIdle");

        if (dir == Vector2.down)
            animator.Play("MeIdle");

        if (dir == Vector2.left)
            animator.Play("LeftIdle");

        if (dir == Vector2.right)
            animator.Play("RightIdle");
    }

    void PlayWalk(Vector2 dir)
    {
        if (dir == Vector2.up)
            animator.Play("MeUp");

        if (dir == Vector2.down)
            animator.Play("MeDown");

        if (dir == Vector2.left)
            animator.Play("MeLeft");

        if (dir == Vector2.right)
            animator.Play("MeRight");
    }
}
