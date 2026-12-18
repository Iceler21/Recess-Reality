using UnityEngine;

public class PitTrigger : MonoBehaviour
{
    public CameraController cameraController;
    public PitIdeaSequence ideaSequence;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (cameraController != null)
        {
            cameraController.EnterPitFocus();
        }

        if (ideaSequence != null)
        {
            ideaSequence.StartPitSequence();
        }
    }
}
