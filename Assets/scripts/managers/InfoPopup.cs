using UnityEngine;
using TMPro;

public class InfoPopup : MonoBehaviour
{
    [Header("Info Settings")]
    [SerializeField] private string infoText = "Door is locked."; // Editable in Inspector
    [SerializeField] private TMP_Text infoTextUI; // TMP Text UI element

    private bool canShowInfo = false;

    private void Start()
    {
        infoTextUI.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (canShowInfo && Input.GetKeyDown(KeyCode.E))
        {
            infoTextUI.gameObject.SetActive(true);
            infoTextUI.text = infoText;
            
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            canShowInfo = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            canShowInfo = false;
            infoTextUI.gameObject.SetActive(false);
        }
    }
}
