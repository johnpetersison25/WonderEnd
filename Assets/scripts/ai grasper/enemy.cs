using UnityEngine;
using System;
using UnityEngine.Events;
using System.Collections;

public class enemy : MonoBehaviour
{
    public static event Action<int> OnPlayerHit;
    [SerializeField] private float enemySpeed = 2f;
    [SerializeField] private float chaseSpeed = 4f;
    [SerializeField] private float visionDistance = 5f;
    [SerializeField] private LayerMask playerLayer;

    public UnityEvent OnPlayerGrab; // 👈 add this

    private float randomTimeForChangeDirection;
    private Vector2 directionLeftRight;
    private int damage = 1;

    private Transform player;
    private bool isChasing = false;
    private bool isGrabbing = false;

    // 🟢 ADDED: Map bounds
    public Transform positiveX;
    public Transform negativeX;

    void Start()
    {
        Patrol();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        directionLeftRight = Vector2.right;
    }

    void Update()
    {
        if (isGrabbing) return; // 👈 stop movement during grab

        if (player == null) return;
        CheckForPlayer();

        if (isChasing)
        {
            ChasePlayer();
        }
        else
        {
            randomTimeForChangeDirection -= Time.deltaTime;
            if (randomTimeForChangeDirection <= 0)
                Patrol();

            transform.Translate(directionLeftRight * enemySpeed * Time.deltaTime);

            // 🟢 ADDED: Bound check
            if (positiveX != null && negativeX != null)
            {
                if (transform.position.x > positiveX.position.x)
                {
                    directionLeftRight = Vector2.left;
                }
                else if (transform.position.x < negativeX.position.x)
                {
                    directionLeftRight = Vector2.right;
                }
            }
        }
    }

    void CheckForPlayer()
    {
        Vector2 rayDir = directionLeftRight == Vector2.zero ? Vector2.right : directionLeftRight;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, rayDir, visionDistance, playerLayer);

        if (hit.collider != null && hit.collider.CompareTag("Player"))
            isChasing = true;
        else if (isChasing)
            StartCoroutine(StopChasingAfterDelay(2f));

        Debug.DrawRay(transform.position, rayDir * visionDistance, Color.red);
    }

    void Patrol()
    {
        randomTimeForChangeDirection = UnityEngine.Random.Range(1f, 5f);
        int dir = UnityEngine.Random.Range(1, 4);
        switch (dir)
        {
            case 1: directionLeftRight = Vector2.left; break;
            case 2: directionLeftRight = Vector2.right; break;
            case 3: directionLeftRight = Vector2.zero; break;
        }
    }

    void ChasePlayer()
    {
        Vector2 dirToPlayer = (player.position - transform.position).normalized;
        transform.Translate(dirToPlayer * chaseSpeed * Time.deltaTime);
    }

    IEnumerator StopChasingAfterDelay(float delay)
    {
        isChasing = false;
        yield return new WaitForSeconds(delay);
        Patrol();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // ✅ Trigger grab event (no code connection needed)
            OnPlayerGrab?.Invoke();
            isGrabbing = true; // stop movement
        }
    }

    // Called externally when player successfully resists
    public void EndGrab()
    {
        isGrabbing = false;
        isChasing = false;
        Patrol();
        OnPlayerHit?.Invoke(damage);
    }
}
