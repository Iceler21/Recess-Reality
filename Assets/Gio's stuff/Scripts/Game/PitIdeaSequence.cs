using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PitIdeaSequence : MonoBehaviour
{
    [Header("Timing")]
    public float bulbDelay = 2f;

    [Header("World Prompts")]
    public GameObject lightBulb;
    public Collider2D lightBulbCollider;
    public GameObject thoughtBubble;
    public Collider2D bubbleStrawCollider;

    [Header("Straw References")]
    public GameObject strawObject;
    public Shooting shootingScript;
    public followMouse aimScript;

    private Camera cam;
    private bool sequenceStarted;
    private bool strawDropped;

    private void Awake()
    {
        cam = Camera.main;

        if (lightBulb != null) lightBulb.SetActive(false);
        if (thoughtBubble != null) thoughtBubble.SetActive(false);
        if (strawObject != null) strawObject.SetActive(false);
        if (shootingScript != null) shootingScript.enabled = false;
    }

    private void Update()
    {
        if (strawDropped || Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Vector2 mouseWorld = GetMouseWorld2D();

        // Step 1: Click the light bulb to open the thought bubble
        if (lightBulb != null && lightBulb.activeSelf && lightBulbCollider != null && lightBulbCollider.OverlapPoint(mouseWorld))
        {
            lightBulb.SetActive(false);
            if (thoughtBubble != null)
            {
                thoughtBubble.SetActive(true);
            }
            return;
        }

        // Step 2: Click the straw inside the thought bubble to equip it
        if (thoughtBubble != null && thoughtBubble.activeSelf && bubbleStrawCollider != null && bubbleStrawCollider.OverlapPoint(mouseWorld))
        {
            thoughtBubble.SetActive(false);
            EquipStraw();
        }
    }

    public void StartPitSequence()
    {
        if (sequenceStarted || strawDropped) return;
        sequenceStarted = true;
        StartCoroutine(ShowBulbAfterDelay());
    }

    private IEnumerator ShowBulbAfterDelay()
    {
        yield return new WaitForSeconds(bulbDelay);
        if (!strawDropped && lightBulb != null)
        {
            lightBulb.SetActive(true);
        }
    }

    private void EquipStraw()
    {
        if (strawObject != null)
        {
            strawObject.SetActive(true);
        }
        if (aimScript != null)
        {
            aimScript.enabled = true;
        }
        if (shootingScript != null)
        {
            shootingScript.enabled = true;
        }
    }

    public void DropStraw()
    {
        if (strawDropped) return;
        strawDropped = true;

        // Disable aiming and shooting permanently
        if (shootingScript != null) shootingScript.enabled = false;
        if (aimScript != null) aimScript.enabled = false;

        if (lightBulb != null) lightBulb.SetActive(false);
        if (thoughtBubble != null) thoughtBubble.SetActive(false);

        if (strawObject == null) return;

        // Unparent from AimPivot so it stays in the world on its own
        strawObject.transform.SetParent(null, true);

        // Turn the straw into a solid dynamic object that can be kicked around
        Collider2D col = strawObject.GetComponent<Collider2D>();
        if (col == null)
        {
            col = strawObject.AddComponent<BoxCollider2D>();
        }
        col.isTrigger = false;

        Rigidbody2D rb = strawObject.GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = strawObject.AddComponent<Rigidbody2D>();
        }
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.simulated = true;
        rb.gravityScale = 1f;
        rb.linearDamping = 1f;
        rb.angularDamping = 1f;

        // Give it a small toss so the drop reads clearly
        rb.AddForce(new Vector2(Random.Range(-1.5f, 1.5f), 2f), ForceMode2D.Impulse);
        rb.AddTorque(Random.Range(-2f, 2f), ForceMode2D.Impulse);
    }

    private Vector2 GetMouseWorld2D()
    {
        if (cam == null) cam = Camera.main;
        Vector2 screenPos = Mouse.current.position.ReadValue();
        float zDist = Mathf.Abs(cam.transform.position.z - transform.position.z);
        return cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, zDist));
    }
}
