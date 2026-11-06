
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    // Kiểm soát Enemy có được phép đuổi theo Player hay không
    private bool canChase = true;

    // Lưu thông tin máu và va chạm của Player
    private PlayerHealth playerHealth;
    private Collider2D[] enemyColliders;
    private Collider2D[] playerColliders;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;       // Tốc độ di chuyển
    [SerializeField] private float detectionRange = 5f;  // Khoảng cách phát hiện Player

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;     // Layer của mặt đất
    [SerializeField] private float groundCheckDistance = 0.4f; // Khoảng cách kiểm tra vực
    [SerializeField] private float edgeOffset = 0.05f;   // Khoảng cách đưa điểm kiểm tra ra trước Enemy

    private Transform player;
    private Rigidbody2D rb;
    private bool ignoredDeadCollision;
    private Animator animator;
    private Vector3 originalScale;
    private int facingDir = 1;
    private Collider2D enemyCollider;

    // Khởi tạo các thành phần và tìm Player
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        enemyCollider = GetComponent<Collider2D>();

        originalScale = transform.localScale;

        // Lấy tất cả Collider của Enemy
        enemyColliders = GetComponentsInChildren<Collider2D>();

        // Tìm GameObject có Tag là Player
        GameObject target = GameObject.FindGameObjectWithTag("Player");

        if (target != null)
        {
            player = target.transform;
            playerHealth = target.GetComponent<PlayerHealth>();

            // Lấy tất cả Collider của Player
            playerColliders = target.GetComponentsInChildren<Collider2D>();
        }
    }

    // Xử lý di chuyển theo chu kỳ vật lý
    void FixedUpdate()
    {
        if (player == null)
            return;

        // Nếu Player chết thì dừng xử lý đuổi theo
        if (!ChasingHandle())
            return;

        // Tính khoảng cách giữa Enemy và Player
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {
            animator.SetBool("isMoving", true);

            // Xác định hướng di chuyển theo trục X
            float direction = Mathf.Sign(player.position.x - transform.position.x);

            if (direction != 0)
            {
                facingDir = (int)direction;

                // Lật Sprite để Enemy quay về phía Player
                transform.localScale = new Vector3(
                    Mathf.Abs(originalScale.x) * -facingDir,
                    originalScale.y,
                    originalScale.z
                );

                // Kiểm tra phía trước có mặt đất hay không
                if (!HasGroundAhead(direction))
                {
                    animator.SetBool("isMoving", false);
                    rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                    return;
                }
            }

            // Di chuyển Enemy theo hướng Player
            rb.linearVelocity = new Vector2(
                direction * moveSpeed,
                rb.linearVelocity.y
            );
        }
        else
        {
            // Player ngoài phạm vi phát hiện: Enemy đứng yên
            animator.SetBool("isMoving", false);
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    // Kiểm tra Player còn sống để quyết định Enemy có được đuổi theo không
    private bool ChasingHandle()
    {
        bool isDead = playerHealth != null && playerHealth.health <= 0;

        canChase = !isDead;

        // Bỏ va chạm giữa Player và Enemy khi Player chết
        if (playerColliders != null && isDead != ignoredDeadCollision)
        {
            foreach (Collider2D playerCol in playerColliders)
            {
                foreach (Collider2D enemyCol in enemyColliders)
                {
                    Physics2D.IgnoreCollision(playerCol, enemyCol, isDead);
                }
            }

            ignoredDeadCollision = isDead;
        }

        if (!canChase)
        {
            // Dừng di chuyển ngang nhưng vẫn giữ vận tốc rơi theo trục Y
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            animator.SetBool("isMoving", false);
            return false;
        }

        return true;
    }

    // Kiểm tra phía trước Enemy có mặt đất hay không để tránh rơi xuống vực
    private bool HasGroundAhead(float direction)
    {
        if (enemyCollider == null)
            return true;

        // Lấy vị trí phía trước chân Enemy
        float checkX = direction > 0
            ? enemyCollider.bounds.max.x + edgeOffset
            : enemyCollider.bounds.min.x - edgeOffset;

        float checkY = enemyCollider.bounds.min.y + 0.05f;

        Vector2 checkPosition = new Vector2(checkX, checkY);

        // Bắn tia xuống dưới để kiểm tra mặt đất
        RaycastHit2D hit = Physics2D.Raycast(
            checkPosition,
            Vector2.down,
            groundCheckDistance,
            groundLayer
        );

        // Có mặt đất thì tiếp tục di chuyển, không có thì dừng lại
        return hit.collider != null;
    }
}
