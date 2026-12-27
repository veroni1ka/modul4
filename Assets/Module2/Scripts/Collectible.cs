using System;
using UnityEngine;

// Put this on a coin. When the player touches it, add score and remove the coin.
public class Collectible : MonoBehaviour
{
    public int scoreValue = 10; // How many points this coin is worth

    // Runs when something enters this object's trigger collider
    private void OnTriggerEnter2D(Collider2D other)
    {
        //Check if the other object has the tag "Player"
        if (other.gameObject.CompareTag("Player"))
        {
            // Tell the GameManager to add points
            GameManager.Instance.AddScore(scoreValue);
            // Remove the coin from the level
            Destroy(gameObject);
        }
    }
}
