using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerControllerX : MonoBehaviour
{
    // Sprite-changing fields
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] characterSprites;


    // Rest of the variables
    public float speed;
    public float rotationSpeed;
    public float verticalInput;
    private Rigidbody2D rb;
    public string SceneToLoad;
    private float xPos;
    private float extraSpeed = 0;

    public float boostCooldown = 20.0f;
    private float nextBoostTime = 0f;
    public float boostDuration = 2.5f;
    private float boostEndTime = 0f;

    // Delays
    public float resetDelay = 1.5f;
    private bool isCrashed = false;

    // Target X Threshold
    public float targetX = 50f;

    // Awake for sprite
    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }
    
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isCrashed) return;
        xPos = transform.position.x;
        // get the user's vertical input
        verticalInput = Input.GetAxis("Vertical");

        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= nextBoostTime)
        {
            extraSpeed = extraSpeed + 5;
            boostEndTime = Time.time + boostCooldown;
            nextBoostTime = Time.time + boostCooldown;
        }

        if (Time.time >= boostEndTime)
        {
            extraSpeed = 0;
        }
    }

    void FixedUpdate()
    {
        if (isCrashed) return;
        rb.linearVelocity = transform.right * (speed + extraSpeed);
        rb.MoveRotation(rb.rotation + verticalInput * rotationSpeed * Time.fixedDeltaTime);
    }

    public void SwitchToSecondSprite()
    {
        if (characterSprites != null && characterSprites.Length > 1)
        {
            spriteRenderer.sprite = characterSprites[1];
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isCrashed) return;
        StartCoroutine(CrashAndReset());
    }

    private IEnumerator CrashAndReset()
    {
        isCrashed = true;
        rb.bodyType = RigidbodyType2D.Static;

        if (xPos >= targetX)
        {
            SceneManager.LoadScene(SceneToLoad);
        }
        else
        {
            SwitchToSecondSprite();
            yield return new WaitForSeconds(resetDelay);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}