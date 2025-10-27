using UnityEngine;

public class RespawnPoint : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject respawnPoint;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            player.transform.position = respawnPoint.transform.position;

            PlayerHealth playerHp = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
            playerHp.PlayerDamage();
        }
    }
}
