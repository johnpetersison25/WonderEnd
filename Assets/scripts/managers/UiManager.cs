using UnityEngine;

public class UiManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject playerPanel;


    void Start()
    {
        if(settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(playerPanel != null)
                playerPanel.SetActive(false);

            if (settingsPanel != null)
                settingsPanel.SetActive(true);
            Time.timeScale = 0;
        }
    }

    public void ReturnTimeAndUi()
    {
        if (playerPanel != null)
            playerPanel.SetActive(true);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        Time.timeScale = 1;
    }
}
