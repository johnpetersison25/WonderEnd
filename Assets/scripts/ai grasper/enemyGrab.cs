using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class enemyGrab : MonoBehaviour
{
    [Header("UI References")]
    public GameObject grabPanel;
    public Button resistButton;
    public Image resistFill;

    [Header("Settings")]
    public float maxTime = 5f;
    public float pressPower = 0.1f;

    [Header("Events")]
    public UnityEvent OnResistSuccess;
    public UnityEvent OnResistFail;

    private float timer;
    private float progress;
    private bool isActive;

    void Start()
    {
        grabPanel.SetActive(false);
        resistButton.onClick.AddListener(OnResistPress);
    }

    public void StartGrab()
    {
        grabPanel.SetActive(true);
        progress = 0;
        timer = maxTime;
        resistFill.fillAmount = 0;
        isActive = true;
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
        OnResistSuccess?.Invoke();
    }

    public void Fail()
    {
        grabPanel.SetActive(false);
        isActive = false;
        OnResistFail?.Invoke();
        Time.timeScale = 0;
    }
}
