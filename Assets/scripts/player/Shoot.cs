using UnityEngine;

public class RaycastShooter : MonoBehaviour
{
    [Header("Shooting Settings")]
    [SerializeField] private Transform firePoint; // where projectile spawns
    [SerializeField] private GameObject projectilePrefab; // your projectile prefab
    [SerializeField] private float fireCooldown = 0.5f; // seconds between shots

    private float nextFireTime = 0f;
    private int direction = 1; // 1 = right, -1 = left

    void Update()
    {
        // Update direction based on player movement
        float move = Input.GetAxisRaw("Horizontal");
        if (move != 0) direction = (move > 0) ? 1 : -1;

        // Fire input + cooldown check
        if (Input.GetKeyDown(KeyCode.F) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    void Shoot()
    {
        // Spawn projectile
        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        // Tell projectile which direction to go
        Projectile bullet = proj.GetComponent<Projectile>();
        if (bullet != null)
            bullet.SetDirection(direction);
    }
}
