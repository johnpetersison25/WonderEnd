using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class FriendNPC : MonoBehaviour
{
    [Header("Dialogue Ui")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [Header("Dialogue Settings")]
    [SerializeField] private string speakerName;
    [SerializeField] private string[] dialogue;
    [SerializeField] private float wordSpeed = 0.05f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip typingClip;

    EventStarter eventStarter;
    InfoPopup popUpTxt;

    private int index = 0;
    private bool isTyping = false;
    private bool playerIsClose = false;
    private bool isPlayingSound;



    void Start()
    {
        eventStarter = GetComponent<EventStarter>();
        popUpTxt = GetComponent<InfoPopup>();

        dialogueText.text = "";
        dialoguePanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && playerIsClose)
        {
            if (!dialoguePanel.activeInHierarchy)
            {
                dialoguePanel.SetActive(true);

                    popUpTxt?.HideInfo();

                if(eventStarter != null)
                    eventStarter.EnableEvent();   //event start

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

//================================================================================================================================================================

    public void RemoveText()
    {
        dialogueText.text = "";
        index = 0;
        dialoguePanel.SetActive(false);
        isTyping = false;

        popUpTxt?.ShowInfo();

        if (eventStarter != null)
            eventStarter.DisableEvent();   //event end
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

//================================================================================================================================================================

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerIsClose = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerIsClose = false;
    }

//================================================================================================================================================================
    
    IEnumerator Typing()
    {
        isTyping = true;
        dialogueText.text = "";

        if(nameText != null)
            nameText.text = speakerName;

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
}

