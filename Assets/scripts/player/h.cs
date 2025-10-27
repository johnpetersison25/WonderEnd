using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class h : MonoBehaviour
{
    [SerializeField] private float flashSpeed = 5f;
    [SerializeField] private float maxAlpha = 0.5f;
    [SerializeField] private Image damageEffectImage;
    [SerializeField] private TMP_Text playerHealthTxt;
    [SerializeField] GameObject gameOverPanel;

    private bool isFlashing;
    public float playerHealth = 3;
    public float time = 5f;

    void Start()
    {
       

        playerHealthTxt.text = playerHealth.ToString();
        gameOverPanel.SetActive(false);

        Color c = damageEffectImage.color;
        c.a = 0f;
        damageEffectImage.color = c;
    }

    void Update()
    {
        if (playerHealth <= 0)
        {

            StartCoroutine(timer());
        }


        if (isFlashing)
        {
            Color c = damageEffectImage.color;
            c.a = Mathf.Lerp(c.a, 0f, flashSpeed * Time.deltaTime); // fade out
            damageEffectImage.color = c;

            if (c.a <= 0.01f)
            {
                c.a = 0f;
                damageEffectImage.color = c;
                isFlashing = false;
            }
        }
    }


    [ContextMenu("flash")]
    public void TriggerFlash()
    {
        Color c = damageEffectImage.color;
        c.a = maxAlpha;
        damageEffectImage.color = c;
        isFlashing = true;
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
        playerHealth -= 3;
    }


    IEnumerator timer()
    {
        TriggerFlash();
        Debug.Log("flash trigger kase 0 health na");

        yield return new WaitForSeconds(time);
        gameOverPanel.SetActive(true);

        Destroy(gameObject);
    }
}
