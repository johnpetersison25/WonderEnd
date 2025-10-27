using UnityEngine;

public class HidingSpot : MonoBehaviour
{
    [SerializeField] private GameObject playerToHide;
    [SerializeField] private Player player;

    private bool canHide;
    private bool isHiding = false;

    InfoPopup popUpTxt;

    private void Start()
    {
        popUpTxt = GetComponent<InfoPopup>();
    }


    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.E) && canHide)
        {
            isHiding = true;
            player.StopAllPlayerMovement();
            player.ChangePlayerTagToHide();
            popUpTxt.infoText = "Press \" F \" to Unhide";
            popUpTxt.UpdateText();
        }
        if (Input.GetKeyDown(KeyCode.Q) && isHiding)
        {
            isHiding = false;
            player.ReturnAllPlayerMovements();
            player.ReturnPlayerTagToUnHide();
            popUpTxt.infoText = "Press \" E \" to Hide";
            popUpTxt.UpdateText();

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
