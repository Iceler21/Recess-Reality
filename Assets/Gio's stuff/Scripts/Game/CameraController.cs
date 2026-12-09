using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject target;
    public float cameraSpeed = 5f;
    public bool enableZoom = true; // Adds the checkbox in the Inspector
    public Vector3 camOffset = new Vector3(0f, 0f, -10f);

    private float zoom;
    private Camera cam;
    private float zoomMultiplier = 4f;
    private float minZoom = 2f;
    private float maxZoom = 8f;
    private float velocity = 0f;
    private float smoothTime = 0.25f;

    void Start()
    {
        cam = GetComponent<Camera>();
        zoom = cam.orthographicSize;
    }

    void Update()
    {
        if (!enableZoom) return; // Stops zoom logic when unchecked

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        zoom -= scroll * zoomMultiplier;
        zoom = Mathf.Clamp(zoom, minZoom, maxZoom);
        cam.orthographicSize = Mathf.SmoothDamp(cam.orthographicSize, zoom, ref velocity, smoothTime);
    }

    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 desiredPosition = target.transform.position + camOffset;
            desiredPosition.z = -10f; // Prevents the camera from ever moving onto the Z=0 sprite plane

            transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * cameraSpeed);
        }
    }
}
