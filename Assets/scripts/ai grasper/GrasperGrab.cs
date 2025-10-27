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
        grasper.PlayerSuccessResistingOnGrabbing();

        eventStarter.DisableEvent();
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

        eventStarter.EnableEvent();
    }

    public void Fail()
    {
        grabPanel.SetActive(false);
        isActive = false;


        PlayerHealth playerDeathInsta = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
        playerDeathInsta.PlayerInstaDeath();
    }
}
