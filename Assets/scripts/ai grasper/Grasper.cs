using UnityEngine;

public class testo : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    Rigidbody2D rb;
    Vector2 moveDirection;
    float timer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            NPCRandomDirection();
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveDirection.x * speed, rb.linearVelocity.y);
    }

    void NPCRandomDirection()
    {
        int dir = Random.Range(1, 4);

        switch (dir)
        {
            case 1: moveDirection = Vector2.left; Debug.Log("moving left"); break;
            case 2: moveDirection = Vector2.right; Debug.Log("moving right"); break;
            case 3: moveDirection = Vector2.zero; Debug.Log("not moving"); break;
        }

        timer = Random.Range(1f, 3f);
    }


}
