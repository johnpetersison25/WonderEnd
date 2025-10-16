using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class NPC : MonoBehaviour
{
    [Header("Dialogue Settings")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private string[] dialogue;
    [SerializeField] private float wordSpeed = 0.05f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip typingClip;

    [Header("Events")]
    [SerializeField] private UnityEvent OnDialogueStart; // 👈 These will appear in the Inspector
    [SerializeField] private UnityEvent OnDialogueEnd;

    [Header("Other Events")]
    [SerializeField] private UnityEvent OnStart; // 👈 These will appear in the Inspector
    [SerializeField] private UnityEvent OnEnd;

    private int index = 0;
    private bool isTyping = false;
    private bool playerIsClose = false;

    void Start()
    {
        dialogueText.text = "";
        dialoguePanel.SetActive(false);

        OnStart.Invoke();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && playerIsClose)
        {
            if (!dialoguePanel.activeInHierarchy)
            {
                dialoguePanel.SetActive(true);
                OnDialogueStart.Invoke(); // 🧠 triggers the event
                StartCoroutine(Typing());
            }
            else if (!isTyping && dialogueText.text == dialogue[index])
            {
                NextLine();
            }
            else if (isTyping)
            {
                StopAllCoroutines();
                dialogueText.text = dialogue[index];
                isTyping = false;
            }
        }
    }

    public void RemoveText()
    {
        dialogueText.text = "";
        index = 0;
        dialoguePanel.SetActive(false);
        isTyping = false;
        OnDialogueEnd.Invoke(); // ✅ triggers event when dialogue ends
        OnEnd.Invoke();
    }

    IEnumerator Typing()
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in dialogue[index].ToCharArray())
        {
            dialogueText.text += letter;
            audioSource.PlayOneShot(typingClip);
            yield return new WaitForSeconds(wordSpeed);
        }

        isTyping = false;
    }

    public void NextLine()
    {
        if (index < dialogue.Length - 1)
        {
            index++;
            StartCoroutine(Typing());
        }
        else
        {
            RemoveText();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerIsClose = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsClose = false;
        }
    }
}

