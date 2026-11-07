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
        lastSafePosition = transform.position;
    }

    void Update()
    {
        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        if (isGrounded && Mathf.Abs(rb.linearVelocity.y) < 0.1f)
        {
            lastSafePosition = transform.position;
        }
    }

    // Gọi từ PitZone để đưa người chơi về chỗ đứng vững gần nhất
    public void TeleportToLastSafePosition()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = lastSafePosition + Vector2.up * 0.3f;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
    }
}