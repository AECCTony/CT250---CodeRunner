using UnityEngine;

public class PitZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(1, true); // hố luôn trừ máu, kể cả khi đang bất tử

            if (playerHealth.IsDead) return;   // chết rồi thì khỏi teleport
        }

        PlayerCheckpoint checkpoint = collision.GetComponent<PlayerCheckpoint>();
        if (checkpoint != null)
        {
            checkpoint.TeleportToLastSafePosition();
        }
    }
}