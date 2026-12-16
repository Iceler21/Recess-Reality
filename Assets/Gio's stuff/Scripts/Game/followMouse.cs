using UnityEngine;
using UnityEngine.InputSystem;

public class followMouse : MonoBehaviour
{
    void Update()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();

        // Calculate the Z distance from the camera to the AimPivot
        float zDistance = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, zDistance));

        // Zero out Z so it stays strictly on the 2D plane
        Vector2 direction = (Vector2)mouseWorldPos - (Vector2)transform.position;

        // Use transform.right if your gun sprite faces right by default
        transform.right = direction;
    }
}
