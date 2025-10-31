using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Grasper : MonoBehaviour
{
    [Header("Grasper")]
    [SerializeField] private float patrolSpeed = 5f;
    [SerializeField] private float chaseSpeed = 8f;
    [SerializeField] private float detectionDistance = 15f;

    [Header("RayCast")]
    [SerializeField] private Transform eyeForWallCheck;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private LayerMask playerLayer;

    [Header("Others")]
    [SerializeField] private GrasperGrab grasperGrab;
    [SerializeField] private BoxCollider2D dmgZoneCollider;

    private int pickRandomDirection;
    private float randomTimeForChangeDirection;
    private float patrolSpeedValueContainer;
    private float chaseSpeedValueContainer;
    private bool isPlayerOnDetectionRange = false;


    private Rigidbody2D grasperRb;
    private SpriteRenderer enemySprite;
    private Vector2 directionLeftRight;
    private Transform player;



    private void Start()
    {
        grasperRb = GetComponent<Rigidbody2D>();
        enemySprite = GetComponent<SpriteRenderer>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        patrolSpeedValueContainer = patrolSpeed;
        chaseSpeedValueContainer = chaseSpeed;
        directionLeftRight = Vector2.right;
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
        Vector2 move = new Vector2(directionLeftRight.x * patrolSpeed, grasperRb.linearVelocity.y);
        grasperRb.linearVelocity = move;
        Flip(directionLeftRight);

        RaycastHit2D rightWall = Physics2D.Raycast(eyeForWallCheck.position, Vector2.right, 2f, wallLayer);
        if (rightWall.collider != null)
        {
            Debug.Log("Grasper : I see wall");
            directionLeftRight = Vector2.left;
            Flip(directionLeftRight);
        }
        RaycastHit2D leftWall = Physics2D.Raycast(eyeForWallCheck.position, Vector2.left, 2f, wallLayer);
        if (leftWall.collider != null)
        {
            Debug.Log("Grasper : I see wall");
            directionLeftRight = Vector2.right;
            Flip(directionLeftRight);
        }
    }

//==================================================================================================================================================================

    private void ChasePlayer()
    {
        Vector2 dirToPlayer = (player.position - transform.position).normalized;
        grasperRb.linearVelocity = new Vector2(dirToPlayer.x * chaseSpeed, grasperRb.linearVelocity.y);
        ChaseFlip(dirToPlayer);
    }

//=================================================================================================================================================

    private void ChaseFlip(Vector2 directionFacing)
    {
        float minDistance = 0.5f;       // only flip if player is at least 0.5 units away horizontally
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
                    int rand = UnityEngine.Random.Range(0, 2);
                    AudioClip clipToPlay = (rand == 0) ? AudioManager.instance.zombie1 : AudioManager.instance.zombie2;

                    if (clipToPlay != null)
                    {
                        AudioManager.instance.PlaySFX(clipToPlay);
                    }
                }
            }
        }
        else
        {
            isPlayerOnDetectionRange = false;
        }
    }

//=================================================================================================================================================

    public void PlayerWasGrabbed()
    {
        dmgZoneCollider.enabled = false;
        patrolSpeed = 0;
        chaseSpeed = 0;
    }

    public void PlayerSuccessResistingOnGrabbing()
    {
        patrolSpeed = 0;
        chaseSpeed = 0;
        StartCoroutine(GrasperCooldown());
    }

    IEnumerator GrasperCooldown()
    {
        yield return new WaitForSeconds(3);
        grasperRb.linearVelocity = Vector2.zero;
        patrolSpeed = patrolSpeedValueContainer;
        chaseSpeed = chaseSpeedValueContainer;
        dmgZoneCollider.enabled = true;



    }
}
