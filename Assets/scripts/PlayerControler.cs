using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    public float moveSpeed;
    public float jumpHeight;

    public Transform groundCheck;     // empty object under the feet
    public float checkRadius = 0.2f;
    public LayerMask groundLayer;     // "Ground"

    private Rigidbody2D rb;
    private float moveInput;
    private bool wantsToJump;
    private float startScaleX;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startScaleX = Mathf.Abs(transform.localScale.x);
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        // flip the player to face the direction it moves
        if (moveInput != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = -Mathf.Sign(moveInput) * startScaleX;
            transform.localScale = scale;
        }

        // jump only when there is ground under the feet
        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            wantsToJump = true;
    }

    void FixedUpdate()
    {
        float y = rb.linearVelocity.y;   // keep the vertical speed unless jumping

        if (wantsToJump)
        {
            y = jumpHeight;
            wantsToJump = false;
        }

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, y);
    }

    // called by the GameManager when the game ends
    public void StopMoving()
    {
        moveInput = 0f;
        wantsToJump = false;
        rb.linearVelocity = Vector2.zero;
    }

    // shows the ground check circle in the Scene window
    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
    }
}