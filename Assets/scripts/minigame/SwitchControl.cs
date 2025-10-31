using System.Collections;
using UnityEngine;

public class SwitchPuzzle : MonoBehaviour
{
    [Header("Switch Settings")]
    public int switchOrder;                      // For each switch
    public SwitchPuzzle[] switches;              // Assign all switches to each one
    public SpriteRenderer sr;                    // Auto-assigned
    public bool isActivated = false;

    [Header("Puzzle Object")]
    [SerializeField] private GameObject[] objectToDestroy; // ✅ Destroy this when puzzle is complete
    [SerializeField] private GameObject toOntrigger;


    private static int currentStep = 0;          // Tracks progress across all switches
    private bool puzzleComplete = false;  // Only complete once
    private bool playerNearby = false;
    private bool canPress = true;
    private bool playSfx;

    private void Start()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();

        // Sort all switches based on their order
        if (switches != null && switches.Length > 0)
        {
            System.Array.Sort(switches, (a, b) => a.switchOrder.CompareTo(b.switchOrder));
        }

        toOntrigger.SetActive(false);
    }

    private void Update()
    {
        if (puzzleComplete) return; // Stop input after completion

        if (playerNearby && !isActivated && canPress && Input.GetKeyDown(KeyCode.E))
        {
            canPress = false;
            PressSwitch();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            canPress = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            canPress = true;
        }
    }

    private void PressSwitch()
    {
        if (puzzleComplete) return;

        if (switchOrder == currentStep + 1)
        {
            Activate();
            currentStep++;

            if (currentStep >= switches.Length)
            {
                CompletePuzzle();
            }
        }
        else
        {
            Debug.Log("❌ Wrong order! Puzzle reset.");
            ResetPuzzle();
        }
    }

    private void Activate()
    {
        isActivated = true;
        sr.color = Color.green;

        playSfx = true;
        if (playSfx)
        {
            playSfx = false; // make sure it only plays once

            if (AudioManager.instance != null)
            {
                if (AudioManager.instance.doorOpen != null)
                {
                    AudioManager.instance.PlaySFX(AudioManager.instance.select);
                }
            }
        }
    }

    private void ResetPuzzle()
    {
        currentStep = 0;
        foreach (var sw in switches)
        {
            sw.isActivated = false;
            sw.sr.color = Color.white;
            sw.canPress = true;
        }

        playSfx = true;
        if (playSfx)
        {
            playSfx = false; // make sure it only plays once

            if (AudioManager.instance != null)
            {
                if (AudioManager.instance.doorOpen != null)
                {
                    AudioManager.instance.PlaySFX(AudioManager.instance.warning);
                }
            }
        }
    }

    private void CompletePuzzle()
    {
        StartCoroutine(toDestroy());
    }

    IEnumerator toDestroy()
    {
        puzzleComplete = true;
        Debug.Log("✅ Puzzle complete! All switches correct.");
        playSfx = true;
        if (playSfx)
        {
            playSfx = false; // make sure it only plays once

            if (AudioManager.instance != null)
            {
                if (AudioManager.instance.doorOpen != null)
                {
                    AudioManager.instance.PlaySFX(AudioManager.instance.minigameWin);
                }
            }
        }

        // Change all switches to yellow
        foreach (var sw in switches)
        {
            sw.sr.color = Color.yellow;
        }

        yield return new WaitForSeconds(3);

        toOntrigger.SetActive(true);

        yield return new WaitForSeconds(1f);

        // ✅ Destroy the assigned object
        if (objectToDestroy != null)
        {
            for (int i = 0; i < 5; i++)
            {
                Destroy(objectToDestroy[i]);
            }
        }
    }
}
