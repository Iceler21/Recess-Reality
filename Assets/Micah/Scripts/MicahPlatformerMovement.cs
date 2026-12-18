using UnityEngine;
using UnityEngine.InputSystem;

public class MicahPlatformerMovement : MonoBehaviour                  
{
    private bool isJumping;
    private int jumpsRemaining;
    private Animator animator;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float moveSpeed;
    public float jumpHeight;

    private Rigidbody2D rb2d;

    private float _movement;
    private ContactFilter2D groundFilter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        animator = GetComponent<Animator>();
        rb2d = GetComponent<Rigidbody2D>();
        groundFilter.SetLayerMask(groundLayer);
        groundFilter.useTriggers = false;
    }

    // Update is called once per frame
    void Update()
    {
        rb2d.linearVelocityX = _movement;
        Collider2D[] hits = new Collider2D[1];
        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundFilter, hits) > 0;

        animator.SetBool("IsWalking", Mathf.Abs(rb2d.linearVelocityX) > 0.1f && isGrounded);
        if (isGrounded && rb2d.linearVelocityY <= 0.1f)
        {
            isJumping = false;
            jumpsRemaining = 2;
        }

        animator.SetBool("IsJumping", isJumping);
    }

    public void Move(InputAction.CallbackContext ctx)
    {
        _movement = ctx.ReadValue<Vector2>().x * moveSpeed;
    }

    public void Jump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && jumpsRemaining > 0)
        {
            rb2d.linearVelocityY = jumpHeight;
            isJumping = true;
            jumpsRemaining--;
        }
    }
}