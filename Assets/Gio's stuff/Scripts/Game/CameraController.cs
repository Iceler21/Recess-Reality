using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;
    public Transform platformTarget; // Drag RopeAnchor here
    public float defaultZ = -12f;    // Adjust this in the Inspector (more negative = zoomed out)
    public float smoothSpeed = 5f;
    public float zoomSpeed = 4f;
    public float padding = 2.5f;

    private Camera cam;
    private bool isFocusingPlatform;
    private bool platformShotDown;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            cam = Camera.main;
        }
    }

    private void LateUpdate()
    {
        if (player == null || cam == null) return;

        // Once RopeAnchor is destroyed by SnapRope(), lock back onto the player forever
        if (isFocusingPlatform && !platformShotDown && platformTarget == null)
        {
            platformShotDown = true;
            isFocusingPlatform = false;
        }

        Vector3 targetPos;

        if (isFocusingPlatform && !platformShotDown && platformTarget != null)
        {
            Vector2 midpoint = (player.position + platformTarget.position) * 0.5f;

            float verticalHalf = Mathf.Abs(player.position.y - platformTarget.position.y) * 0.5f + padding;
            float horizontalHalf = (Mathf.Abs(player.position.x - platformTarget.position.x) * 0.5f + padding) / cam.aspect;
            float requiredHalfHeight = Mathf.Max(verticalHalf, horizontalHalf);

            float tanHalfFov = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float requiredDistance = requiredHalfHeight / tanHalfFov;

            // Pull further back (more negative Z) than defaultZ if needed
            float targetZ = Mathf.Min(defaultZ, -requiredDistance);
            targetPos = new Vector3(midpoint.x, midpoint.y, targetZ);
        }
        else
        {
            targetPos = new Vector3(player.position.x, player.position.y, defaultZ);
        }

        float newX = Mathf.Lerp(transform.position.x, targetPos.x, smoothSpeed * Time.deltaTime);
        float newY = Mathf.Lerp(transform.position.y, targetPos.y, smoothSpeed * Time.deltaTime);
        float newZ = Mathf.Lerp(transform.position.z, targetPos.z, zoomSpeed * Time.deltaTime);
        transform.position = new Vector3(newX, newY, newZ);
    }

    public void EnterPitFocus()
    {
        if (!platformShotDown && platformTarget != null)
        {
            isFocusingPlatform = true;
        }
    }
    public void ReleasePlatformFocus()
    {
        platformShotDown = true;
        isFocusingPlatform = false;
    }
}
