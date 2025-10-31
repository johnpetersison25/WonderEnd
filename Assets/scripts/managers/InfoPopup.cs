using UnityEngine;
using TMPro;
using System.Collections;

public class InfoPopup : MonoBehaviour
{
    [Header("Info Settings")]
    [SerializeField] private TMP_Text infoTextUI;
    public string infoText = "Door is locked.";

    [Header("For 2nd Text")]
    public string secondTextInfo = "Door is locked. You need a key";
    public bool Use2ndText = false;

    private bool playerIsHiding = false;




    void Start()
    {
        infoTextUI.gameObject.SetActive(false);
    }


    private void Update()
    {
        if(Use2ndText && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(TextUpdateForBrokeDoor());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ShowInfo();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            HideInfo();
        }
    }

    public void ShowInfo()
    {
        infoTextUI.text = infoText;
        infoTextUI.gameObject.SetActive(true);
    }

    public void HideInfo()
    {
        infoTextUI.gameObject.SetActive(false);
    }

    public void UpdateText()
    {
        infoTextUI.text = infoText;
    }


    IEnumerator TextUpdateForBrokeDoor()
    {
        infoTextUI.text = secondTextInfo;
        yield return new WaitForSeconds(2);
        infoTextUI.text = infoText;
    }

//================================================================================================================================================================
// for hiding only

    public void HidePlayerWithInfoText()
    {
        playerIsHiding = true;
        infoTextUI.text = infoText;
        infoTextUI.gameObject.SetActive(true);
    }

    public void UnHidePlayerWithInfoText()
    {
        if(playerIsHiding)
        {
            playerIsHiding = false;
            infoTextUI.text = infoText;
            infoTextUI.gameObject.SetActive(true);
        }
    }
}
