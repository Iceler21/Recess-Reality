using UnityEngine;

public class ShootableRope : MonoBehaviour
{
    public DistanceJoint2D platformJoint;
    public LineRenderer ropeVisual;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Make sure your bullet/arrow prefab has the "Projectile" tag
        if (collision.CompareTag("Projectile"))
        {
            SnapRope();
            Destroy(collision.gameObject); // Optional: destroy the bullet
        }
    }

    public void SnapRope()
    {
        if (platformJoint != null)
        {
            Destroy(platformJoint); // Detaches the platform so gravity takes over
        }
        if (ropeVisual != null)
        {
            ropeVisual.enabled = false; // Hides the rope
        }
        Destroy(gameObject); // Removes the rope hitbox
    }
}
