using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    
    [SerializeField] private TMP_Text playerHealthTxt;
    [SerializeField] GameObject gameOverPanel;
    

    public float playerHealth = 3;
    private bool isDead = false;
    private bool isDamage;

    void Start()
    {
        playerHealthTxt.text = playerHealth.ToString();
        gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (playerHealth <= 0 && !isDead)
        {
            isDead = true;

            GameObject playerPanel = GameObject.Find("Player Panel");
            if(playerPanel != null)
                playerPanel.SetActive(false);

            UiManager uiEscapeKeyDiable = GameObject.FindAnyObjectByType<UiManager>().GetComponent<UiManager>();
            if (uiEscapeKeyDiable != null)
                uiEscapeKeyDiable.enabled = false;
            
            StartCoroutine(timer());  
        }
    }


    [ContextMenu("flash")]
    public void TriggerFlash()
    {

        Animator animator = GameObject.FindWithTag("DamageEffect").GetComponent<Animator>();
        animator.SetTrigger("dmg");
        isDamage = true;

        if (isDamage)
        {
            isDamage = false; // make sure it only plays once

            if (AudioManager.instance != null)
            {
                if (AudioManager.instance.doorOpen != null)
                {
                    AudioManager.instance.PlaySFX(AudioManager.instance.impact);
                }
            }
        }
    }

    [ContextMenu("player dmg")]
    public void PlayerDamage()
    {
        playerHealth--;
        playerHealthTxt.text = playerHealth.ToString();
        TriggerFlash();
    }

    [ContextMenu("insta death")]
    public void PlayerInstaDeath()
    {
        playerHealth = 0;
        Debug.Log("iNSTA DEATH");
    }

    
    IEnumerator timer()
    {
        TriggerFlash();
        Debug.Log("flash trigger kase 0 health na");

        yield return new WaitForSeconds(0.1f);
        gameOverPanel.SetActive(true);

        Destroy(gameObject);
    }
}
