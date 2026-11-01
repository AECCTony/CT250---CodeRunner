using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private GameManager gameManager;
    private PlayerHealth playerHealth;
    private void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        playerHealth = GameObject.Find("Player").GetComponent<PlayerHealth>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Chip"))
        {
            Destroy(collision.gameObject);
            gameManager.PickChip(100);
        }
        if (collision.CompareTag("Trap"))
        {
            playerHealth.TakeDamage(1);
        }
    }
    
}
