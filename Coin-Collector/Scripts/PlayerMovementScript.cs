
using UnityEngine;

public class PlayerMovementScript : MonoBehaviour
{
    public float moveSpeed = 5f;

    [Header("Jump Settings")]
    public float jumpForce = 8f;
    public float jumpHoldForce = 30f;
    public float maxJumpHoldTime = 0.4f;

    private Rigidbody2D rigidbody;
    private SpriteRenderer spriteRenderer;

    private float horizontal;
    private bool isGrounded;

    private bool jumpPressed;
    private bool jumpHeld;
    private bool jumpReleased;
    private bool isJumping;

    private float jumpHoldTimer;

    // Mobile movement
    private bool mobileLeft;
    private bool mobileRight;
    private bool mobileJumpHeld;

    [Header("Wall Climbing")]
    public float climbSpeed = 4f;
    public Transform wallCheck;
    public LayerMask wallLayer;

    private bool isTouchingWall;
    private bool isWallGrabbing;
    private float originalGravity;

    private float verticalInput;

    // Mobile climbing
    private bool mobileClimbUp;
    private bool mobileClimbDown;

    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        originalGravity = rigidbody.gravityScale;
    }

    void Update()
    {
        // Keyboard + Mobile movement
        horizontal = Input.GetAxisRaw("Horizontal");

        if (mobileLeft)
            horizontal = -1f;

        if (mobileRight)
            horizontal = 1f;

        // Keyboard jump
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            StartJump();
        }

        jumpHeld = Input.GetKey(KeyCode.Space) || mobileJumpHeld;

        if (Input.GetKeyUp(KeyCode.Space))
        {
            jumpReleased = true;
        }

        // Character direction
        if (horizontal > 0.01f)
            spriteRenderer.flipX = false;
        else if (horizontal < -0.01f)
            spriteRenderer.flipX = true;

        // Vertical input
        verticalInput = Input.GetAxisRaw("Vertical");

        if (mobileClimbUp)
            verticalInput = 1f;

        if (mobileClimbDown)
            verticalInput = -1f;

        // Detect wall
        if (wallCheck != null)
        {
            isTouchingWall = Physics2D.OverlapCircle(
                wallCheck.position,
                0.2f,
                wallLayer
            );
        }
        else
        {
            isTouchingWall = false;
        }

        // Grab wall while airborne
        isWallGrabbing = isTouchingWall && !isGrounded;
    }

    void FixedUpdate()
    {
        // WALL GRABBING AND CLIMBING
        if (isWallGrabbing)
        {
            rigidbody.gravityScale = 0f;

            rigidbody.linearVelocity = new Vector2(
                horizontal * moveSpeed,
                verticalInput * climbSpeed
            );

            return;
        }

        // Normal gravity
        rigidbody.gravityScale = originalGravity;

        // Normal movement
        rigidbody.linearVelocity = new Vector2(
            horizontal * moveSpeed,
            rigidbody.linearVelocity.y
        );

        // Jump
        if (jumpPressed)
        {
            rigidbody.linearVelocity = new Vector2(
                rigidbody.linearVelocity.x,
                jumpForce
            );

            jumpPressed = false;
        }

        // Extra upward movement while holding jump
        if (isJumping && jumpHeld &&
            jumpHoldTimer < maxJumpHoldTime &&
            rigidbody.linearVelocity.y > 0)
        {
            rigidbody.linearVelocity += Vector2.up *
                jumpHoldForce * Time.fixedDeltaTime;

            jumpHoldTimer += Time.fixedDeltaTime;
        }

        // Stop upward movement when jump is released
        if (jumpReleased)
        {
            if (rigidbody.linearVelocity.y > 0)
            {
                rigidbody.linearVelocity = new Vector2(
                    rigidbody.linearVelocity.x,
                    0f
                );
            }

            isJumping = false;
            jumpReleased = false;
        }
    }

    // Common jump function
    void StartJump()
    {
        jumpPressed = true;
        isGrounded = false;
        isJumping = true;
        jumpHoldTimer = 0f;
    }

    // Mobile left
    public void MoveLeftDown()
    {
        mobileLeft = true;
    }

    public void MoveLeftUp()
    {
        mobileLeft = false;
    }

    // Mobile right
    public void MoveRightDown()
    {
        mobileRight = true;
    }

    public void MoveRightUp()
    {
        mobileRight = false;
    }

    // Mobile jump
    public void MobileJumpDown()
    {
        if (isGrounded)
            StartJump();

        mobileJumpHeld = true;
    }

    public void MobileJumpUp()
    {
        mobileJumpHeld = false;
        jumpReleased = true;
    }

    // Mobile climb up
    public void ClimbUpDown()
    {
        mobileClimbUp = true;
    }

    public void ClimbUpUp()
    {
        mobileClimbUp = false;
    }

    // Mobile climb down
    public void ClimbDownDown()
    {
        mobileClimbDown = true;
    }

    public void ClimbDownUp()
    {
        mobileClimbDown = false;
    }

    // Ground detection
    void OnCollisionEnter2D(Collision2D collision)
    {
        CheckGround(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        CheckGround(collision);
    }

    void CheckGround(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }
}
