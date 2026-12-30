using UnityEngine;

public class PlayerAnimationScript : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float speed = Mathf.Abs(rb.linearVelocity.x);

        bool isJumping = Mathf.Abs(rb.linearVelocity.y) > 0.1f;

        animator.SetFloat("Speed", speed);
        animator.SetBool("IsJumping", isJumping);
    }
}