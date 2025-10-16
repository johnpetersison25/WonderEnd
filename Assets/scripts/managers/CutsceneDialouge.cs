using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class CutsceneDialouge : MonoBehaviour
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
    [SerializeField] private UnityEvent OnDialogueStart;
    [SerializeField] private UnityEvent OnDialogueEnd;

    private int index = 0;
    private bool isTyping = false;
    private bool playerIsClose = false;
    private bool dialogueStarted = false; // 👈 added to avoid repeating start

    void Start()
    {
        dialogueText.text = "";
        dialoguePanel.SetActive(false);
    }

    void Update()
    {
        // 👇 Keep only the E key handling for skipping or moving to next line
        if (Input.GetKeyDown(KeyCode.E) && playerIsClose && dialogueStarted)
        {
            if (!isTyping && dialogueText.text == dialogue[index])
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
        dialogueStarted = false;
        OnDialogueEnd.Invoke();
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
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsClose = true;

            // 👇 Start dialogue automatically (instead of pressing E)
            if (!dialogueStarted)
            {
                dialogueStarted = true;
                dialoguePanel.SetActive(true);
                OnDialogueStart.Invoke();
                StartCoroutine(Typing());
            }
        }
    }
}
