using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 15f;
    public float lifeTime = 3f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Use transform.right because your AimPivot points its right axis at the mouse
        rb.linearVelocity = transform.right * speed;

        // Clean up missed spit-balls so they don't clutter the scene
        Destroy(gameObject, lifeTime);
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Check if we hit the rope
        ShootableRope rope = other.GetComponent<ShootableRope>();
        if (rope != null)
        {
            rope.SnapRope();
            Destroy(gameObject);
            return;
        }

        // 2. Destroy on walls/ground (ignore the Player so you don't shoot yourself)
        if (other.CompareTag("Wall") || other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
        {
            Debug.Log("PaperBall touched: " + other.gameObject.name);
            // ... rest of your code
        }
    }
}
