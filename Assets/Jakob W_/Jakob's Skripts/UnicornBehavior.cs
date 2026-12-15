using UnityEngine;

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
  
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, 0.5f * scale, groundLayer);

        float direction = Mathf.Sign(player.position.x - transform.position.x);  //Note line for future possible edits

        bool isPlayerAbove = Physics2D.Raycast(transform.position, Vector2.up, 3f * scale, 1 << player.gameObject.layer);

        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(direction * Speed, rb.linearVelocity.y);

            RaycastHit2D groundInFront = Physics2D.Raycast(transform.position, new Vector2(direction, 0), scale, groundLayer);

            RaycastHit2D gapAhead = Physics2D.Raycast(transform.position + new Vector3(direction * scale, 0, 0), Vector2.down, 2f * scale, groundLayer); Debug.Log("A GAP!");

            RaycastHit2D platformAbove = Physics2D.Raycast(transform.position, Vector2.up, 3f * scale, groundLayer);

            if (!groundInFront.collider || !gapAhead.collider)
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
