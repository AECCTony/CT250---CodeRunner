using UnityEngine;

public class PlayerConllision : MonoBehaviour
{
    private GameManager gameManager;

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Chip"))
        {
            Destroy(collision.gameObject);
            gameManager.AddScore(1);
        }
    }
}
