
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private bool canChase = true;
    private PlayerHealth playerHealth;
    private Collider2D[] enemyColliders;
    private Collider2D[] playerColliders;

    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float detectionRange = 5f;

    private Transform player;
    private Rigidbody2D rb;
    private bool ignoredDeadCollision;
    private Animator animator;
    private Vector3 originalScale;
    private int facingDir = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        originalScale = transform.localScale;
        enemyColliders = GetComponentsInChildren<Collider2D>();

        GameObject target = GameObject.FindGameObjectWithTag("Player");

        if (target != null)
        {
            player = target.transform;
            playerHealth = target.GetComponent<PlayerHealth>();
            playerColliders = target.GetComponentsInChildren<Collider2D>();

        }
    }

    void FixedUpdate()
{
    if (player == null)
        return;

    // Nếu Player chết thì dừng toàn bộ xử lý di chuyển
    if (!ChasingHandle())
        return;

    float distance = Vector2.Distance(transform.position, player.position);

    if (distance <= detectionRange)
    {
        animator.SetBool("isMoving", true);

        float direction = Mathf.Sign(player.position.x - transform.position.x);

        if (direction != 0)
        {
            facingDir = (int)direction;

            transform.localScale = new Vector3(
                Mathf.Abs(originalScale.x) * -facingDir,
                originalScale.y,
                originalScale.z
            );
        }

        rb.linearVelocity = new Vector2(
            direction * moveSpeed,
            rb.linearVelocity.y
        );
    }
    else
    {
        animator.SetBool("isMoving", false);
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }
}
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
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        animator.SetBool("isMoving", false);
        return false;
    }

    return true;
}


}
