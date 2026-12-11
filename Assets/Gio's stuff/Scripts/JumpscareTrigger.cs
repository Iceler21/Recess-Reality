using UnityEngine;

public class JumpscareTrigger : MonoBehaviour
{
    [SerializeField] private DogJumpscare dogJumpscare;
    [SerializeField] private bool triggerOnlyOnce = true;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered && triggerOnlyOnce) return;

        if (other.CompareTag("Player"))
        {
            hasTriggered = true;
            if (dogJumpscare != null)
            {
                dogJumpscare.TriggerJumpscare();
            }
        }
    }
}
