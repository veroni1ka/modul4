using UnityEngine;

public class Collectable : MonoBehaviour
{
    public float fallSpeed = 4f;
    public float killY = -10f;   
    public float killX = 14f;    

    private Rigidbody2D rb;
    private Vector2 direction = Vector2.down;   // level 1: down, level 2: set by the spawner

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    void Start()
    {
        rb.linearVelocity = direction * fallSpeed;
    }

    public void SetSpeed(float newSpeed)
    {
        fallSpeed = newSpeed;
        rb.linearVelocity = direction * fallSpeed;
    }

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection;
        rb.linearVelocity = direction * fallSpeed;
    }

    void Update()
    {
        // below the level = dodged (level 1)
        if (transform.position.y < killY)
            Destroy(gameObject);

        // flew past the opposite side = dodged (level 2)
        if (direction == Vector2.right && transform.position.x > killX)
            Destroy(gameObject);
        if (direction == Vector2.left && transform.position.x < -killX)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.Instance.LoseLife();
        Destroy(gameObject);
    }
}