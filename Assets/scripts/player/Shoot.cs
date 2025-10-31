using UnityEngine;
using UnityEngine.UI;

public class RaycastShooter : MonoBehaviour
{
    [Header("Shooting Settings")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float fireCooldown = 1f;
    [Header("UI")]
    [SerializeField] private Image reloadBarImage;
    private float nextFireTime = 0f;
    private int direction = 1; // 1 = right, -1 = left
    private bool playSfx = false;



    void Update()
    {
        // Update direction based on player movement
        float move = Input.GetAxisRaw("Horizontal");
        if (move != 0) direction = (move > 0) ? 1 : -1;


        // Update reload bar
        if (reloadBarImage != null)
        {
            if (Time.time < nextFireTime)
            {
                float remaining = nextFireTime - Time.time;
                reloadBarImage.fillAmount = 1 - (remaining / fireCooldown);
            }
            else
            {
                reloadBarImage.fillAmount = 1f;
            }
        }


        // Fire input + cooldown check
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime && Time.timeScale != 0)
        {
            Shoot();
            nextFireTime = Time.time + fireCooldown;

            playSfx = true;
            if (playSfx)
            {
                playSfx = false; // make sure it only plays once

                if (AudioManager.instance != null)
                {
                    if (AudioManager.instance.doorOpen != null)
                    {
                        AudioManager.instance.PlaySFX(AudioManager.instance.shoot);
                    }
                }
            }
        }
    }

    void Shoot()
    {
        GameObject proj = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        ShootBullet bullet = proj.GetComponent<ShootBullet>();
        if (bullet != null)
            bullet.SetDirection(direction);
    }
}
