using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// The GameManager keeps track of the score, lives, timer and checkpoint,
// and decides when the player wins or loses.
public class GameManager : MonoBehaviour
{
    // "Instance" lets any other script reach the GameManager by writing GameManager.Instance
    public static GameManager Instance;

    [Header("Stats")]
    public int requiredScore;          // Score needed to win this level (set it in the Inspector)
    public int score;                  // Current score
    public int lives;                  // Lives left
    public float timeRemaining;        // Seconds left on the timer
    public Vector3 checkPointPosition; // Where the player respawns after losing a life

    [Header("Ending")]
    private bool isGameOver; // True once the player has won or lost
    private bool isWon;      // True if the player won
    private void Awake()
    {
        if (Instance == null)
        {
            // This is the first GameManager, so it becomes THE GameManager
            Instance = this;
            // Keep this object alive when a new scene (level) loads
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // A GameManager already exists from the previous level.
            // Give it this level's target score, then delete this copy.
            Instance.requiredScore = requiredScore;
            Destroy(gameObject);
        }

        //Instance = this;
    }

    private void Update()
    {
        // When the game is over, press R to continue
        if (isGameOver && Input.GetKeyDown(KeyCode.R))
        {
            Restart();
        }

        // Stop here if the game is over, so the timer stops counting down
        if (isGameOver)
        {
            return;
        }
        UpdateTime();
        // Show the latest score, lives and time on screen
        UIManager.Instance.UpdateUI(score, lives, timeRemaining);
    }

    private void Restart()
    {
        if (isWon)
        {
            // The player won, so load the next level.
            // Scenes are numbered in File > Build Profiles (Level 1 = 0, Level 2 = 1, ...)
            int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                // If there are no more scenes, go back to the first scene
                SceneManager.LoadScene(0);
            }
        }
        else
        {
            // The player lost, so reload the same level
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // Reset the stats for the new attempt
        score = 0;
        lives = 3;
        timeRemaining = 60f;

        isGameOver = false;
        isWon = false;

    }

    // Called by Collectible when the player picks up a coin
    public void AddScore(int amount)
    {
        if (isGameOver)
        {
            return;
        }
        score += amount;
        // Collected enough coins? The player wins!
        if (score >= requiredScore)
        {
            EndGame(true);
        }
    }

    // Called by Hazard when the player touches spikes or falls off the map
    public void ReduceLife(int amount)
    {
        if (isGameOver)
        {
            return;
        }
        lives -= amount;
        if (lives <= 0)
        {
            // No lives left, so the player loses
            EndGame(false);
        }
        else
        {
            // Still alive, so send the player back to the last checkpoint
            PlayerController.Instance.MoveToCheckpoint(checkPointPosition);
        }
    }

    private void UpdateTime()
    {
        // Time.deltaTime is the time since the last frame, so this counts down in seconds
        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0)
        {
            // Out of time, so the player loses
            EndGame(false);
        }
    }

    // Called by Checkpoint (and by the player at the start of a level)
    public void SetCheckpoint(Vector3 position)
    {
        checkPointPosition = position;
    }

    // Ends the game and shows the win or lose screen
    private void EndGame(bool hasWon)
    {
        isGameOver = true;
        isWon = hasWon;

        if (isWon)
        {
            UIManager.Instance.SetWinScreen(lives, score, timeRemaining);
        }
        else
        {
            UIManager.Instance.SetLoseScreen(lives, score, timeRemaining);
        }
    }

    // Other scripts use this to check if the game has ended
    public bool IsGameOver()
    {
        return isGameOver;
    }
}
