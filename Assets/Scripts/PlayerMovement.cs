using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    public void stopMovement()
    {
        movement = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
        animator.SetBool("IsMoving", false);
    }
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        movement = movement.normalized;

        // jeśli się rusza
        if (movement != Vector2.zero)
        {
            animator.SetFloat("MoveX", movement.x);
            animator.SetFloat("MoveY", movement.y);

            // zapisz ostatni kierunek
            animator.SetFloat("LastMoveX", movement.x);
            animator.SetFloat("LastMoveY", movement.y);
        }

        animator.SetBool("IsMoving", movement != Vector2.zero);
    }
    public void teleport()
    {
        rb.position += new Vector2(0f, -34f);
    }
    void FixedUpdate()
    {
        rb.linearVelocity = movement * speed;

        if (movement == Vector2.zero)
            rb.linearVelocity = Vector2.zero;
    }
}