using System;
using UnityEngine;

// Put this on spikes or a death zone. When the player touches it, they lose lives.
public class Hazard : MonoBehaviour
{
    // How many lives this takes away. [SerializeField] shows a private variable in the Inspector.
    [SerializeField] private int damage;

    // Runs when something enters this object's trigger collider
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only hurt the player, not other objects
        if (other.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.ReduceLife(damage);
        }
    }
}
