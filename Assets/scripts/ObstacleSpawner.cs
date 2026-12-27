using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public GameObject ghostPrefab;
    public GameObject coinPrefab;
    public GameObject player;

    public bool spawnCoins = true;   
    public bool fromSide = false;  

    public int obstaclesPerRow = 4;
    public float spawnY = 6f;
    public float leftX = -7f;
    public float rightX = 7f;
    public float delayBetweenRows = 1f;
    public float startSpeed = 4f;
    public float speedUpPerRound = 0.3f;

    public float sideSpawnX = 10f;
    public float sideMinY = -2f;
    public float sideMaxY = 4f;
    public float sideRotationZ = 0f;   // za level 2

    public int fireOnlyRounds = 3;   
    public float ghostMinY = -2f;
    public float ghostMaxY = -2f;
    public float ghostLeftX = -8f;
    public float ghostRightX = 8f;

    private List<GameObject> fireballs = new List<GameObject>();
    private GameObject ghost;
    private float timer;
    private int round;
    private bool stopped = false;

    public void StopGame()
    {
        stopped = true;

        foreach (var fire in FindObjectsByType<Collectable>())
            Destroy(fire.gameObject);
        foreach (var g in FindObjectsByType<GhostMover>())
            Destroy(g.gameObject);
        foreach (var c in FindObjectsByType<Coin>())
            Destroy(c.gameObject);

        fireballs.Clear();
    }

    void Update()
    {
        if (stopped || player == null) return;

        fireballs.RemoveAll(f => f == null);   // forget destroyed fireballs

        // no fireballs left = next round after a short delay
        if (fireballs.Count == 0)
        {
            timer += Time.deltaTime;

            if (timer >= delayBetweenRows)
            {
                timer = 0f;
                StartNextRound();
            }
        }
    }

    void StartNextRound()
    {
        round++;

        if (fromSide)
            SpawnSideFireballs();
        else
            SpawnFireballs();

        if (spawnCoins)
            SpawnCoin();

        if (round > fireOnlyRounds && ghost == null)
            SpawnGhost();
    }

    float CurrentSpeed()
    {
        return startSpeed + speedUpPerRound * (round - 1);
    }

    void SpawnCoin()
    {
        Vector3 position = new Vector3(Random.Range(leftX, rightX), spawnY, 0f);
        Instantiate(coinPrefab, position, coinPrefab.transform.rotation);
    }


    void SpawnFireballs()
    {
        float slotWidth = (rightX - leftX) / obstaclesPerRow;

        for (int i = 0; i < obstaclesPerRow; i++)
        {
            // random spot inside a slot, so fireballs don't overlap
            float x = leftX + slotWidth * i + Random.Range(0.2f, slotWidth - 0.2f);
            Vector3 position = new Vector3(x, spawnY, 0f);

            GameObject fire = Instantiate(obstaclePrefab, position, obstaclePrefab.transform.rotation);
            fire.GetComponent<Collectable>().SetSpeed(CurrentSpeed());
            fireballs.Add(fire);
        }
    }

    void SpawnSideFireballs()
    {
        float slotHeight = (sideMaxY - sideMinY) / obstaclesPerRow;

        for (int i = 0; i < obstaclesPerRow; i++)
        {
            float y = sideMinY + slotHeight * i + Random.Range(0.2f, slotHeight - 0.2f);

            bool fromLeft = Random.value < 0.5f;
            float x = fromLeft ? -sideSpawnX : sideSpawnX;
            Vector2 direction = fromLeft ? Vector2.right : Vector2.left;

            // spawn with the prefab's own rotation
            GameObject fire = Instantiate(obstaclePrefab, new Vector3(x, y, 0f), obstaclePrefab.transform.rotation);

            fire.transform.Rotate(0f, 0f, sideRotationZ);   // level 2

            // the sprite points left by default, so flip it when it flies right
            if (fromLeft)
            {
                Vector3 scale = fire.transform.localScale;
                scale.x = -scale.x;
                fire.transform.localScale = scale;
            }

            Collectable c = fire.GetComponent<Collectable>();
            c.SetDirection(direction);
            c.SetSpeed(CurrentSpeed());
            fireballs.Add(fire);
        }
    }

    void SpawnGhost()
    {
        float x = Random.value < 0.5f ? ghostLeftX : ghostRightX;
        float y = Random.Range(ghostMinY, ghostMaxY);

        ghost = Instantiate(ghostPrefab, new Vector3(x, y, 0f), ghostPrefab.transform.rotation);
        ghost.GetComponent<GhostMover>().Setup(ghostLeftX, ghostRightX);
    }
}