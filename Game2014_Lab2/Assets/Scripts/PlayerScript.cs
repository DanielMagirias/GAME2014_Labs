using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpPower = 12f;
    [SerializeField] private Joystick joystick;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform checkpointPos;
    [SerializeField] private float invincibilityDuration = 5f;
    [SerializeField] private float invincibleAlpha = 0.4f;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private int lives = 5;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private int score = 0;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool isGrounded;
    private bool jumpRequested;
    public bool bIsInvincible;


    private void Awake()
    {

        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();


    }

    private void Update()
    {

        for (int i = 0; i < Input.touchCount; i++)
        {

            Touch touch = Input.GetTouch(i);

            if (touch.phase == TouchPhase.Began && touch.position.x > Screen.width / 2f)
            {

                jumpRequested = true;
            }
        }

// KEYBOARD CONTROLS FOR JUMP
#if UNITY_EDITOR
        var keyboard = UnityEngine.InputSystem.Keyboard.current;

        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
        {

            jumpRequested = true;
        }
#endif
// KEYBOARD CONTROLS FOR JUMP

    }

    private void FixedUpdate()
    {

        Move();
        Jump();
        CheckFalling();
    }

    private void Move()
    {

        float horizontal = joystick.Horizontal;


// KEYBOARD CONTROLS FOR MOVING
#if UNITY_EDITOR
        var keyboard = UnityEngine.InputSystem.Keyboard.current;

        if (keyboard != null)
        {

            if (keyboard.aKey.isPressed)
            {

                horizontal = -1f;
            }

            else if (keyboard.dKey.isPressed)
            {

                horizontal = 1f;
            }
        }
#endif
// KEYBOARD CONTROLS FOR MOVING

        rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);

        animator.SetBool("bIsMoving", Mathf.Abs(horizontal) > 0.1f);

        if (horizontal < -0.1f)
        {

            sr.flipX = true;
        }

        else if (horizontal > 0.1f)
        {

            sr.flipX = false;
        }
    }

    private void Jump()
    {

        if (jumpRequested && isGrounded)
        {

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
        }

        jumpRequested = false;
    }

    private void CheckFalling()
    {

        bool isFalling = !isGrounded && rb.linearVelocity.y < -0.1f;

        animator.SetBool("bIsFalling", isFalling);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Ground"))
        {

            isGrounded = true;
            animator.SetBool("bIsGrounded", true);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Ground"))
        {

            isGrounded = false;
            animator.SetBool("bIsGrounded", false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Checkpoint"))
        {
            checkpointPos = collision.transform.GetChild(0);
        }

        if (collision.gameObject.CompareTag("Pickup")) 
        {

            UpdateScore();
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.CompareTag("DeathZone"))
        {
            transform.position = checkpointPos.position;
            lives--;
            UpdateLives();
        }
    }

    public void TakeHit()
    {
        if (bIsInvincible)
        {
            return;
        }

        lives--;
        UpdateLives();
        StartCoroutine(InvincibilityRoutine());
    }

    private IEnumerator InvincibilityRoutine()
    {
        bIsInvincible = true;
        SetAlpha(invincibleAlpha);

        yield return new WaitForSeconds(invincibilityDuration);

        SetAlpha(1f);
        bIsInvincible = false;
    }

    private void SetAlpha(float alpha)
    {
        Color c = sr.color;
        c.a = alpha;
        sr.color = c;
    }

    private void UpdateLives()
    {
  
        if (livesText != null)
        {
            if (lives == 0)
            {
                SceneManager.LoadScene(3);
            }

            livesText.text = "Lives: " + lives;
        }
    }

    private void UpdateScore()
    {

        if (scoreText != null)
        {

            score += 50;
            scoreText.text = "Score: " + score;
        }

    }
}