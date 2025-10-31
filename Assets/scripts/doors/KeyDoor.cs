using System.Collections;
using UnityEngine;

public class KeyDoor : MonoBehaviour
{
    public enum ObjectType { Key, Door }
    [SerializeField] private ObjectType objectType;
    [SerializeField] private GameObject realDoor;

    public static bool playerHasKey = false;
    private bool isPlayerNearby = false;
    private bool playSfx = false;

    InfoPopup popUpTxt;


    void Start()
    {
        if (objectType == ObjectType.Key)
        {
            playerHasKey = false;
        }

        popUpTxt = GetComponent<InfoPopup>();

        if (objectType == ObjectType.Door && realDoor != null)
        {
            realDoor.SetActive(false);
        }
    }

    void Update()
    {
        if (isPlayerNearby && objectType == ObjectType.Door && Input.GetKeyDown(KeyCode.E))
        {
            playSfx = true;

            if (playerHasKey)
            {
                playSfx = true;
                if (playSfx)
                {
                    playSfx = false; // make sure it only plays once

                    if (AudioManager.instance != null)
                    {
                        if (AudioManager.instance.doorOpen != null)
                        {
                            AudioManager.instance.PlaySFX(AudioManager.instance.doorUnlock);
                        }
                    }
                }


                Debug.Log("Door opened!");
                realDoor.SetActive(true);
                playerHasKey = false;
                //sounds
                Destroy(gameObject);
            }
            else
            {
                if (playSfx)
                {
                    playSfx = false; // make sure it only plays once

                    if (AudioManager.instance != null)
                    {
                        if (AudioManager.instance.doorOpen != null)
                        {
                            AudioManager.instance.PlaySFX(AudioManager.instance.doorLock);
                        }
                    }
                }

                if(popUpTxt != null)
                {
                    popUpTxt.infoText = "Door is locked";
                    popUpTxt.ShowInfo();
                }
            }
        }
    }

//================================================================================================================================================================

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = true;

            if (objectType == ObjectType.Key)
            {
                playSfx = true;
                if (playSfx)
                {
                    playSfx = false; // make sure it only plays once

                    if (AudioManager.instance != null)
                    {
                        if (AudioManager.instance.doorOpen != null)
                        {
                            AudioManager.instance.PlaySFX(AudioManager.instance.pickUp);
                        }
                    }
                }

                Debug.Log("Picked up key!");
                playerHasKey = true;
                Destroy(gameObject);
            }
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = false;

            if (popUpTxt != null)
            {
                popUpTxt.infoText = "Press \" E \"";
                popUpTxt.UpdateText();
            }
        }
    }
}
