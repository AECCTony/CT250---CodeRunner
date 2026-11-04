using UnityEngine;

public class EnemyController : MonoBehaviour
{
   

    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float detectionRange = 5f;

    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;
    private Vector3 originalScale;
    private int facingDir = 1;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        originalScale = transform.localScale;           
        GameObject target = GameObject.FindGameObjectWithTag("Player");
        if (target != null)
            player = target.transform;
    }

    void FixedUpdate()
    {
        if (player == null)
        {
          return;
        } 
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {   animator.SetBool("isMoving", true);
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
}