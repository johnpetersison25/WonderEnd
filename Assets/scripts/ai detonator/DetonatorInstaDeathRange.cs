using System.Collections;
using UnityEngine;

public class DetonatorInstaDeathRange : MonoBehaviour
{
    [SerializeField] GameObject detonatorGameObject;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            PlayerHealth playerDeathInsta = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
            playerDeathInsta.PlayerInstaDeath();
            Destroy(detonatorGameObject);
        }
    }
}
