using UnityEngine;

public class ShootBullet : MonoBehaviour
{
    [SerializeField] private float bullshitSpeed = 10f;
    [SerializeField] private LayerMask hitLayers;
    private int direction = 1;



    void Start()
    {
        Destroy(gameObject, 2f);
    }

    void Update()
    {
        transform.Translate(Vector2.right * direction * bullshitSpeed * Time.deltaTime);

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right * direction, 0.1f, hitLayers);
        if (hit.collider != null)
        {
            Debug.Log("Projectile hit: " + hit.collider.name);
            Destroy(gameObject); 
        }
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
}
