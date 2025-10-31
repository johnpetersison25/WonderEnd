using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class CutsceneDialouge : MonoBehaviour
{
    [Header("Dialogue Settings")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private string[] dialogue;
    [SerializeField] private string[] speakerNames;
    [SerializeField] private float wordSpeed = 0.05f;
    [SerializeField] private float timeToStartDialouge = 1f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip typingClip;

    EventStarter eventStarter;
    
    private int index = 0;
    private bool isTyping = false;
    private bool playerIsClose = false;
    private bool dialogueStarted = false;
    private bool isPlayingSound = false;



    void Start()
    {
        eventStarter = GetComponent<EventStarter>();

        dialogueText.text = "";
        dialoguePanel.SetActive(false);
    }

    void Update()
    {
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

//================================================================================================================================================================

    public void RemoveText()
    {
        dialogueText.text = "";
        index = 0;
        dialoguePanel.SetActive(false);
        isTyping = false;
        dialogueStarted = false;
        if (eventStarter != null)
            eventStarter.DisableEvent();   //event end
    }

//================================================================================================================================================================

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

//================================================================================================================================================================

    IEnumerator Typing()
    {
        isTyping = true;
        dialogueText.text = "";

        if (index < speakerNames.Length)
            nameText.text = speakerNames[index];

        foreach (char letter in dialogue[index].ToCharArray())
        {
            dialogueText.text += letter;

            isPlayingSound = true;
            if (isPlayingSound)
            {
                isPlayingSound = false; // make sure it only plays once

                if (AudioManager.instance != null)
                {
                    if (AudioManager.instance.doorOpen != null)
                    {
                        AudioManager.instance.PlaySFX(AudioManager.instance.dialougeVoice);
                    }
                }
            }

            yield return new WaitForSeconds(wordSpeed);
        }

        isTyping = false;
    }

//================================================================================================================================================================

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsClose = true;
            StartCoroutine(StartCutsceneDialouge());
        }
    }


    IEnumerator StartCutsceneDialouge()
    {
        yield return new WaitForSeconds(timeToStartDialouge);

        if (!dialogueStarted)
        {
            dialogueStarted = true;
            dialoguePanel.SetActive(true);
            if (eventStarter != null)
                eventStarter.EnableEvent();   //event start
            StartCoroutine(Typing());
        }
    }
}
