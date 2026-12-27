using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// The "boss": score, lives, time, checkpoint, win/lose and restart.
// Other scripts only REPORT what happened, this script DECIDES what it means.
// The HUD script shows score, lives and time on the screen.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;   // any script can use GameManager.Instance

    public float timeLeft = 25f;
    public int lives = 3;
    public int targetScore = 20;
    public float invincibleTime = 1f;
    public string nextSceneName = "level 2";

    public GameObject winPanel;
    public GameObject losePanel;
    public TextMeshProUGUI winScoreText;
    public TextMeshProUGUI loseScoreText;

    public ObstacleSpawner spawner;
    public Transform checkpoint;         

    private int score = 0;
    private int savedScore = 0;           // score at the last flag
    private float savedTime;              // time at the last flag
    private int lastFlagNumber = 0;       
    private float invincibleTimer = 0f;
    private bool gameEnded = false;       

    private PlayerRespawn playerRespawn;
    private List<Coin> coinsSinceFlag = new List<Coin>();   // come back if a life is lost

    // read-only access for the HUD (it can read them, but not change them)
    public int Score { get { return score; } }
    public bool GameEnded { get { return gameEnded; } }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (spawner == null)
            spawner = FindAnyObjectByType<ObstacleSpawner>();

        playerRespawn = FindAnyObjectByType<PlayerRespawn>();
        savedTime = timeLeft;
    }

    void Update()
    {
        // these two must be BEFORE the return, so they work after the end
        if (gameEnded && Input.GetKeyDown(KeyCode.R))
            Restart();

        if (gameEnded && score >= targetScore && Input.GetKeyDown(KeyCode.N))
            NextLevel();

        if (gameEnded) return;

        if (invincibleTimer > 0f)
            invincibleTimer -= Time.deltaTime;

        timeLeft -= Time.deltaTime;

        // win is checked first, so if both happen together the player wins
        if (score >= targetScore)
            EndGame(true);
        else if (lives <= 0 || timeLeft <= 0f)
            EndGame(false);
    }


    void EndGame(bool won)
    {
        if (gameEnded) return;
        gameEnded = true;

        // freeze the player
        PlayerControler pc = FindAnyObjectByType<PlayerControler>();
        if (pc != null)
        {
            pc.StopMoving();
            pc.enabled = false;
        }

        winPanel.SetActive(won);
        losePanel.SetActive(!won);
        spawner.StopGame();

        if (won)
        {
            // best time left is saved on disk (one key per scene)
            string key = "BestTime_" + SceneManager.GetActiveScene().name;
            float best = Mathf.Max(PlayerPrefs.GetFloat(key, 0f), timeLeft);
            PlayerPrefs.SetFloat(key, best);

            winScoreText.text = "You win!\nFinal score: " + score
                              + "\nBest time left: " + Mathf.CeilToInt(best)
                              + "\n\nPress N for next level\nPress R to restart";
        }
        else
        {
            loseScoreText.text = "Game Over\nFinal score: " + score + "\n\nPress R to restart";
            Destroy(spawner.player);
        }

        Time.timeScale = 0f;              // freeze physics and the timer
    }

    public void Restart()
    {
        Time.timeScale = 1f;              // otherwise the new game starts frozen
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);   // must be in Build Profiles
    }


    public void CollectCoin(Coin coin)
    {
        if (gameEnded) return;

        score += coin.points;

        if (coin.fallSpeed == 0f)
        {
            // coin placed by hand: hide it, it comes back if a life is lost
            coin.gameObject.SetActive(false);
            coinsSinceFlag.Add(coin);
        }
        else
        {
            Destroy(coin.gameObject);     // falling coin - remove
        }
    }

    public void LoseLife(bool ignoreShield = false)
    {
        if (gameEnded) return;
        if (!ignoreShield && invincibleTimer > 0f) return;

        lives--;
        invincibleTimer = invincibleTime;

        // on the last life Update ends the game, so no respawn
        if (lives > 0)
            playerRespawn.Respawn();
    }

    // PlayerRespawn: used to make the player blink
    public bool IsShielded()
    {
        return invincibleTimer > 0f;
    }

    // Checkpoint: returns true if this flag was accepted (newer than the last)
    public bool SetCheckpoint(Transform point, int number)
    {
        if (number <= lastFlagNumber) return false;

        checkpoint = point;
        lastFlagNumber = number;
        savedScore = score;
        savedTime = timeLeft;
        coinsSinceFlag.Clear();           // coins collected so far stay collected
        return true;
    }

    // PlayerRespawn: called while the player is invisible
    public void RestoreCheckpoint()
    {
        score = savedScore;
        timeLeft = savedTime;

        foreach (Coin coin in coinsSinceFlag)
            coin.Restore();
        coinsSinceFlag.Clear();
    }
}