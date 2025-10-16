using UnityEngine;

public class KeyDoor : MonoBehaviour
{
    public enum ObjectType { Key, Door }
    [SerializeField] private ObjectType objectType;

    [Header("Door Settings (if Door)")]
    [SerializeField] private GameObject realDoor;

    private static bool playerHasKey = false;
    private bool isPlayerNearby = false;

    private void Start()
    {
        if (objectType == ObjectType.Door && realDoor != null)
        {
            realDoor.SetActive(false);
        }
    }

    private void Update()
    {
        if (isPlayerNearby && objectType == ObjectType.Door && Input.GetKeyDown(KeyCode.E))
        {
            if (playerHasKey)
            {
                Debug.Log("Door opened!");
                realDoor.SetActive(true);
                Destroy(gameObject); // removes door placeholder
            }
            else
            {
                Debug.Log("Door is locked. You need a key.");
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        isPlayerNearby = true;

        if (objectType == ObjectType.Key)
        {
            Debug.Log("Picked up key!");
            playerHasKey = true;
            Destroy(gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = false;
        }
    }
}
