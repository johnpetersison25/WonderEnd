using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Detonator : MonoBehaviour
{
    [Header("Detonator")]
    [SerializeField] private float patrolSpeed = 5f;
    [SerializeField] private float chaseSpeed = 8f;
    [SerializeField] private float detectionDistance = 15f;

    [Header("RayCast")]
    [SerializeField] private Transform eyeForWallCheck;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private LayerMask playerLayer;

    private float randomTimeForChangeDirection;
    private int pickRandomDirection;
    private bool isPlayerOnDetectionRange = false;

    private Rigidbody2D detonatorRb;
    private SpriteRenderer enemySprite;
    private Vector2 directionLeftRight;
    private Transform player;



    private void Start()
    {
        detonatorRb = GetComponent<Rigidbody2D>();
        enemySprite = GetComponent<SpriteRenderer>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        Patrol();
    }

    private void Update()
    {
        randomTimeForChangeDirection -= Time.deltaTime;
        if (randomTimeForChangeDirection <= 0)
        {
            Patrol();
        }
    }

    private void FixedUpdate()
    {
        DetectPlayerWithRaycast();

        if (isPlayerOnDetectionRange)
        {
            ChasePlayer();
        }
        else
        {
            Patrolling();
        }
    }

//=================================================================================================================================================
    private void Patrol()
    {
        randomTimeForChangeDirection = UnityEngine.Random.Range(1f, 5f);
        pickRandomDirection = UnityEngine.Random.Range(1, 4);
        switch (pickRandomDirection)
        {
            case 1: directionLeftRight = Vector2.left; break;
            case 2: directionLeftRight = Vector2.right; break;
            case 3: directionLeftRight = Vector2.zero; break;
        }
    }

    private void Patrolling()
    {
        Vector2 move = new Vector2(directionLeftRight.x * patrolSpeed, detonatorRb.linearVelocity.y);
        detonatorRb.linearVelocity = move;
        Flip(directionLeftRight);

        RaycastHit2D rightWall = Physics2D.Raycast(eyeForWallCheck.position, Vector2.right, 2f, wallLayer);
        if (rightWall.collider != null)
        {
            directionLeftRight = Vector2.left;
            Flip(directionLeftRight);
        }
        RaycastHit2D leftWall = Physics2D.Raycast(eyeForWallCheck.position, Vector2.left, 2f, wallLayer);
        if (leftWall.collider != null)
        {
            directionLeftRight = Vector2.right;
            Flip(directionLeftRight);
        }
    }

    //=================================================================================================================================================

    private void ChasePlayer()
    {
        Vector2 dirToPlayer = (player.position - transform.position).normalized;
        detonatorRb.linearVelocity = new Vector2(dirToPlayer.x * chaseSpeed, detonatorRb.linearVelocity.y);
        ChaseFlip(dirToPlayer);
    }

//=================================================================================================================================================

    private void ChaseFlip(Vector2 directionFacing)
    {
        float minDistance = 0.5f;      // only flip if player is at least 0.5 units away horizontally
        float xDistance = player.position.x - transform.position.x;

        if (xDistance > minDistance)
        {
            enemySprite.flipX = true;
        }
        else if (xDistance < -minDistance)
        {
            enemySprite.flipX = false;
        }
    }

    private void Flip(Vector2 directionFacing)
    {
        if (directionFacing.x > 0)
        {
            enemySprite.flipX = true;
        }
        else if (directionFacing.x < 0)
        {
            enemySprite.flipX = false;
        }
    }

    //=================================================================================================================================================

    private void DetectPlayerWithRaycast()
    {
        Vector2 direction = enemySprite.flipX ? Vector2.right : Vector2.left;

        RaycastHit2D hit = Physics2D.Raycast(eyeForWallCheck.position, direction, detectionDistance, playerLayer);
        Debug.DrawRay(eyeForWallCheck.position, direction * detectionDistance, Color.red);

        if (hit.collider != null && hit.collider.CompareTag("Player"))
        {
            if (!isPlayerOnDetectionRange) // only trigger once when detection starts
            {
                isPlayerOnDetectionRange = true;

                if (AudioManager.instance != null)
                {
                    int rand = UnityEngine.Random.Range(0, 4); // 0, 1, or 2
                    AudioClip clipToPlay = null;

                    if (rand == 0)
                        clipToPlay = AudioManager.instance.zombie1;
                    else if (rand == 1)
                        clipToPlay = AudioManager.instance.zombie2;
                    else if (rand == 2)
                        clipToPlay = AudioManager.instance.zombie3;
                    else
                        clipToPlay = AudioManager.instance.zombie4;

                    if (clipToPlay != null)
                        AudioManager.instance.PlaySFX(clipToPlay);
                }
            }
        }
        else
        {
            isPlayerOnDetectionRange = false;
        }
    }
}