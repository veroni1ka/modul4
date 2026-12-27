using UnityEngine;
using TMPro;

// Heads-Up display: only SHOWS the numbers - the GameManager owns the data.
public class HUD : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;

    void LateUpdate()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        scoreText.text = "Score: " + gm.Score;
        livesText.text = "Lives: " + gm.lives;
        timerText.text = "Time: " + Mathf.CeilToInt(Mathf.Max(gm.timeLeft, 0f));

        // last 10 seconds: blink red/white (only while the game is running)
        if (!gm.GameEnded && gm.timeLeft <= 10f)
            timerText.color = Mathf.Sin(Time.time * 10f) > 0f ? Color.red : Color.white;
        else
            timerText.color = Color.white;
    }
}