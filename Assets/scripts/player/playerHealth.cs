using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private Image damageImage;
    [SerializeField] private float flashSpeed = 5f;
    [SerializeField] private float maxAlpha = 0.5f;

    private bool isFlashing;

    void Start()
    {
        // Make sure the image starts invisible
        Color c = damageImage.color;
        c.a = 0f;
        damageImage.color = c;
    }

    public void TriggerFlash()
    {
        Color c = damageImage.color;
        c.a = maxAlpha;              // make it visible when hit
        damageImage.color = c;
        isFlashing = true;
    }

    void Update()
    {
        if (isFlashing)
        {
            Color c = damageImage.color;
            c.a = Mathf.Lerp(c.a, 0f, flashSpeed * Time.deltaTime); // fade out
            damageImage.color = c;

            if (c.a <= 0.01f)
            {
                c.a = 0f;
                damageImage.color = c;
                isFlashing = false;
            }
        }
    }
}
