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

        if (player != null)
            currentChargeDirection = (player.position.x > transform.position.x) ? 1f : -1f;
        else
            currentChargeDirection = (Random.value < 0.5f) ? -1f : 1f;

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
            sprite.color = Color.gray;
        }

        // wait before moving again
        yield return new WaitForSeconds(0.5f); // remaining of 2s total stop
        InstantTeleportReset();
        isHit = false;
    }
}
