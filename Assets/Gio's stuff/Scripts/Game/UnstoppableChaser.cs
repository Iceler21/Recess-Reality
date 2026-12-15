using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class UnstoppableChaser : MonoBehaviour
{
    private enum MonsterState { Waiting, Falling, LandingPause, Chasing }
    private MonsterState currentState = MonsterState.Waiting;

    [Header("Activation & Target")]
    [SerializeField] private Transform playerTarget;
    [SerializeField] private PlayerBreadcrumbTrail playerTrail;
    [SerializeField] private float detectionRange = 14f;
    [SerializeField] private float waypointReachRadius = 1.5f;

    [Header("Movement & Jump Settings")]
    [SerializeField] private float initialDropSpeed = 25f;
    [SerializeField] private float chaseSpeed = 8.5f;
    [SerializeField] private float jumpForce = 16f;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(12f, 16f);
    [SerializeField] private float landingPauseDuration = 2f;
    [SerializeField] private float jumpCooldown = 0.3f;

    [Header("Anti-Cheese & Smart Shortcuts")]
    [SerializeField] private float catchUpSpeed = 13f;
    [SerializeField] private float catchUpDistance = 12f;

    [Header("Stampede Crowd Behavior")]
    [SerializeField] private LayerMask monsterLayer; // Set to "Monster" in Inspector
    [SerializeField] private float crowdCheckRadius = 1.8f;
    [SerializeField] private float stampedeHopForce = 12f;
    [SerializeField] private float stampedeCooldown = 0.8f;

    [Header("Environment Checks")]
    [SerializeField] private LayerMask solidGroundLayer; // ONLY "Ground" (not Breakable)
    [SerializeField] private Transform feetPosition;
    [SerializeField] private float groundCheckRadius = 0.15f;

    [Header("Platform Destruction & Jumpscare")]
    [SerializeField] private Tilemap breakableTilemap;
    [SerializeField] private GameObject tileDebrisPrefab;
    [SerializeField] private MonsterJumpscareController jumpscareController;

    private Rigidbody2D rb;
    private BoxCollider2D bodyCollider;
    private Animator anim;

    private float pauseTimer;
    private float jumpTimer;
    private float wallJumpLockTimer;
    private float waypointStuckTimer;
    private float stampedeTimer;
    private float pocketEscapeDir = 0f;
    private bool isFacingRight = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<BoxCollider2D>();
        anim = GetComponentInChildren<Animator>();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.freezeRotation = true;

        // Slight individual variation so duplicates spread out naturally
        chaseSpeed *= Random.Range(0.88f, 1.15f);
        jumpForce *= Random.Range(0.92f, 1.1f);
        stampedeTimer = Random.Range(0f, 0.5f);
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
        switch (currentState)
        {
            case MonsterState.Waiting:
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                if (playerTarget != null && Vector2.Distance(transform.position, playerTarget.position) <= detectionRange)
                {
                    if (playerTrail != null) playerTrail.pathQueue.Clear();
                    currentState = MonsterState.Falling;
                }
                break;

            case MonsterState.Falling:
                DestroyOverlappingTiles();
                rb.linearVelocity = new Vector2(0f, -initialDropSpeed);
                if (IsGrounded())
                {
                    rb.linearVelocity = Vector2.zero;
                    pauseTimer = landingPauseDuration;
                    currentState = MonsterState.LandingPause;
                }
                break;

            case MonsterState.LandingPause:
                DestroyOverlappingTiles();
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                pauseTimer -= Time.fixedDeltaTime;
                if (pauseTimer <= 0f)
                {
                    if (playerTrail != null) playerTrail.pathQueue.Clear();
                    currentState = MonsterState.Chasing;
                }
                break;

            case MonsterState.Chasing:
                DestroyOverlappingTiles();
                FollowPlayerTrail();
                break;
        }
    }

    private void FollowPlayerTrail()
    {
        if (playerTarget == null) return;

        Vector2 targetPos = playerTarget.position;
        bool targetRequiresJump = false;

        if (playerTrail != null && playerTrail.pathQueue.Count > 0)
        {
            // 1. Line-of-Sight Shortcut: clear fake-out breadcrumbs if monster sees player on the same floor
            bool sameFloorHeight = Mathf.Abs(playerTarget.position.y - transform.position.y) < 1.5f;
            if (sameFloorHeight && !Physics2D.Linecast(bodyCollider.bounds.center, playerTarget.position, solidGroundLayer))
            {
                playerTrail.pathQueue.Clear();
                waypointStuckTimer = 0f;
            }
            else
            {
                while (playerTrail.pathQueue.Count > 0 &&
                       Vector2.Distance(transform.position, playerTrail.pathQueue.Peek().position) <= waypointReachRadius)
                {
                    playerTrail.pathQueue.Dequeue();
                    waypointStuckTimer = 0f;
                }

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

        // 2. Rubber-banding speed: sprint faster if player gets far ahead
        float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);
        float currentMoveSpeed = distanceToPlayer > catchUpDistance ? catchUpSpeed : chaseSpeed;

        float deltaX = targetPos.x - transform.position.x;
        float deltaY = targetPos.y - transform.position.y;
        float moveDir = Mathf.Abs(deltaX) > 0.15f ? Mathf.Sign(deltaX) : 0f;

        bool grounded = IsGrounded();
        bool touchingWall = IsTouchingWall();

        // 3. C-Pocket Escape Override: walk toward open doorway if trapped under a roof
        if (IsUnderRoof() && touchingWall)
        {
            pocketEscapeDir = FindOpenExitDirection();
        }
        else if (!IsUnderRoof())
        {
            pocketEscapeDir = 0f;
        }

        if (pocketEscapeDir != 0f)
        {
            moveDir = pocketEscapeDir;
        }

        // 4. Apply horizontal movement
        if (wallJumpLockTimer <= 0f)
        {
            rb.linearVelocity = new Vector2(moveDir * currentMoveSpeed, rb.linearVelocity.y);
            if (moveDir != 0f) FlipToward(moveDir);
        }

        // 5. Wall Jump inside shafts
        if (!grounded && touchingWall && deltaY > 0.3f && jumpTimer <= 0f)
        {
            float kickDirection = isFacingRight ? -1f : 1f;
            rb.linearVelocity = new Vector2(kickDirection * wallJumpForce.x, wallJumpForce.y);
            FlipToward(kickDirection);

            wallJumpLockTimer = 0.15f;
            jumpTimer = jumpCooldown;
            return;
        }

        // 6. Ground Jump (blocked if a solid ceiling is directly overhead)
        bool ceilingDirectlyAbove = Physics2D.BoxCast(
            bodyCollider.bounds.center,
            new Vector2(bodyCollider.bounds.size.x * 1.1f, 0.1f),
            0f,
            Vector2.up,
            2.5f,
            solidGroundLayer
        );

        if (grounded && jumpTimer <= 0f && !ceilingDirectlyAbove)
        {
            if (deltaY > 0.9f || (targetRequiresJump && deltaY > 0.4f) || touchingWall)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpTimer = jumpCooldown;
                return;
            }
        }

        // 7. Stampede Crowd Leapfrog when bunched up with other monsters
        HandleStampedeCrowd();
    }

    private void HandleStampedeCrowd()
    {
        if (stampedeTimer > 0f)
        {
            stampedeTimer -= Time.fixedDeltaTime;
            return;
        }

        if (!IsGrounded() || IsUnderRoof()) return;

        Collider2D[] nearbyMonsters = Physics2D.OverlapCircleAll(transform.position, crowdCheckRadius, monsterLayer);
        foreach (Collider2D otherMonster in nearbyMonsters)
        {
            if (otherMonster.gameObject == gameObject) continue;

            float forwardBoost = isFacingRight ? 1.25f : -1.25f;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x + forwardBoost, stampedeHopForce);
            stampedeTimer = stampedeCooldown + Random.Range(0f, 0.4f);
            break;
        }
    }

    private float FindOpenExitDirection()
    {
        float leftDist = 10f;
        float rightDist = 10f;

        RaycastHit2D hitLeft = Physics2D.Raycast(bodyCollider.bounds.center, Vector2.left, 10f, solidGroundLayer);
        if (hitLeft.collider != null) leftDist = hitLeft.distance;

        RaycastHit2D hitRight = Physics2D.Raycast(bodyCollider.bounds.center, Vector2.right, 10f, solidGroundLayer);
        if (hitRight.collider != null) rightDist = hitRight.distance;

        return rightDist >= leftDist ? 1f : -1f;
    }

    private bool IsUnderRoof()
    {
        RaycastHit2D hitUp = Physics2D.Raycast(bodyCollider.bounds.center, Vector2.up, 3f, solidGroundLayer);
        return hitUp.collider != null;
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

        bool grounded = currentState == MonsterState.Waiting ||
                        currentState == MonsterState.LandingPause ||
                        (currentState == MonsterState.Chasing && IsGrounded());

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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
