using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class SimpleDoorConfiner : MonoBehaviour
{
    [Header("Camera Settings")]
    public CinemachineCamera vCam;      // assign your virtual camera here
    public Collider2D newConfiner;      // assign the confiner collider for this area

    [Header("Teleport Settings")]
    public Transform teleportDestination;      // where the player should appear after entering this door

    [Header("Interaction Settings")]
    public KeyCode interactKey;    // key to press to use the door
    private bool playerInRange = false;        // check if player is in trigger
    private bool enemyInRange = false;
    private bool keycodeNone = false;

    // ✅ Added this
    [Header("Door Lock Settings")]
    public bool isLocked = false;              // toggle in inspector if door is locked
    public static bool playerHasKey = false;          // set true when player gets the key

    private void Update()
    {
        if(interactKey == KeyCode.None)
        {
            keycodeNone = true;
        }


        // When player is in range and presses E
        if (playerInRange && Input.GetKeyDown(interactKey) || playerInRange && keycodeNone)
        {
            // ✅ Added this condition for locked door
            if (isLocked)
            {
                if (playerHasKey)
                {
                    UseLockedDoor(); // player has key, unlock and teleport
                    playerHasKey = false;
                }
                else
                {
                    Debug.Log("The door is locked. You need a key.");
                }
            }
            else
            {
                UseDoor(); // original function for normal doors
            }
        }
    }

    private void UseDoor()
    {
        // Find the player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("Door: No player with tag 'Player' found!");
            return;
        }

        // Get the confiner from the virtual camera
        var confiner = vCam.GetComponent<CinemachineConfiner2D>();

        if (confiner != null && newConfiner != null)
        {
            // Change the camera confiner to the new area
            confiner.BoundingShape2D = newConfiner;

            // Refresh Cinemachine so the new confiner takes effect
            confiner.InvalidateBoundingShapeCache();

            Debug.Log("Door: Changed confiner to " + newConfiner.name);
        }
        else
        {
            Debug.LogWarning("Door: Missing confiner or virtual camera!");
        }

        // ✅ Teleport player to new location
        if (teleportDestination != null)
        {
            player.transform.position = teleportDestination.position;
            Debug.Log("Player teleported to " + teleportDestination.name);
        }
        else
        {
            Debug.LogWarning("Door: Missing teleport destination!");
        }
    }

    // ✅ Added this method for locked doors
    private void UseLockedDoor()
    {
        Debug.Log("You used the key to unlock the door!");
        isLocked = false; // unlock it after using key
        UseDoor();        // then just call the original UseDoor() function
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;

        if (other.CompareTag("Enemy"))
        {
            enemyInRange = true;
            StartCoroutine(TeleportEnemyIfStay());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;

        if (other.CompareTag("Enemy"))
        {
            enemyInRange = false;
        }
    }

    IEnumerator TeleportEnemyIfStay()
    {
        yield return new WaitForSeconds(5);

        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");

        if (enemyInRange && enemy != null)
        {
            enemy.transform.position = teleportDestination.position;
            Debug.Log($"{enemy.name} teleported to {teleportDestination.name}");
        }
        else
        {
            Debug.Log("Enemy left before teleporting.");
        }
    }
}
