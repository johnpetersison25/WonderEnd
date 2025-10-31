using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GrasperGrab : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject grabPanel;
    [SerializeField] private Button resistButton;
    [SerializeField] private Image resistFill;

    [Header("Settings")]
    [SerializeField] private float maxTime = 5f;
    [SerializeField] private float pressPower = 0.1f;
    [SerializeField] private Grasper grasper;

    private float timer;
    private float progress;
    private bool isActive;
    private bool playerResist = false;

    private EventStarter eventStarter;



    void Start()
    {
        eventStarter = GetComponent<EventStarter>();

        grabPanel.SetActive(false);
        resistButton.onClick.AddListener(OnResistPress);
    }

    void Update()
    {
        if (!isActive) return;

        timer -= Time.deltaTime;
        resistFill.fillAmount = progress;

        if (progress >= 1f)
        {
            Success();
        }
        else if (timer <= 0)
        {
            Fail();
        }
    }

//==================================================================================================================================================================
    
    void OnResistPress()
    {
        if (isActive)
        {
            progress += pressPower;
        }
    }

    void Success()
    {
        grabPanel.SetActive(false);
        isActive = false;
        playerResist = true;
        grasper.PlayerSuccessResistingOnGrabbing();
        GameStateManager.Instance.SetState(GameState.Normal);

        eventStarter.DisableEvent();

        if (playerResist)
        {
            playerResist = false; // make sure it only plays once

            if (AudioManager.instance != null)
            {
                int rand = UnityEngine.Random.Range(0, 2);
                AudioClip clipToPlay = (rand == 0) ? AudioManager.instance.zombie3 : AudioManager.instance.zombie4;

                if (clipToPlay != null)
                {
                    AudioManager.instance.PlaySFX(clipToPlay);
                }
            }
        }
    }

//==================================================================================================================================================================
    
    public void StartGrab()
    {
        grabPanel.SetActive(true);
        progress = 0;
        timer = maxTime;
        resistFill.fillAmount = 0;
        isActive = true;
        grasper.PlayerWasGrabbed();
        GameStateManager.Instance.SetState(GameState.PlayerWasGrabbedByGrasper);

        eventStarter.EnableEvent();
    }

    public void Fail()
    {
        grabPanel.SetActive(false);
        isActive = false;

        PlayerHealth playerDeathInsta = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
        playerDeathInsta.PlayerInstaDeath();

        GameStateManager.Instance.SetState(GameState.Normal);
    }
}
