using UnityEngine;

public class PitZone : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the object entering the pit is the player
        if (collision.CompareTag("Player"))
        {
            // 1. Apply Damage (Assumes you have a health script on the player)
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(1);
            }

            // 2. Teleport back to the last safe spot
            PlayerCheckpoint checkpoint = collision.GetComponent<PlayerCheckpoint>();
            if (checkpoint != null)
            {
                checkpoint.TeleportToLastSafePosition();
            }
        }
    }
}