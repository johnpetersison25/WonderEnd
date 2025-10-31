using UnityEngine;

public class GrasperDamageRange : MonoBehaviour
{
    [SerializeField] private GrasperGrab grasperGrab;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && GameStateManager.Instance.IsState(GameState.Normal))
        {
            grasperGrab.StartGrab();
        }
    }
}
