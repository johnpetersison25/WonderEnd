using UnityEngine;

public class MoonFollow : MonoBehaviour
{
    [SerializeField] private Transform target; // your player or camera
    [SerializeField] private float followSpeed = 0.2f; // how smoothly it follows
    [SerializeField] private float xOffset = 5f; // distance between player and moon
    [SerializeField] private float driftAmount = 0.2f; // how fast moon drifts opposite of player

    private void LateUpdate()
    {
        if (target == null) return;

        // Follow in same direction as the player
        Vector3 targetPos = new Vector3(target.position.x + xOffset, transform.position.y, transform.position.z);

        // Smooth movement
        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);

        // 👇 ADD THIS 👇
        float playerMove = Input.GetAxisRaw("Horizontal");

        if (playerMove > 0) // player moving right → moon slowly goes left
            transform.position += Vector3.left * driftAmount * Time.deltaTime;
        else if (playerMove < 0) // player moving left → moon slowly goes right
            transform.position += Vector3.right * driftAmount * Time.deltaTime;
    }
}
