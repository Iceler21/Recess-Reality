using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Auto-Sprint Settings")]
    [SerializeField] private float sprintSpeed = 11f;

    [Header("Crouch & Slide Settings")]
    [SerializeField] private float crouchWalkSpeed = 4f;
    [SerializeField] private float slideBoostSpeed = 14f;
    [SerializeField] private float slideFriction = 18f;
    [SerializeField] private float minSlideSpeed = 8f;
    [SerializeField] private float crouchHeightMultiplier = 0.5f;

    [Header("Jump & Wall Jump Settings")]
    [SerializeField] private float jumpForce = 14f;
    [SerializeField] private float wallSlideSpeed = 3f;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(12f, 15f);
    [SerializeField] private float wallJumpLockDuration = 0.15f;

    [Header("Environment Checks")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private float wallCheckRadius = 0.2f;
    [SerializeField] private Transform ceilingCheck;
    [SerializeField] private float ceilingCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;

    private Vector2 moveInput;
    private bool isFacingRight = true;
    private bool isCrouching;
    private bool isSliding;
    private bool isWallSliding;
    private float wallJumpLockTimer;

    private Vector2 standingColliderSize;
    private Vector2 standingColliderOffset;
    private Vector2 crouchingColliderSize;
    private Vector2 crouchingColliderOffset;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();

        // Store standing and crouching collider dimensions
        standingColliderSize = boxCollider.size;
        standingColliderOffset = boxCollider.offset;

        crouchingColliderSize = new Vector2(standingColliderSize.x, standingColliderSize.y * crouchHeightMultiplier);
        float heightDifference = standingColliderSize.y - crouchingColliderSize.y;
        crouchingColliderOffset = new Vector2(standingColliderOffset.x, standingColliderOffset.y - (heightDifference * 0.5f));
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

        HandleCrouchState();
        HandleWallSlideState();
    }

    private void FixedUpdate()
    {
        if (wallJumpLockTimer > 0f) return;

        if (isSliding)
        {
            // Gradually slow down the slide using friction
            float newX = Mathf.MoveTowards(rb.linearVelocity.x, moveInput.x * crouchWalkSpeed, slideFriction * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);

            // End slide once slowed to crouch walk speed or if player leaves the ground
            if (Mathf.Abs(rb.linearVelocity.x) <= crouchWalkSpeed + 0.1f || !IsGrounded())
            {
                isSliding = false;
            }
        }
        else if (isCrouching)
        {
            rb.linearVelocity = new Vector2(moveInput.x * crouchWalkSpeed, rb.linearVelocity.y);
        }
        else
        {
            // Immediate auto-sprint when pressing left or right
            rb.linearVelocity = new Vector2(moveInput.x * sprintSpeed, rb.linearVelocity.y);
        }

        if (isWallSliding)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -wallSlideSpeed));
        }
    }

    // Linked to the "Move" action in Player Input (WASD / Left Stick / D-Pad)
    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    // Linked to the "Jump" action in Player Input
    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            // Add this temporarily inside Jump(InputAction.CallbackContext context) when context.performed is true:
            if (context.performed)
            {
                Debug.Log($"Jump Pressed | Grounded: {IsGrounded()} | TouchingWall: {IsTouchingWall()} | WallSliding: {isWallSliding}");

                // ... rest of your Jump code
            }
            // Ground jump (blocked if under a low ceiling)
            if (IsGrounded() && !HasCeilingAbove())
            {
                isSliding = false;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
            // Wall jump when touching a wall in mid-air
            else if (IsTouchingWall() && !IsGrounded())
            {
                float jumpDirection = isFacingRight ? -1f : 1f;
                rb.linearVelocity = new Vector2(jumpDirection * wallJumpForce.x, wallJumpForce.y);
                wallJumpLockTimer = wallJumpLockDuration;

                // Face away from the wall
                if ((isFacingRight && jumpDirection < 0f) || (!isFacingRight && jumpDirection > 0f))
                {
                    isFacingRight = !isFacingRight;
                    Vector3 localScale = transform.localScale;
                    localScale.x *= -1f;
                    transform.localScale = localScale;
                }
            }
        }

        // Variable jump height: cut upward velocity if button is released early
        if (context.canceled && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }
    }

    private void HandleCrouchState()
    {
        bool wantsToCrouch = moveInput.y < -0.5f && IsGrounded();

        if (wantsToCrouch && !isCrouching)
        {
            isCrouching = true;
            boxCollider.size = crouchingColliderSize;
            boxCollider.offset = crouchingColliderOffset;

            // Trigger a slide if crouching while sprinting fast
            if (Mathf.Abs(rb.linearVelocity.x) >= minSlideSpeed)
            {
                isSliding = true;
                float slideDir = Mathf.Sign(rb.linearVelocity.x);
                rb.linearVelocity = new Vector2(slideDir * slideBoostSpeed, rb.linearVelocity.y);
            }
        }
        else if (!wantsToCrouch && isCrouching)
        {
            // Only stand back up if there isn't a low ceiling blocking the player
            if (!HasCeilingAbove())
            {
                isCrouching = false;
                isSliding = false;
                boxCollider.size = standingColliderSize;
                boxCollider.offset = standingColliderOffset;
            }
        }
    }

    private void HandleWallSlideState()
    {
        bool pushingTowardWall = (isFacingRight && moveInput.x > 0.1f) || (!isFacingRight && moveInput.x < -0.1f);
        isWallSliding = IsTouchingWall() && !IsGrounded() && pushingTowardWall && rb.linearVelocity.y < 0f;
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

    private bool HasCeilingAbove()
    {
        if (ceilingCheck == null) return false;
        return Physics2D.OverlapCircle(ceilingCheck.position, ceilingCheckRadius, groundLayer);
    }

    private void FlipSprite()
    {
        if (isSliding) return; // Don't flip direction mid-slide

        if ((isFacingRight && moveInput.x < -0.1f) || (!isFacingRight && moveInput.x > 0.1f))
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }
}
