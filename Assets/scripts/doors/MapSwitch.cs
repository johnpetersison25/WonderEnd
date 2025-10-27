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
        if (isTransitioning == false)
        {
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
    }
}
