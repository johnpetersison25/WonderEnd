using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 2f; // disappear after 2 seconds
    [SerializeField] private LayerMask hitLayers;

    private int direction = 1;

    void Start()
    {
        Destroy(gameObject, lifetime); // auto destroy after 2 sec
    }

    public void SetDirection(int dir)
    {
        direction = dir;
        // Flip sprite if needed (optional)
        if (direction < 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
    }

    void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

        // Raycast in front of projectile
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right * direction, 0.1f, hitLayers);
        if (hit.collider != null)
        {
            Debug.Log("Projectile hit: " + hit.collider.name);
            // Example: apply damage if enemy has health script
            // hit.collider.GetComponent<EnemyHealth>()?.TakeDamage(1);

            Destroy(gameObject); // destroy immediately on hit
        }
    }
}
