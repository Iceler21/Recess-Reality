using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject target;
    public float cameraSpeed = 5f;
    public Vector3 camOffset = new Vector3(0f, 0f, -10f);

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
