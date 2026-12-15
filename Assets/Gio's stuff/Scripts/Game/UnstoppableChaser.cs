using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class UnstoppableChaser : MonoBehaviour
{
    private enum MonsterState { Falling, LandingPause, Chasing }
    private MonsterState currentState = MonsterState.Falling;

    [Header("Target & Breadcrumb Trail")]
    [SerializeField] private Transform playerTarget;
    [SerializeField] private PlayerBreadcrumbTrail playerTrail;
    [SerializeField] private float waypointReachRadius = 1.1f;
  
    [Header("Anti-Cheese & Smart Shortcuts")]
    [SerializeField] private float catchUpSpeed = 13f;
    [SerializeField] private float catchUpDistance = 12f;

    [Header("Movement & Jump Settings")]
    [SerializeField] private float initialDropSpeed = 25f;
    [SerializeField] private float chaseSpeed = 8.5f;
    [SerializeField] private float jumpForce = 16f;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(12f, 16f);
    [SerializeField] private float landingPauseDuration = 2f;
    [SerializeField] private float jumpCooldown = 0.35f;

    [Header("Environment Checks")]
    [SerializeField] private LayerMask solidGroundLayer; // ONLY "Ground"
    [SerializeField] private Transform feetPosition;
    [SerializeField] private float groundCheckRadius = 0.25f;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private float wallCheckRadius = 0.35f;

    [Header("Platform Destruction")]
    [SerializeField] private Tilemap breakableTilemap;
    [SerializeField] private GameObject tileDebrisPrefab;

    [Header("Jumpyscary")]
    [SerializeField] private MonsterJumpscareController jumpscareController;

    private Rigidbody2D rb;
    private BoxCollider2D bodyCollider;
    private Animator anim;

    private float pauseTimer;
    private float jumpTimer;
    private float wallJumpLockTimer;
    private bool isFacingRight = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<BoxCollider2D>();
        anim = GetComponentInChildren<Animator>();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.freezeRotation = true;
    }

    private void Start()
    {
        if (playerTarget == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTarget = playerObj.transform;
                if (playerTrail == null) playerTrail = playerObj.GetComponent<PlayerBreadcrumbTrail>();
            }
        }
    }

    private void Update()
    {
        if (jumpTimer > 0f) jumpTimer -= Time.deltaTime;
        if (wallJumpLockTimer > 0f) wallJumpLockTimer -= Time.deltaTime;

        UpdateAnimations();
    }

    private void FixedUpdate()
    {
        DestroyOverlappingTiles();

        switch (currentState)
        {
            case MonsterState.Falling:
                rb.linearVelocity = new Vector2(0f, -initialDropSpeed);
                if (IsGrounded())
                {
                    rb.linearVelocity = Vector2.zero;
                    pauseTimer = landingPauseDuration;
                    currentState = MonsterState.LandingPause;
                }
                break;

            case MonsterState.LandingPause:
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                pauseTimer -= Time.fixedDeltaTime;
                if (pauseTimer <= 0f)
                {
                    if (playerTrail != null) playerTrail.pathQueue.Clear();
                    currentState = MonsterState.Chasing;
                }
                break;

            case MonsterState.Chasing:
                FollowPlayerTrail();
                break;
        }
    }

    private float waypointStuckTimer;

    private void FollowPlayerTrail()
    {
        if (playerTarget == null) return;

        Vector2 targetPos = playerTarget.position;
        bool targetRequiresJump = false;

        if (playerTrail != null && playerTrail.pathQueue.Count > 0)
        {
            // 1. Line-of-Sight Shortcut: ONLY clear breadcrumbs if the monster sees the player
            // AND the player is on the same floor height (not above a ceiling/platform!)
            bool sameFloorHeight = Mathf.Abs(playerTarget.position.y - transform.position.y) < 1.5f;
            if (sameFloorHeight && !Physics2D.Linecast(bodyCollider.bounds.center, playerTarget.position, solidGroundLayer))
            {
                playerTrail.pathQueue.Clear();
                waypointStuckTimer = 0f;
            }

            else
            {
                // Pop breadcrumbs once reached
                while (playerTrail.pathQueue.Count > 0 &&
                       Vector2.Distance(transform.position, playerTrail.pathQueue.Peek().position) <= waypointReachRadius)
                {
                    playerTrail.pathQueue.Dequeue();
                    waypointStuckTimer = 0f;
                }

                // Fast-skip any waypoint if snagged for more than 0.5 seconds
                if (playerTrail.pathQueue.Count > 0)
                {
                    waypointStuckTimer += Time.fixedDeltaTime;
                    if (waypointStuckTimer > 0.5f)
                    {
                        playerTrail.pathQueue.Dequeue();
                        waypointStuckTimer = 0f;
                    }
                }

                if (playerTrail.pathQueue.Count > 0)
                {
                    var nextCrumb = playerTrail.pathQueue.Peek();
                    targetPos = nextCrumb.position;
                    targetRequiresJump = nextCrumb.isAirborne;
                }
            }
        }

        // 2. Rubber-banding speed: sprint faster if player gets far ahead so it can't be left behind
        float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);
        float currentMoveSpeed = distanceToPlayer > catchUpDistance ? catchUpSpeed : chaseSpeed;

        float deltaX = targetPos.x - transform.position.x;
        float deltaY = targetPos.y - transform.position.y;
        float moveDir = Mathf.Abs(deltaX) > 0.15f ? Mathf.Sign(deltaX) : 0f;

        // 3. Horizontal movement
        if (wallJumpLockTimer <= 0f)
        {
            rb.linearVelocity = new Vector2(moveDir * currentMoveSpeed, rb.linearVelocity.y);
            if (moveDir != 0f) FlipToward(moveDir);
        }

        bool grounded = IsGrounded();
        bool touchingWall = IsTouchingWall();

        // 4. Wall Jump inside shafts
        if (!grounded && touchingWall && deltaY > 0.3f && jumpTimer <= 0f)
        {
            float kickDirection = isFacingRight ? -1f : 1f;
            rb.linearVelocity = new Vector2(kickDirection * wallJumpForce.x, wallJumpForce.y);
            FlipToward(kickDirection);

            wallJumpLockTimer = 0.15f;
            jumpTimer = jumpCooldown;
            return;
        }

        // 5. Ground Jump
        if (grounded && jumpTimer <= 0f)
        {
            if (deltaY > 0.9f || (targetRequiresJump && deltaY > 0.4f) || touchingWall)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpTimer = jumpCooldown;
            }
        }
    }

    private void FlipToward(float dir)
    {
        if ((isFacingRight && dir < 0f) || (!isFacingRight && dir > 0f))
        {
            isFacingRight = !isFacingRight;
            Vector3 scale = transform.localScale;
            scale.x *= -1f;
            transform.localScale = scale;
        }
    }

    private bool IsGrounded()
    {
        if (feetPosition == null) return false;
        return Physics2D.OverlapCircle(feetPosition.position, groundCheckRadius, solidGroundLayer);
    }

    private bool IsTouchingWall()
    {
        float direction = isFacingRight ? 1f : -1f;
        Vector2 boxSize = new Vector2(bodyCollider.bounds.size.x * 0.8f, bodyCollider.bounds.size.y * 0.85f);
        RaycastHit2D hit = Physics2D.BoxCast(
            bodyCollider.bounds.center,
            boxSize,
            0f,
            Vector2.right * direction,
            0.2f,
            solidGroundLayer
        );
        return hit.collider != null;
    }


    private void UpdateAnimations()
    {
        if (anim == null) return;

        bool grounded = currentState == MonsterState.LandingPause || (currentState == MonsterState.Chasing && IsGrounded());
        float speed = currentState == MonsterState.Chasing ? Mathf.Abs(rb.linearVelocity.x) : 0f;

        anim.SetBool("IsGrounded", grounded);
        anim.SetFloat("Speed", speed);
    }

    private void DestroyOverlappingTiles()
    {
        if (breakableTilemap == null) return;

        Bounds bounds = bodyCollider.bounds;
        bounds.Expand(new Vector3(0.2f, 0.2f, 0f));

        Vector3Int minCell = breakableTilemap.WorldToCell(bounds.min);
        Vector3Int maxCell = breakableTilemap.WorldToCell(bounds.max);

        for (int x = minCell.x; x <= maxCell.x; x++)
        {
            for (int y = minCell.y; y <= maxCell.y; y++)
            {
                Vector3Int cellPos = new Vector3Int(x, y, minCell.z);
                if (breakableTilemap.HasTile(cellPos))
                {
                    Vector3 worldPos = breakableTilemap.GetCellCenterWorld(cellPos);
                    if (tileDebrisPrefab != null)
                    {
                        Instantiate(tileDebrisPrefab, worldPos, Quaternion.identity);
                    }
                    breakableTilemap.SetTile(cellPos, null);
                }
            }
        }
    }
    private void OnDrawGizmos()
    {
        if (feetPosition != null)
        {
            Gizmos.color = Application.isPlaying && IsGrounded() ? Color.green : Color.red;
            Gizmos.DrawWireSphere(feetPosition.position, groundCheckRadius);
        }

        if (Application.isPlaying && playerTrail != null && playerTrail.pathQueue.Count > 0)
        {
            Gizmos.color = Color.yellow;
            Vector2 currentTarget = playerTrail.pathQueue.Peek().position;
            Gizmos.DrawLine(transform.position, currentTarget);
            Gizmos.DrawWireSphere(currentTarget, waypointReachRadius);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (jumpscareController != null)
            {
                jumpscareController.TriggerMonsterJumpscare();
            }
        }
    }
}
