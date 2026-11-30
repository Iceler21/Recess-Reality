using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerControllerX : MonoBehaviour
{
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

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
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
        rb.linearVelocity = transform.right * (speed + extraSpeed);
        rb.MoveRotation(rb.rotation + verticalInput * rotationSpeed * Time.fixedDeltaTime);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        SceneManager.LoadScene(SceneToLoad);
    }
}