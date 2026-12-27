using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Coin : MonoBehaviour
{
    public float fallSpeed = 3f;   // 0 = stays where placed (level 2)
    public float killY = -10f;
    public int points = 10;

    private bool collected = false;   // stops double counting if the player has 2 colliders

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.down * fallSpeed;
    }

    void Update()
    {
        if (transform.position.y < killY)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;

        collected = true;
        GameManager.Instance.CollectCoin(this);
    }

    // called by the GameManager when the player respawns
    public void Restore()
    {
        collected = false;
        gameObject.SetActive(true);
    }
}