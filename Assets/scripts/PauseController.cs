using UnityEngine;

public class PauseController : MonoBehaviour
{
    private bool pausedByMe = false;

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.P)) return;

        if (pausedByMe)
        {
            Time.timeScale = 1f;
            pausedByMe = false;
        }
        else if (Time.timeScale > 0f)   // only pause during normal play
        {
            Time.timeScale = 0f;
            pausedByMe = true;
        }
    }
}