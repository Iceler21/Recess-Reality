using UnityEngine;

public class CannonController : MonoBehaviour
{
    public GameObject cannonballPrefab; // Assign your prefab here
    public Transform firePoint;          // Assign the FirePoint child object
    public float launchForce = 15f;      // How fast the ball travels 

    void Update()
    {
        AimAtMouse();
        // Fire when Left Mouse Button is clicked
        if (Input.GetMouseButtonDown(0))
        {
            FireCannon();
        }

    }

    void AimAtMouse()
    {
        // Get mouse position in world space
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;
        // Calculate direction vector from cannon to mouse
        Vector2 direction = (mousePosition - transform.position).normalized;

        // Calculate angle and rotate the cannon towards the mouse
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

    }

    void FireCannon()
    {
        // Instantiate the cannonball at the fire point's position and rotation
        GameObject ball = Instantiate(cannonballPrefab, firePoint.position, firePoint.rotation);
        // Get the Rigidbody2D component and push it forward
        Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.AddForce(firePoint.right * launchForce, ForceMode2D.Impulse);
        }

    }

}