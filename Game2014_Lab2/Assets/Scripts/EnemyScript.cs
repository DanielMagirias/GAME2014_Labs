using System.Collections;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    [SerializeField] private Transform[] PatrolPoints;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float arriveDistance = 0.1f;
    [SerializeField] private float waitTime = 2f;
    [SerializeField] private Animator animator;
    [SerializeField] private CameraShake cameraShake;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Vector2[] patrolPositions;
    private int currentPoint;
    private bool isWaiting;

    private void Awake()
    {

        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        patrolPositions = new Vector2[PatrolPoints.Length];

        for (int i = 0; i < PatrolPoints.Length; i++)
        {

            patrolPositions[i] = PatrolPoints[i].position;
        }
    }

    private void FixedUpdate()
    {

        Move();
    }

    private void Move()
    {

        if (patrolPositions.Length == 0 || isWaiting)
        {

            return;
        }

        float targetX = patrolPositions[currentPoint].x;
        float distance = targetX - transform.position.x;

        if (Mathf.Abs(distance) <= arriveDistance)
        {

            StartCoroutine(PauseMove());
            return;
        }

        animator.SetBool("bIsMoving", true);

        float direction = Mathf.Sign(distance);

        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

        if (direction < -0.1f)
        {

            sr.flipX = true;
        }

        else if (direction > 0.1f)
        {

            sr.flipX = false;
        }
    }

    IEnumerator PauseMove()
    {

        isWaiting = true;

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        animator.SetBool("bIsMoving", false);

        yield return new WaitForSeconds(waitTime);

        currentPoint = (currentPoint + 1) % patrolPositions.Length;
        isWaiting = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        PlayerScript player = collision.GetComponent<PlayerScript>();

        if (player != null && player.bIsInvincible)
        {
            return;
        }

        Debug.Log("Player hit");
        cameraShake.ShakeCamera();

        if (player != null)
        {
            player.TakeHit();
        }
    }
}