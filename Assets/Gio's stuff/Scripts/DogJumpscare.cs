using System.Collections;
using UnityEngine;

public class DogJumpscare : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform dogRect;
    [SerializeField] private AudioSource laughAudio;

    [Header("Pop-In Offset (How far up & left it slides)")]
    [SerializeField] private Vector2 slideInOffset = new Vector2(-1200f, 600f);

    [Header("Timing Settings")]
    [SerializeField] private float popInDuration = 0.12f;
    [SerializeField] private float stayDuration = 0.6f;
    [SerializeField] private float hideAndFadeDuration = 0.45f;

    private Vector2 hiddenPosition;
    private Vector2 visiblePosition;
    private Coroutine scareRoutine;

    private void Awake()
    {
        if (dogRect == null) dogRect = GetComponent<RectTransform>();
        if (laughAudio == null) laughAudio = GetComponent<AudioSource>();

        // Automatically uses the exact off-screen position you placed in the Scene view
        hiddenPosition = dogRect.anchoredPosition;
        visiblePosition = hiddenPosition + slideInOffset;
    }

    public void TriggerJumpscare()
    {
        if (scareRoutine != null) StopCoroutine(scareRoutine);
        scareRoutine = StartCoroutine(JumpscareSequence());
    }

    private IEnumerator JumpscareSequence()
    {
        // 1. Blast the baby laugh at full volume
        if (laughAudio != null)
        {
            laughAudio.volume = 1f;
            laughAudio.Play();
        }

        // 2. Whip the dog onto the screen fast
        float elapsed = 0f;
        while (elapsed < popInDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / popInDuration);
            dogRect.anchoredPosition = Vector2.Lerp(hiddenPosition, visiblePosition, t);
            yield return null;
        }
        dogRect.anchoredPosition = visiblePosition;

        // 3. Hold on screen briefly
        yield return new WaitForSecondsRealtime(stayDuration);

        // 4. Slide back off-screen while fading out the baby laugh
        elapsed = 0f;
        while (elapsed < hideAndFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / hideAndFadeDuration);

            dogRect.anchoredPosition = Vector2.Lerp(visiblePosition, hiddenPosition, t);
            if (laughAudio != null)
            {
                laughAudio.volume = Mathf.Lerp(1f, 0f, t);
            }
            yield return null;
        }

        dogRect.anchoredPosition = hiddenPosition;
        if (laughAudio != null)
        {
            laughAudio.Stop();
            laughAudio.volume = 1f;
        }
    }
}
