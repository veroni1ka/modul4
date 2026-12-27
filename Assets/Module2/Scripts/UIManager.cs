using System;
using TMPro;
using UnityEngine;

// Shows the score, lives and timer on screen, plus the win and lose screens.
// The GameManager tells this script WHAT to show; this script only shows it.
public class UIManager : MonoBehaviour
{
    // "Instance" lets other scripts reach the UI by writing UIManager.Instance
    public static UIManager Instance;

    // Text shown while playing
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text livesText;

    // Win screen and its text
    public GameObject winScreen;
    public TMP_Text winScreenStatLives;
    public TMP_Text winScreenStatScore;
    public TMP_Text winScreenStatTime;

    // Lose screen and its text
    public GameObject loseScreen;
    public TMP_Text loseScreenStatLives;
    public TMP_Text loseScreenStatScore;
    public TMP_Text loseScreenStatTime;

    private void Awake()
    {
        Instance = this;
    }

    // Called every frame by the GameManager
    public void UpdateUI(int score, int lives, float timeRemaining)
    {
        scoreText.text = "Score: " + score;
        // "F1" shows one number after the decimal point, like 42.5
        timerText.text = "Time: " + timeRemaining.ToString("F1");
        livesText.text = "Lives: " + lives;
    }

    public void SetWinScreen(int lives, int score, float time)
    {
        SetEndScreenHelper(winScreen, winScreenStatLives, winScreenStatScore,
            winScreenStatTime, lives, score, time);
    }

    public void SetLoseScreen(int lives, int score, float time)
    {
        SetEndScreenHelper(loseScreen, loseScreenStatLives, loseScreenStatScore,
            loseScreenStatTime, lives, score, time);
    }

    // The win and lose screens work the same way, so they share this helper
    // instead of repeating the same code twice
    private void SetEndScreenHelper(GameObject endScreen, TMP_Text livesText, TMP_Text scoreText,
        TMP_Text timeText, int lives, int score, float time)
    {
        // Turn the end screen on, then fill in the final stats
        endScreen.SetActive(true);
        livesText.text = "Lives: " + lives;
        scoreText.text = "Score: " + score;
        timeText.text = "Time: " + time.ToString("F1") + "s";
    }
}
