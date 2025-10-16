using UnityEngine;
using UnityEngine.Events;

public class Key : MonoBehaviour
{
    [SerializeField] GameObject realDoor;

    [Header("START")]
    [SerializeField] UnityEvent toEnable;
    [Header("ENDING")]
    [SerializeField] UnityEvent toDisable;

    private bool keyClaimed = false;


    private void Start()
    {
        realDoor.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            SimpleDoorConfiner.playerHasKey = true;
            keyClaimed = true;
            toEnable.Invoke();
            toDisable.Invoke();


            Destroy(gameObject);
        }
    }
}
