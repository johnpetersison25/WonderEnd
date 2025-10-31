using System.Collections;
using UnityEngine;

public class DetonatorInstaDeathRange : MonoBehaviour
{
    [SerializeField] GameObject detonatorGameObject;
    [SerializeField] Animator explodeDetonator;
    private bool wouldExplode;



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && GameStateManager.Instance.IsState(GameState.Normal))
        {
            wouldExplode = true;

            StartCoroutine(PlaySfxBeforeDeath());
        }
    }

    IEnumerator PlaySfxBeforeDeath()
    {
        if (wouldExplode)
        {
            wouldExplode = false; // make sure it only plays once

            if (AudioManager.instance != null)
            {
                if (AudioManager.instance.doorOpen != null)
                {
                    AudioManager.instance.PlaySFX(AudioManager.instance.explosion);
                }
            }
        }

        explodeDetonator.SetTrigger("explode");

        yield return new WaitForSeconds(1f);
        GameStateManager.Instance.SetState(GameState.Normal);
        PlayerHealth playerDeathInsta = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
        playerDeathInsta.PlayerInstaDeath();
        Destroy(detonatorGameObject);
    }
}
