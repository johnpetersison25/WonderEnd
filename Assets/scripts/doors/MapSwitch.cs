using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class MapSwitchConfiner : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private CinemachineCamera vCam;
    [SerializeField] private Collider2D newConfiner;

    [Header("Teleport Settings")]
    [SerializeField] private Transform teleportDestination;

    [Header("Interaction Settings")]
    [SerializeField] private KeyCode interactKey;

    [Header("Enemy Access Settings")]
    [SerializeField] private bool allowEnemyAccess = true;

    [Header("Transition Animator Reference")]
    [SerializeField] private Animator transition;

    private bool playerInRange = false;
    private bool enemyInRange = false;
    private bool isTransitioning = false;
    private bool playSfx;




    private void Update()
    {
        if (playerInRange && isTransitioning == false)
        {
            if ((interactKey != KeyCode.None && Input.GetKeyDown(interactKey)) || (interactKey == KeyCode.None))
            {
                UseDoor();
            }
        }
    }

    //================================================================================================================================================================

    private void UseDoor()
    {
        // Check if GameStateManager instance exists
        if (GameStateManager.Instance != null && !isTransitioning && GameStateManager.Instance.IsState(GameState.Normal))
        {
            GameStateManager.Instance.SetState(GameState.ChangingMap);
            StartCoroutine(FadeInFadeOut());
        }
    }

    //================================================================================================================================================================

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;

        if (other.CompareTag("Enemy"))
        {
            enemyInRange = true;

            if (allowEnemyAccess)
                StartCoroutine(EnemyUseDoor());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;

        if (other.CompareTag("Enemy"))
            enemyInRange = false;
    }

//================================================================================================================================================================

    IEnumerator EnemyUseDoor()
    {
        yield return new WaitForSeconds(3);

        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");

        if (enemyInRange && enemy != null)
        {
            enemy.transform.position = teleportDestination.position;
        }
    }


    IEnumerator FadeInFadeOut()
    {
        isTransitioning = true;

        if (transition != null)
            transition.SetTrigger("FadeIn");

        playSfx = true;
        if (playSfx)
        {
            playSfx = false; // make sure it only plays once

            if (AudioManager.instance != null && AudioManager.instance.doorOpen != null)
            {
                AudioManager.instance.PlaySFX(AudioManager.instance.doorOpen);
            }
        }

        // --------- Disable enemy scripts safely ---------
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            var grasper = enemy.GetComponent<Grasper>();
            if (grasper != null) grasper.enabled = false;

            var grasperGrab = enemy.GetComponent<GrasperGrab>();
            if (grasperGrab != null) grasperGrab.enabled = false;

            var detonator = enemy.GetComponent<Detonator>();
            if (detonator != null) detonator.enabled = false;

            var detonatorRange = enemy.GetComponent<DetonatorInstaDeathRange>();
            if (detonatorRange != null) detonatorRange.enabled = false;

            // Optional: stop Rigidbody movement
            var rb = enemy.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
        }

        yield return new WaitForSeconds(0.3f);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && teleportDestination != null)
            player.transform.position = teleportDestination.position;

        var confiner = vCam.GetComponent<CinemachineConfiner2D>();
        if (confiner != null && newConfiner != null)
        {
            confiner.BoundingShape2D = newConfiner;
            confiner.InvalidateBoundingShapeCache();
        }

        yield return new WaitForSeconds(0.5f);

        if (transition != null)
            transition.SetTrigger("FadeOut");

        isTransitioning = false;
        GameStateManager.Instance.SetState(GameState.Normal);

        yield return new WaitForSeconds(1f);

        // --------- Re-enable enemy scripts safely ---------
        foreach (GameObject enemy in enemies)
        {
            var grasper = enemy.GetComponent<Grasper>();
            if (grasper != null) grasper.enabled = true;

            var grasperGrab = enemy.GetComponent<GrasperGrab>();
            if (grasperGrab != null) grasperGrab.enabled = true;

            var detonator = enemy.GetComponent<Detonator>();
            if (detonator != null) detonator.enabled = true;

            var detonatorRange = enemy.GetComponent<DetonatorInstaDeathRange>();
            if (detonatorRange != null) detonatorRange.enabled = true;
        }
    }
}
