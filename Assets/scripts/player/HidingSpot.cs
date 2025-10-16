using UnityEngine;

public class HidingSpot : MonoBehaviour
{
    [SerializeField] private GameObject playerToHide;

    private bool canHide;
    private bool isHiding = false;


    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.E) && canHide)
        {
            isHiding = true;
            playerToHide.SetActive(false);
        }
        if (Input.GetKeyDown(KeyCode.Q) && isHiding)
        {
            isHiding = false;
            playerToHide.SetActive(true);
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            canHide = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            canHide = false;
        }
    }
}
