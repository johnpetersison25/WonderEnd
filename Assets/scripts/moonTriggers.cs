using UnityEngine;
using System.Collections;

public class MoonTrigger : MonoBehaviour
{

    [SerializeField] private MoonEye muni;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && muni.isEyeOpen == true)
        {
            collision.GetComponent<PlayerHealth>()?.TriggerFlash();
            muni.PlayerWasSeen();
        }
    }
}
