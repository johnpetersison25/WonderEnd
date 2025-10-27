using Unity.Cinemachine;
using UnityEngine;

public class Addon : MonoBehaviour
{
    [SerializeField] private bool addJumpForce = false;
    [SerializeField] private bool returnJumpForce = false;
    [Header("Player Reference")]
    [SerializeField] private Player player;
    [Header("Cinemachine Reference")]
    [SerializeField] private CinemachinePositionComposer composer;
    [Range(-1f, 1f)] public float newScreenX = 0.5f; // 0 = left, 1 = right
    [Range(-1f, 1f)] public float newScreenY = 0.5f; // 0 = bottom, 1 = top


    


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            if(addJumpForce)
            {
                player.AddJumpForce();
            }
        }

        if (collision.CompareTag("Player"))
        {
            if (returnJumpForce)
            {
                player.ReturnJumpForce();
            }
        }


        if (collision.CompareTag("Player") && composer != null)
        {
            composer.Composition.ScreenPosition = new Vector2(newScreenX, newScreenY);
        }
    }
}
