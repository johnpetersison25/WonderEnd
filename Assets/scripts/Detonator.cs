using UnityEngine;
using System;
using System.Collections;

public class ExplodingEnemy : MonoBehaviour
{
    public static event Action<int> OnPlayerHit;

    [Header("Movement Settings")]
    [SerializeField] private float enemySpeed = 2f;
    [SerializeField] private float chaseSpeed = 4f;
    [SerializeField] private float visionDistance = 5f;
    [SerializeField] private float explosionRange = 1.5f;
    [SerializeField] private LayerMask playerLayer;

    [Header("Explosion Settings")]
    [SerializeField] private GameObject explosionEffect; // optional VFX prefab
    [SerializeField] private float explosionDelay = 0.5f;
    [SerializeField] private int explosionDamage = 2;

    private Transform player;
    private bool isChasing = false;
    private bool hasExploded = false;
    private Vector2 directionLeftRight;
    private float randomTimeForChangeDirection;

    void Start()
    {
        Patrol();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (hasExploded || player == null) return;

        CheckForPlayer();

        if (isChasing)
        {
            ChasePlayer();
            CheckExplosionDistance();
        }
        else
        {
            randomTimeForChangeDirection -= Time.deltaTime;
            if (randomTimeForChangeDirection <= 0)
                Patrol();

            transform.Translate(directionLeftRight * enemySpeed * Time.deltaTime);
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

        if (directionLeftRight == Vector2.left)
            transform.localScale = new Vector3(-1, 1, 1);
        else if (directionLeftRight == Vector2.right)
            transform.localScale = new Vector3(1, 1, 1);
    }

    void ChasePlayer()
    {
        Vector2 dirToPlayer = (player.position - transform.position).normalized;
        transform.Translate(dirToPlayer * chaseSpeed * Time.deltaTime);

        if (dirToPlayer.x < 0)
            transform.localScale = new Vector3(-1, 1, 1);
        else if (dirToPlayer.x > 0)
            transform.localScale = new Vector3(1, 1, 1);
    }

    void CheckExplosionDistance()
    {
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= explosionRange && !hasExploded)
        {
            StartCoroutine(Explode());
        }
    }

    IEnumerator Explode()
    {
        hasExploded = true;

        // Optional: small delay before explosion
        yield return new WaitForSeconds(explosionDelay);

        // ✅ Apply damage to player
        OnPlayerHit?.Invoke(explosionDamage);

        // ✅ Instantiate explosion effect
        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        // ✅ Destroy this enemy
        Destroy(gameObject);
    }

    IEnumerator StopChasingAfterDelay(float delay)
    {
        isChasing = false;
        yield return new WaitForSeconds(delay);
        Patrol();
    }
}
