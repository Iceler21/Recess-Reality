using UnityEngine;

public class PitTrigger : MonoBehaviour
{
    public CameraController cameraController;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && cameraController != null)
        {
            cameraController.EnterPitFocus();
        }
    }
}
