using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private PlayerHealth playerHealth;
    private AudioManager audioManager;
    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (playerHealth.IsDead) return; // đã chết thì không nhặt chip

        if (collision.CompareTag("Chip"))
        {
            Destroy(collision.gameObject);
            audioManager.PlayCoinSound();
            if (GameManager.Instance != null)
                GameManager.Instance.PickChip(100);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Trap"))
        {
            playerHealth.TakeDamage(1);
        }
    }
}