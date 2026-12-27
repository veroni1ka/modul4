using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public SpriteRenderer flag;   // the child "flag" Sprite Renderer
    public int number = 1;        // 1 = first flag, 2 = second...

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance.SetCheckpoint(transform, number))
            flag.color = Color.green;
    }
}