using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class UnicornBehavior : MonoBehaviour
{
    public Transform player;
    public float Speed = 2f;
    public float jumpForce = 2f;
    public float scale = 1f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isGrounded;
    private bool shouldJump;
    private bool groundInFront;
    private bool gapAhead;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Vector2 boxsize = new Vector2(3f * scale, 0.1f);
        isGrounded = Physics2D.BoxCastAll(transform.position, boxsize, 0f, Vector2.down, 1f * scale, groundLayer).Any(hit => hit.collider is CompositeCollider2D);

        Color rayColor = isGrounded ? Color.green : Color.red;
        Debug.DrawRay(transform.position, Vector2.down * (1f * scale), rayColor);

        float direction = Mathf.Sign(player.position.x - transform.position.x);  //Note line for future possible edits

        bool isPlayerAbove = Physics2D.Raycast(transform.position, Vector2.up, 3f * scale, 1 << player.gameObject.layer);

        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(direction * Speed, rb.linearVelocity.y);

            groundInFront = Physics2D.RaycastAll(transform.position, new Vector2(direction, 0), scale, groundLayer).Any(hit => hit.collider is CompositeCollider2D);
            Color ray2Color = groundInFront ? Color.green : Color.red;
            Debug.DrawRay(transform.position, new Vector2(direction, 0), ray2Color);

            gapAhead = Physics2D.RaycastAll(transform.position + new Vector3(direction * scale, 1, 1), Vector2.down, 2f * scale, groundLayer).Any(hit => hit.collider is CompositeCollider2D); Debug.Log("A GAP!");
            Color ray3Color = isGrounded ? Color.green : Color.red;
            Debug.DrawRay(transform.position, Vector2.down * (scale), ray3Color);

            RaycastHit2D platformAbove = Physics2D.Raycast(transform.position, Vector2.up, 3f * scale, groundLayer);

            if (!groundInFront || !gapAhead)
            {
                shouldJump = true;
            }
            else if (isPlayerAbove && platformAbove.collider)
            {
                shouldJump = true;
            }

        }
    }

    private void FixedUpdate()
    {
        if (isGrounded && shouldJump)
        {
            shouldJump = false;
            Vector2 direction = (player.position - transform.position).normalized;

            Vector2 jumpDirection = direction * jumpForce;

            rb.AddForce(new Vector2(jumpDirection.x, jumpForce), ForceMode2D.Impulse);
        }
    }
}
