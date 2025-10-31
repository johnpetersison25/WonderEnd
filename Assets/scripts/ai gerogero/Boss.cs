using System.Collections;
using UnityEngine;

public class Boss : MonoBehaviour
{
    [Header("Teleport Settings")]
    public float teleportInterval = 2f;
    [SerializeField] private GameObject GameDone;

    [Header("Map Boundaries")]
    [SerializeField] private float minX = -20f;
    [SerializeField] private float maxX = 20f;
    [SerializeField] private float minY = -3f;
    [SerializeField] private float maxY = 6f;

    [Header("Enemy Charging")]
    [SerializeField] private float enemyChargeSpeed = 8f;
    [SerializeField] private Transform player;

    private float teleportTimer;
    private bool canTeleport = true;
    private bool isCharging = false;
    private float teleportDuration;
    private float durationTimer;
    private float currentChargeDirection = 0f;

    private Rigidbody2D rb;
    private CapsuleCollider2D col;

    // 🩸 Added variables
    private SpriteRenderer sprite;
    [SerializeField] private int health = 5;
    private bool isHit = false;
    private bool playSfx;



    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CapsuleCollider2D>();
        sprite = GetComponent<SpriteRenderer>(); // for color change

        teleportDuration = Random.Range(3f, 5f);

        GameDone.SetActive(false);
    }

    private void Update()
    {
        if (!canTeleport && !isCharging) return;

        teleportTimer += Time.deltaTime;
        durationTimer += Time.deltaTime;

        if (canTeleport && teleportTimer >= teleportInterval)
        {
            Teleport();
            teleportTimer = 0f;
        }

        if (canTeleport && durationTimer >= teleportDuration)
        {
            StopTeleportingAndMoveToGround();
        }
    }

    private void FixedUpdate()
    {
        if (isCharging)
            ChargeTowardsPlayer();
    }

//=================================================================================================================================================

    void Teleport()
    {
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);
        transform.position = new Vector3(randomX, randomY, transform.position.z);

        FacePlayer(); // ← add this line to flip after teleport

        if (AudioManager.instance != null && AudioManager.instance.teleport != null)
        {
            AudioManager.instance.PlaySFX(AudioManager.instance.teleport);
        }
    }

    void StopTeleportingAndMoveToGround()
    {
        canTeleport = false;
        float randomX = Random.Range(minX, maxX);
        transform.position = new Vector3(randomX, 2f, transform.position.z);

        EnableTrigger();
        StartCharging();
    }

    void EnableTrigger()
    {
        if (col != null)
        {
            col.enabled = true;
            col.isTrigger = true;
        }
    }

    void StartCharging()
    {
        isCharging = true;
        playSfx = true;

        if (playSfx)
        {
            playSfx = false;

            if (AudioManager.instance != null)
            {
                int rand = Random.Range(0, 2); // 0, 1, or 2
                AudioClip clipToPlay = null;

                if (rand == 0)
                    clipToPlay = AudioManager.instance.zombie1;
                else
                    clipToPlay = AudioManager.instance.zombie2;

                if (clipToPlay != null)
                    AudioManager.instance.PlaySFX(clipToPlay);
            }
        }

        if (player != null)
            currentChargeDirection = (player.position.x > transform.position.x) ? 1f : -1f;
        else
            currentChargeDirection = (Random.value < 0.5f) ? -1f : 1f;

        FacePlayer(); // ← add this line to flip when starting charge

        // After 2s, if no hit, instantly teleport again
        Invoke(nameof(GoBackToTeleporting), 3f);
    }

    void ChargeTowardsPlayer()
    {
        if (rb == null) return;
        rb.linearVelocity = new Vector2(currentChargeDirection * enemyChargeSpeed, 0f);
    }

    void GoBackToTeleporting()
    {
        if (!isCharging) return;
        InstantTeleportReset();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCharging && other.CompareTag("Player"))
        {
            PlayerHealth playerHp = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
            playerHp.PlayerDamage();

            CancelInvoke(nameof(GoBackToTeleporting));
            InstantTeleportReset();
        }

        if (other.CompareTag("Bullet"))
        {
            StartCoroutine(HandleHit()); // 🩸 added
            Destroy(other.gameObject); // remove bullet
            health--;

            if (health <= 0)
            {
                playSfx = true;
                if (playSfx)
                {
                    playSfx = false;

                    if (AudioManager.instance != null)
                    {
                        playSfx = false; // make sure it only plays once
                        if (AudioManager.instance != null)
                        {
                           AudioManager.instance.PlaySFX(AudioManager.instance.zombie5);
                            AudioManager.instance.StopMusic();
                        }
                    }
                }
                    GameDone.SetActive(true);
                Destroy(gameObject);
            }
        }
    }

    void InstantTeleportReset()
    {
        // Reset movement and teleport right away
        rb.linearVelocity = Vector2.zero;
        isCharging = false;
        canTeleport = true;
        teleportTimer = 0f;
        durationTimer = 0f;
        teleportDuration = Random.Range(3f, 5f);

        if (col != null)
        {
            col.enabled = false;
            col.isTrigger = false;
        }
            

        // 🔹 TELEPORT IMMEDIATELY
        Teleport();
    }

    // 🩸 Added new function for hit behavior
    private System.Collections.IEnumerator HandleHit()
    {
        if (isHit) yield break; // prevent stacking

        isHit = true;
        playSfx = true;

        if (playSfx)
        {
            playSfx = false;

            if (AudioManager.instance != null)
            {
                int rand = Random.Range(0, 2); // 0, 1, or 2
                AudioClip clipToPlay = null;

                if (rand == 0)
                    clipToPlay = AudioManager.instance.zombie3;
                else
                    clipToPlay = AudioManager.instance.zombie4;

                if (clipToPlay != null)
                    AudioManager.instance.PlaySFX(clipToPlay);
            }
        }

            // stop movement
            Vector2 oldVelocity = rb.linearVelocity;
        rb.linearVelocity = Vector2.zero;
        bool prevCharging = isCharging;
        bool prevTeleport = canTeleport;
        isCharging = false;
        canTeleport = false;

        // flash red
        if (sprite != null)
        {
            sprite.color = Color.red;
            yield return new WaitForSeconds(0.5f);
            sprite.color = Color.white;
        }

        // wait before moving again
        yield return new WaitForSeconds(0.5f); // remaining of 2s total stop
        InstantTeleportReset();
        isHit = false;
    }

    private void FacePlayer()
    {
        if (player == null || sprite == null) return;

        // Flip sprite based on player position
        if (player.position.x > transform.position.x)
            sprite.flipX = true; // facing right
        else
            sprite.flipX = false;  // facing left
    }

}
