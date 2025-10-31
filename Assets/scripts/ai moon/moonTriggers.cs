using UnityEngine;
using System.Collections;

public class MoonTrigger : MonoBehaviour
{
    [SerializeField] private MoonEye muni;
    private bool playerWasSeen = false;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && muni.isEyeOpen == true)
        {
            playerWasSeen = true;

            if (playerWasSeen)
            {
                playerWasSeen = false; // make sure it only plays once

                if (AudioManager.instance != null)
                {
                    if (AudioManager.instance.doorOpen != null)
                    {
                        AudioManager.instance.PlaySFX(AudioManager.instance.moonImpact);
                    }
                }
            }

            collision.GetComponent<PlayerHealth>()?.PlayerDamage();
            muni.PlayerWasSeen();
        }
    }
}
