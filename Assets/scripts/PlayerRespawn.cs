using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public float fadeSpeed = 2f;     // 2 = the fade takes 0.5 sec
    public float cameraWait = 1f;    // seconds to wait for the camera to reach the flag

    private Rigidbody2D rb;
    private PlayerControler controller;
    private SpriteRenderer sr;

    private int step = 0;            // 0 normal, 1 fade out, 2 camera moves, 3 fade in
    private float alpha = 1f;        // 1 = visible, 0 = invisible
    private float waitTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controller = GetComponent<PlayerControler>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        // normal play: only the shield blinking
        if (step == 0)
        {
            sr.enabled = !GameManager.Instance.IsShielded() || Mathf.Sin(Time.time * 30f) > 0f;
            return;
        }

        // unscaledDeltaTime works even when timeScale = 0
        if (step == 1)                       // fade out
        {
            alpha -= fadeSpeed * Time.unscaledDeltaTime;

            if (alpha <= 0f)
            {
                alpha = 0f;

                // player is invisible, so now we teleport it
                transform.position = GameManager.Instance.checkpoint.position;
                rb.linearVelocity = Vector2.zero;
                GameManager.Instance.RestoreCheckpoint();

                waitTimer = cameraWait;
                step = 2;
            }
        }
        else if (step == 2)                  // camera travels to the flag
        {
            waitTimer -= Time.unscaledDeltaTime;
            if (waitTimer <= 0f)
                step = 3;
        }
        else if (step == 3)                  // fade in
        {
            alpha += fadeSpeed * Time.unscaledDeltaTime;

            if (alpha >= 1f)
            {
                alpha = 1f;
                controller.enabled = true;   // player can move again
                Time.timeScale = 1f;         // game continues
                step = 0;
            }
        }

        sr.color = new Color(1f, 1f, 1f, alpha);   // apply fade
    }

    // called by the GameManager when a life is lost
    public void Respawn()
    {
        if (step != 0 || GameManager.Instance.checkpoint == null) return;

        sr.enabled = true;
        controller.enabled = false;   // no movement during the sequence
        Time.timeScale = 0f;          // freeze the game
        step = 1;
    }
}