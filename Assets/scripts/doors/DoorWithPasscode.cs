using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DoorWithPasscode : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject realDoor;
    [SerializeField] private TMP_InputField passcodeInput;
    [SerializeField] private string correctPasscode = "1234";

    private bool canEnterPasscode = false;


    private void Start()
    {
        passcodeInput.gameObject.SetActive(false);
        realDoor.SetActive(false);
    }

    private void Update()
    {
        if (canEnterPasscode && Input.GetKeyDown(KeyCode.E))
        {
            // Open input panel
            passcodeInput.gameObject.SetActive(true);
            passcodeInput.text = "";
            passcodeInput.ActivateInputField();
        }

        // ✅ Press Enter to submit passcode
        if (passcodeInput.gameObject.activeSelf && Input.GetKeyDown(KeyCode.Return))
        {
            CheckPasscode();
        }
    }

    // Called when player submits passcode (hook this to a button)
    private void CheckPasscode()
    {
        if (passcodeInput.text == correctPasscode)
        {
            Debug.Log("Passcode correct!");
            passcodeInput.gameObject.SetActive(false);
            realDoor.SetActive(true);
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Wrong passcode!");
            passcodeInput.text = "";
            passcodeInput.ActivateInputField();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            canEnterPasscode = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            canEnterPasscode = false;
            passcodeInput.gameObject.SetActive(false);
        }
    }
}
