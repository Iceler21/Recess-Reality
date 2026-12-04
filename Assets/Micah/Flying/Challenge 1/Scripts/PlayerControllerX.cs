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
        SwitchToSecondSprite();

        rb.bodyType = RigidbodyType2D.Static;

        yield return new WaitForSeconds(resetDelay);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

/*

1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21 22 23 24 25 26 27 28 29 30 31 32 34 35 36 37 38 39 40 41 42 43 44 45 46 47 48 49 50 51 52 53 54 55 56 57 58 59 60 61 62 63 64 65 66 67 68 69 70 71 72 73 74 75 76 77 78 79 80 81 82 83 84 85 86 87 88 89 90 91 92 93 94 95 96 97 98 99 100 101 102 103 104 105 106 107 108 109 110 111 1112 113 114 115 116 117 118 119 120 121 122 123 124 125 126 127 128 129 130 131 132 133 134 135 136 137 138 139 140 141 142 143 144 145 146 147 148 149 150 151 152 153 154 155 156 157 158 159 151 152 153 154 155 156 157 158 159 160 161 162 163 164 165 166 167 168 169 170 171 172 173 174 175 176 177 178 179 180 181 182 183 184 185 186 187 188 189 190 191 192 193 194 195 196 197 198 199 200 201 202 203 204 205 206 207 208 209 210 211 212 213 214 215 216 217 218 219 220 221 222 223 224 225 226 227 228 229 230 231 232 233 234 235 236 237 238 239 240 

*/