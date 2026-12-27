using System;
using UnityEngine;

// Moves the player left and right and makes them jump
public class PlayerController : MonoBehaviour
{

    // "Instance" lets other scripts reach the player by writing PlayerController.Instance
    public static PlayerController Instance;
    public float speed = 6f;      // How fast the player walks
    public float jumpSpeed = 10f; // How high the player jumps

    Rigidbody2D rb;   // The physics body that moves the player
    float input;      // -1 = left, 0 = no key, 1 = right
    bool jumpPressed; // Remembers that Space was pressed

    private float baseXScale; // The player's normal width, used to flip left and right

    void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        baseXScale = transform.localScale.x;

        // Start of a new level: the player's spawn point is the first checkpoint
        GameManager.Instance.SetCheckpoint(transform.position);
    }

    // Update runs every frame: read the keyboard here
    void Update()
    {
        // Don't let the player move after winning or losing
        if (GameManager.Instance.IsGameOver())
        {
            return;
        }
        // A/D or the arrow keys
        input = Input.GetAxisRaw("Horizontal");

        // Flip the player so they face the way they are walking
        if (input > 0)
        {
            transform.localScale = new Vector3(baseXScale, transform.localScale.y, transform.localScale.z);
        }
        else if (input < 0)
        {
            transform.localScale = new Vector3(-baseXScale, transform.localScale.y, transform.localScale.z);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpPressed = true;
        }
    }

    // FixedUpdate runs with the physics: move the Rigidbody here
    void FixedUpdate()
    {
        // Freeze the player when the game is over
        if (GameManager.Instance.IsGameOver())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        // Walk left or right, but keep the current up/down speed (gravity)
        rb.linearVelocity = new Vector2(input * speed, rb.linearVelocity.y);

        if (jumpPressed)
        {
            // Jump by setting the upward speed
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
            jumpPressed = false;
        }
    }

    // Called by the GameManager after the player loses a life
    public void MoveToCheckpoint(Vector3 checkpointPosition)
    {
        transform.position = checkpointPosition;
        rb.linearVelocity = Vector2.zero; // Reset velocity to avoid falling through the ground
    }
}
