using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MonsterJumpscareController : MonoBehaviour
{
    [Header("UI & Audio References")]
    [SerializeField] private Image jumpscareImage;
    [SerializeField] private AudioSource jumpscareAudio;

    [Header("Post-Processing Reference")]
    [SerializeField] private Volume postProcessVolume;

    [Header("Exposure & Screen Squish Settings")]
    [SerializeField] private float peakExposure = 8f;         // Blinding flash
    [SerializeField] private float blackoutExposure = -15f;   // Pitch black
    [SerializeField] private float squishIntensity = -0.85f;  // Screen squish warp
    [SerializeField] private float shakeMagnitude = 25f;      // Violent UI shake in pixels
    [SerializeField] private float flashAndSquishDuration = 0.35f;
    [SerializeField] private float holdScareDuration = 0.6f;
    [SerializeField] private float delayBeforeReload = 1.5f;

    private ColorAdjustments colorAdjustments;
    private LensDistortion lensDistortion;
    private bool isTriggered = false;

    private void Awake()
    {
        if (postProcessVolume != null)
        {
            postProcessVolume.profile.TryGet(out colorAdjustments);
            postProcessVolume.profile.TryGet(out lensDistortion);
        }

        if (jumpscareImage != null)
        {
            jumpscareImage.gameObject.SetActive(false);
        }
    }

    public void TriggerMonsterJumpscare()
    {
        if (isTriggered) return;
        isTriggered = true;

        StartCoroutine(JumpscareSequence());
    }

    private IEnumerator JumpscareSequence()
    {
        // 1. Freeze gameplay & show the full-screen UI Image
        Time.timeScale = 0f;

        Vector2 originalPos = Vector2.zero;
        if (jumpscareImage != null)
        {
            jumpscareImage.gameObject.SetActive(true);
            originalPos = jumpscareImage.rectTransform.anchoredPosition;
        }

        if (jumpscareAudio != null)
        {
            jumpscareAudio.Play();
        }

        // 2. Rapidly spike Exposure + Lens Distortion squish + violent zoom/shake
        float totalScareTime = flashAndSquishDuration + holdScareDuration;
        float elapsed = 0f;

        float startExposure = colorAdjustments != null ? colorAdjustments.postExposure.value : 0f;
        float startDistortion = lensDistortion != null ? lensDistortion.intensity.value : 0f;

        while (elapsed < totalScareTime)
        {
            elapsed += Time.unscaledDeltaTime;
            float flashProgress = Mathf.Clamp01(elapsed / flashAndSquishDuration);

            if (colorAdjustments != null)
            {
                colorAdjustments.postExposure.value = Mathf.Lerp(startExposure, peakExposure, flashProgress);
            }
            if (lensDistortion != null)
            {
                lensDistortion.intensity.value = Mathf.Lerp(startDistortion, squishIntensity, flashProgress);
            }

            if (jumpscareImage != null)
            {
                // Zoom punch from 1x to 1.3x
                float zoom = Mathf.Lerp(1f, 1.3f, flashProgress);
                jumpscareImage.rectTransform.localScale = new Vector3(zoom, zoom, 1f);

                // Violent jitter on the single image so it feels alive
                Vector2 randomShake = Random.insideUnitCircle * shakeMagnitude;
                jumpscareImage.rectTransform.anchoredPosition = originalPos + randomShake;
            }

            yield return null;
        }

        // 3. Snap screen to pitch black and hide the jumpscare image
        if (colorAdjustments != null)
        {
            colorAdjustments.postExposure.value = blackoutExposure;
        }
        if (lensDistortion != null)
        {
            lensDistortion.intensity.value = 0f;
        }
        if (jumpscareImage != null)
        {
            jumpscareImage.rectTransform.anchoredPosition = originalPos;
            jumpscareImage.gameObject.SetActive(false);
        }

        // 4. Hold in darkness, then reload the level
        yield return new WaitForSecondsRealtime(delayBeforeReload);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
