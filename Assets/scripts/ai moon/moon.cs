using UnityEngine;
using System.Collections;

public class MoonEye : MonoBehaviour
{
    [SerializeField] private float damageCooldown = 3f;
    [SerializeField] private Animator animator;

    public bool isEyeOpen = true;
    private Coroutine blinkRoutine;

    private void Start()
    {
        blinkRoutine = StartCoroutine(RandomEyeOpening());
    }

    public void PlayerWasSeen()
    {
        if (!isEyeOpen) return; // ignore if already reacting
        isEyeOpen = false;

        Debug.Log("Player Was Seen -> Closing Eye");
        animator.SetTrigger("eyeClose");

        // Stop blinking while reacting
        if (blinkRoutine != null)
            StopCoroutine(blinkRoutine);

        StartCoroutine(EyeOpeningAgain());
    }

    private IEnumerator EyeOpeningAgain()
    {
        float timer = damageCooldown;
        while (timer > 0)
        {
            Debug.Log("Eye reopening in: " + timer.ToString("F1") + " seconds");
            yield return new WaitForSeconds(1f);
            timer--;
        }

        Debug.Log("Opening Eye Again...");
        animator.SetTrigger("eyeOpen");
        yield return new WaitForSeconds(0.3f);
        isEyeOpen = true;

        // Resume random blinking after cooldown
        blinkRoutine = StartCoroutine(RandomEyeOpening());
    }

    private IEnumerator RandomEyeOpening()
    {
        while (true)
        {
            int randCloseEye = Random.Range(2, 5);
            int randOpenEye = Random.Range(2, 5);

            yield return new WaitForSeconds(randCloseEye);
            animator.SetTrigger("eyeClose");
            Debug.Log("close eyes for " + randCloseEye + " sec");
            isEyeOpen = false;

            yield return new WaitForSeconds(randOpenEye);
            animator.SetTrigger("eyeOpen");
            Debug.Log("open eyes in " + randOpenEye + " sec");
            yield return new WaitForSeconds(0.3f);
            isEyeOpen = true;
        }
    }
}
