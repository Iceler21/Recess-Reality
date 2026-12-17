using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LogoIntroSequence3D : MonoBehaviour
{
    [Header("Actors")]
    public Transform logoCube;
    public Camera mainCamera;
    public ParticleSystem leftSparks;
    public ParticleSystem rightSparks;

    [Header("Waypoints (3D Transforms)")]
    public Transform firePoint;
    public Transform bouncePoint;
    public Transform finalSpot;

    [Header("Phase 1: Launch to Bounce")]
    public float airDuration = 0.75f;
    public float airArcHeight = 2.5f;
    [Tooltip("Full 360-degree spins on Z axis in the air")]
    public int airSpinsZ = 1;
    [Tooltip("Full 360-degree tumbles on X axis in the air (adds 3D dice feel)")]
    public int airSpinsX = 1;

    [Header("Phase 2: Dice Roll to Stop")]
    public float rollDuration = 0.45f;
    public float bounceArcHeight = 0.35f;
    [Tooltip("Final forward roll onto the resting face (1 = 360 deg)")]
    public int rollSpinsZ = 1;

    [Header("Phase 3: 3D Camera Zoom")]
    public float zoomDuration = 0.6f;
    public float targetFieldOfView = 35f; // Lower FOV = closer zoom
    [Tooltip("Moves camera closer to the cube during zoom")]
    public Vector3 cameraZoomOffset = new Vector3(0f, 0.4f, -3.5f);

    [Header("Scene Transition")]
    public bool loadNextSceneAfterIntro = true;
    public string nextSceneName = "MainMenu";
    public float delayAfterSparks = 1.5f;

    private void Start()
    {
        StartCoroutine(PlayIntroSequence());
    }

    private IEnumerator PlayIntroSequence()
    {
        // Place cube off-screen immediately and hide sparks
        logoCube.position = firePoint.position;
        logoCube.rotation = Quaternion.identity;

        // Buffer for initial startup lag spikes
        yield return new WaitForSeconds(0.2f);

        // Calculate exact 360-degree multiples so the front logo face always ends upright
        float airEndZ = -360f * airSpinsZ;
        float airEndX = 360f * airSpinsX;
        float finalEndZ = airEndZ + (-360f * rollSpinsZ);

        // --- PHASE 1: 3D AIR LAUNCH ---
        yield return StartCoroutine(MoveArc3D(
            firePoint.position,
            bouncePoint.position,
            Vector3.zero,
            new Vector3(airEndX, 0f, airEndZ),
            airArcHeight,
            airDuration,
            easeOut: false
        ));

        // --- PHASE 2: FINAL DICE TUMBLE ON FLOOR ---
        // X-rotation is already at a multiple of 360, so it rolls purely forward on Z to settle
        yield return StartCoroutine(MoveArc3D(
            bouncePoint.position,
            finalSpot.position,
            new Vector3(airEndX, 0f, airEndZ),
            new Vector3(airEndX, 0f, finalEndZ),
            bounceArcHeight,
            rollDuration,
            easeOut: true
        ));

        // Hard snap to exact position & zero rotation for pixel-perfect framing
        logoCube.position = finalSpot.position;
        logoCube.rotation = Quaternion.identity;

        // --- PHASE 3: PERSPECTIVE CAMERA ZOOM ---
        Vector3 startCamPos = mainCamera.transform.position;
        Vector3 endCamPos = finalSpot.position + cameraZoomOffset;
        float startFOV = mainCamera.fieldOfView;

        float elapsed = 0f;
        while (elapsed < zoomDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / zoomDuration);

            mainCamera.fieldOfView = Mathf.Lerp(startFOV, targetFieldOfView, t);
            mainCamera.transform.position = Vector3.Lerp(startCamPos, endCamPos, t);
            yield return null;
        }

        // --- PHASE 4: SIDE SPARKS ---
        if (leftSparks != null) leftSparks.Play();
        if (rightSparks != null) rightSparks.Play();

        // --- PHASE 5: LOAD 2D MAIN MENU ---
        if (loadNextSceneAfterIntro && !string.IsNullOrEmpty(nextSceneName))
        {
            yield return new WaitForSeconds(delayAfterSparks);
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private IEnumerator MoveArc3D(Vector3 startPos, Vector3 endPos, Vector3 startRot, Vector3 endRot, float height, float duration, bool easeOut)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float rawT = Mathf.Clamp01(elapsed / duration);
            float t = easeOut ? 1f - Mathf.Pow(1f - rawT, 3f) : rawT;

            // Parabolic arc
            Vector3 currentPos = Vector3.Lerp(startPos, endPos, t);
            currentPos.y += height * 4f * t * (1f - t);

            // 3D Euler rotation
            Vector3 currentRot = Vector3.Lerp(startRot, endRot, t);

            logoCube.position = currentPos;
            logoCube.rotation = Quaternion.Euler(currentRot);

            yield return null;
        }
    }
}
