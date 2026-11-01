using UnityEngine;

public class PlayerCheckpoint : MonoBehaviour
{
    private Vector2 lastSafePosition;
    private Rigidbody2D rb;

    [Header("Ground Check Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float checkRadius = 0.2f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Initialize with the starting position
        lastSafePosition = transform.position;
    }

    void Update()
    {
        // Check if the player is currently standing on the ground
        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        // If grounded and moving slowly/normally (using linearVelocity for Unity 6 compatibility)
        if (isGrounded && Mathf.Abs(rb.linearVelocity.y) < 0.1f)
        {
            lastSafePosition = transform.position;
        }
    }

    // Call this from your pit script to teleport the player back
    public void TeleportToLastSafePosition()
    {
        // Reset velocity using linearVelocity and move back to the safe spot
        rb.linearVelocity = Vector2.zero;
        transform.position = lastSafePosition;
    }

    // Visualize the ground check in the editor
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
    }
}