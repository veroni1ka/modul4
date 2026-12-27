using System.Collections.Generic;
using UnityEngine;

// Put this on a checkpoint flag. When the player touches it, this becomes the new respawn point.
public class Checkpoint : MonoBehaviour
{
    public SpriteRenderer flag; // The flag picture, so we can change its color

    // Runs when something enters this object's trigger collider
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            // Save this position in the GameManager
            GameManager.Instance.SetCheckpoint(transform.position);
            // Change the flag color to indicate activation
            flag.color = Color.green;
        }
    }
}
