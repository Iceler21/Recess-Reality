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
    [SerializeField] private float groundCheckDistance = 0.5f;
    [SerializeField] private Transform feetPosition;

    [Header("Platform Destruction")]
    [SerializeField] private Tilemap breakableTilemap;
    [SerializeField] private GameObject tileDebrisPrefab;

    private Rigidbody2D rb;
    private Collider2D monsterCollider;
    private float pauseTimer;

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
                HandleFalling();
                DestroyOverlappingTiles();
                break;

            case MonsterState.LandingPause:
                pauseTimer -= Time.fixedDeltaTime;
                if (pauseTimer <= 0f)
                {
                    currentState = MonsterState.Chasing;
                }
                break;

            case MonsterState.Chasing:
                HandleChasing();
                DestroyOverlappingTiles();
                break;
        }
    }

    private void HandleFalling()
    {
        Vector2 nextPos = rb.position + Vector2.down * fallSpeed * Time.fixedDeltaTime;
        rb.MovePosition(nextPos);

        // Raycast down from the monster's feet to find the main ground
        RaycastHit2D hit = Physics2D.Raycast(feetPosition.position, Vector2.down, groundCheckDistance, groundLayer);
        if (hit.collider != null)
        {
            // Snap cleanly to the ground surface
            float offset = transform.position.y - feetPosition.position.y;
            rb.position = new Vector2(rb.position.x, hit.point.y + offset);

            pauseTimer = landingPauseDuration;
            currentState = MonsterState.LandingPause;
            // TODO: Trigger Cinemachine screen shake & landing roar audio here
        }
    }

    private void HandleChasing()
    {
        // Moves steadily to the right, ignoring all walls and platforms
        Vector2 nextPos = rb.position + Vector2.right * chaseSpeed * Time.fixedDeltaTime;
        rb.MovePosition(nextPos);
    }

    private void DestroyOverlappingTiles()
    {
        if (breakableTilemap == null) return;

        Bounds bounds = monsterCollider.bounds;
        Vector3Int minCell = breakableTilemap.WorldToCell(bounds.min);
        Vector3Int maxCell = breakableTilemap.WorldToCell(bounds.max);

        for (int x = minCell.x; x <= maxCell.x; x++)
        {
            for (int y = minCell.y; y <= maxCell.y; y++)
            {
                Vector3Int cellPos = new Vector3Int(x, y, minCell.z);
                if (breakableTilemap.HasTile(cellPos))
                {
                    // Spawn falling rubble at the center of the destroyed tile
                    Vector3 worldPos = breakableTilemap.GetCellCenterWorld(cellPos);
                    if (tileDebrisPrefab != null)
                    {
                        Instantiate(tileDebrisPrefab, worldPos, Quaternion.identity);
                    }

                    // Erase the tile
                    breakableTilemap.SetTile(cellPos, null);
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Trigger player defeat / restart sequence
            Debug.Log("Player caught by the monster!");
        }
    }
}
