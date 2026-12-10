using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class UnstoppableChaser : MonoBehaviour
{
    private enum MonsterState { Falling, LandingPause, Chasing }
    private MonsterState currentState = MonsterState.Falling;

    [Header("Movement Settings")]
    [SerializeField] private float fallSpeed = 25f;
    [SerializeField] private float chaseSpeed = 5f;
    [SerializeField] private float landingPauseDuration = 0.6f;

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.25f;
    [SerializeField] private Transform feetPosition;

    [Header("Platform Destruction")]
    [SerializeField] private Tilemap breakableTilemap;
    [SerializeField] private GameObject tileDebrisPrefab;

    private Rigidbody2D rb;
    private Collider2D monsterCollider;
    private float pauseTimer;
    private bool hasDoneInitialLanding = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        monsterCollider = GetComponent<Collider2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        monsterCollider.isTrigger = true;
    }

    private void FixedUpdate()
    {
        switch (currentState)
        {
            case MonsterState.Falling:
                DestroyOverlappingTiles();
                HandleFalling();
                break;

            case MonsterState.LandingPause:
                pauseTimer -= Time.fixedDeltaTime;
                if (pauseTimer <= 0f)
                {
                    currentState = MonsterState.Chasing;
                }
                break;

            case MonsterState.Chasing:
                DestroyOverlappingTiles();
                HandleChasing();
                break;
        }
    }

    private void HandleFalling()
    {
        Vector2 nextPos = rb.position + Vector2.down * fallSpeed * Time.fixedDeltaTime;
        rb.MovePosition(nextPos);

        if (IsOnSolidGround(out RaycastHit2D hit))
        {
            // Snap cleanly to the solid ground surface
            float offset = transform.position.y - feetPosition.position.y;
            rb.position = new Vector2(rb.position.x, hit.point.y + offset);

            if (!hasDoneInitialLanding)
            {
                hasDoneInitialLanding = true;
                pauseTimer = landingPauseDuration;
                currentState = MonsterState.LandingPause;
                // TODO: Trigger Cinemachine screen shake & landing roar audio here
            }
            else
            {
                // Keep chasing immediately after dropping off a ledge mid-chase
                currentState = MonsterState.Chasing;
            }
        }
    }

    private void HandleChasing()
    {
        // If there is no solid ground beneath the monster, start falling again
        if (!IsOnSolidGround(out _))
        {
            currentState = MonsterState.Falling;
            return;
        }

        // Moves steadily to the right, ignoring all walls and breakable platforms
        Vector2 nextPos = rb.position + Vector2.right * chaseSpeed * Time.fixedDeltaTime;
        rb.MovePosition(nextPos);
    }

    private bool IsOnSolidGround(out RaycastHit2D solidHit)
    {
        // BoxCast across the monster's width at its feet so it only falls when the whole body clears a ledge
        Vector2 boxSize = new Vector2(monsterCollider.bounds.size.x * 0.8f, 0.1f);
        RaycastHit2D[] hits = Physics2D.BoxCastAll(feetPosition.position, boxSize, 0f, Vector2.down, groundCheckDistance, groundLayer);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null || hit.collider == monsterCollider) continue;

            // Ignore breakable tiles so the monster smashes straight through breakable floors
            if (breakableTilemap != null && hit.collider.gameObject == breakableTilemap.gameObject)
            {
                continue;
            }

            solidHit = hit;
            return true;
        }

        solidHit = default;
        return false;
    }

    private void DestroyOverlappingTiles()
    {
        if (breakableTilemap == null) return;

        // Expand bounds slightly downward so the monster breaks breakable floor tiles right under its feet
        Bounds bounds = monsterCollider.bounds;
        bounds.Expand(new Vector3(0.1f, 0.2f, 0f));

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
            Debug.Log("Player caught by the monster!");
        }
    }
}
