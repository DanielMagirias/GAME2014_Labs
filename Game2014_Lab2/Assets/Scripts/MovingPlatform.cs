using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Transform[] PatrolPoints;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float arriveDistance = 0.05f;
    [SerializeField] private float waitTime = 1f;

    private Rigidbody2D rb;
    private Vector2[] patrolPositions;
    private int currentPoint;
    private bool isWaiting;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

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

        Vector2 toTarget = patrolPositions[currentPoint] - rb.position;

        if (toTarget.magnitude <= arriveDistance)
        {
            StartCoroutine(PauseMove());
            return;
        }

        Vector2 velocity = Vector2.ClampMagnitude(toTarget / Time.fixedDeltaTime, moveSpeed);

        rb.linearVelocity = velocity;
    }

    private IEnumerator PauseMove()
    {
        isWaiting = true;

        rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(waitTime);

        currentPoint = (currentPoint + 1) % patrolPositions.Length;
        isWaiting = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}