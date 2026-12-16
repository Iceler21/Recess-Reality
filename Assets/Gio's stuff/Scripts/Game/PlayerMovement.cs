using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Auto-Sprint Settings")]
    [SerializeField] private float sprintSpeed = 11f;
    [SerializeField] private float airAcceleration = 65f;
    [SerializeField] private float airDeceleration = 45f;

    [Header("Jump & Wall Jump Settings")]
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private float wallSlideSpeed = 3f;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(12f, 15f);
    [SerializeField] private float wallJumpLockDuration = 0.08f;
    [SerializeField] private float wallCoyoteTime = 0.12f;

    [Header("Environment Checks")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private float wallCheckRadius = 0.3f;
    [SerializeField] private LayerMask groundLayer;

    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private Animator anim;

    private Vector2 moveInput;
    private bool isFacingRight = true;
    private bool isWallSliding;
    private float wallJumpLockTimer;
    private float wallCoyoteTimer;
    private float lastWallDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (wallJumpLockTimer > 0f)
        {
            wallJumpLockTimer -= Time.deltaTime;
        }
        else
        {
            FlipSprite();
        }

        HandleWallSlideState();
        UpdateAnimations();
    }

    private void FixedUpdate()
    {
        bool grounded = IsGrounded();

        if (wallJumpLockTimer > 0f)
        {
            if (isWallSliding)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -wallSlideSpeed));
            }
            return;
        }

        if (grounded)
        {
            rb.linearVelocity = new Vector2(moveInput.x * sprintSpeed, rb.linearVelocity.y);
        }
        else
        {
            float targetSpeed = moveInput.x * sprintSpeed;
            float accel = Mathf.Abs(moveInput.x) > 0.01f ? airAcceleration : airDeceleration;
            float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, accel * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
        }

        if (isWallSliding)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -wallSlideSpeed));
        }
    }

    // Linked to the "Move" action in Player Input
    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    // Linked to the "Jump" action in Player Input
    public void Jump(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        // 1. Wall jump
        if ((IsTouchingWall() || wallCoyoteTimer > 0f) && !IsGrounded())
        {
            float wallDir = IsTouchingWall() ? (isFacingRight ? 1f : -1f) : lastWallDirection;
            float jumpDirection = -wallDir;

            rb.linearVelocity = new Vector2(jumpDirection * wallJumpForce.x, wallJumpForce.y);
            wallJumpLockTimer = wallJumpLockDuration;
            wallCoyoteTimer = 0f;
            isWallSliding = false;

            if ((isFacingRight && jumpDirection < 0f) || (!isFacingRight && jumpDirection > 0f))
            {
                ApplyFlip(!isFacingRight);
            }
        }
        // 2. Ground jump (fixed height every press)
        else if (IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void HandleWallSlideState()
    {
        bool touchingWall = IsTouchingWall();
        bool grounded = IsGrounded();

        if (touchingWall && !grounded)
        {
            wallCoyoteTimer = wallCoyoteTime;
            lastWallDirection = isFacingRight ? 1f : -1f;
        }
        else
        {
            wallCoyoteTimer -= Time.deltaTime;
        }

        bool pushingTowardWall = (isFacingRight && moveInput.x > 0.1f) || (!isFacingRight && moveInput.x < -0.1f);
        isWallSliding = touchingWall && !grounded && pushingTowardWall && rb.linearVelocity.y < 0f;
    }

    private void UpdateAnimations()
    {
        if (anim == null) return;

        anim.SetFloat("Speed", Mathf.Abs(moveInput.x));
        anim.SetFloat("VerticalVelocity", rb.linearVelocity.y);
        anim.SetBool("IsGrounded", IsGrounded());
        anim.SetBool("IsWallSliding", isWallSliding);
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private bool IsTouchingWall()
    {
        if (wallCheck == null) return false;
        return Physics2D.OverlapCircle(wallCheck.position, wallCheckRadius, groundLayer);
    }

    private void FlipSprite()
    {
        if ((isFacingRight && moveInput.x < -0.1f) || (!isFacingRight && moveInput.x > 0.1f))
        {
            ApplyFlip(!isFacingRight);
        }
    }

    private void ApplyFlip(bool faceRight)
    {
        isFacingRight = faceRight;
        sr.flipX = !isFacingRight;

        if (wallCheck != null)
        {
            Vector3 wallPos = wallCheck.localPosition;
            wallPos.x = Mathf.Abs(wallPos.x) * (isFacingRight ? 1f : -1f);
            wallCheck.localPosition = wallPos;
        }
    }
}
