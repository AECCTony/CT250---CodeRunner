using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int health;
    public int maxHealth = 3;
    public bool IsDead => isDead;

    [Header("Bất tử sau khi bị thương")]
    [SerializeField] private float invulnerableTime = 2f;
    [SerializeField] private float flashInterval = 0.1f;

    [Header("Chết")]
    [SerializeField] private float restartDelay = 1.5f; // chỉnh bằng độ dài clip Die
    [SerializeField] private int deathScorePenalty = 100; // điểm bị trừ mỗi lần chết

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRend;
    private bool isDead;
    private float invulnerableUntil;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();
        if (spriteRend == null)
            spriteRend = GetComponentInChildren<SpriteRenderer>();
    }

    void Start()
    {
        // Lấy máu từ GameManager khi load màn mới
        if (GameManager.Instance != null)
        {
            maxHealth = Mathf.Max(1, GameManager.Instance.maxPlayerHealth);
            health = GameManager.Instance.currentPlayerHealth;

            // Phòng dữ liệu lệch (máu = 0 hoặc lớn hơn máu tối đa) -> đưa về khoảng hợp lệ
            if (health <= 0 || health > maxHealth)
            {
                health = maxHealth;
                GameManager.Instance.currentPlayerHealth = health;
            }
        }
        else
        {
            health = maxHealth;
        }
    }

    private void OnEnable()
    {
        QuizManager.OnWrongAnswer += TakeDamage;
        QuizManager.OnBossWrongAnswer += TakeBossDamage;
    }

    private void OnDisable()
    {
        QuizManager.OnWrongAnswer -= TakeDamage;
        QuizManager.OnBossWrongAnswer -= TakeBossDamage;
    }

    private void TakeBossDamage(int damage)
    {
        TakeDamage(damage, true);
    }

    // Dùng cho bẫy, quiz... (tôn trọng thời gian bất tử)
    public void TakeDamage(int damage)
    {
        TakeDamage(damage, false);
    }

    // Dùng cho hố: ignoreInvulnerable = true thì luôn trừ máu
    public void TakeDamage(int damage, bool ignoreInvulnerable)
    {
        if (isDead) return;

        if (damage <= 0) return;

        if (!ignoreInvulnerable && Time.time < invulnerableUntil)
            return;

        // Kiểm tra khiên trước khi trừ máu
        if (PlayerShield.Instance != null &&
            PlayerShield.Instance.TryBlockDamage())
        {
            invulnerableUntil = Time.time + invulnerableTime;
            return;
        }

        // Không có khiên thì trừ máu bình thường
        health -= damage;

        invulnerableUntil = Time.time + invulnerableTime;

        if (health < 0)
            health = 0;

        if (GameManager.Instance != null)
            GameManager.Instance.currentPlayerHealth = health;

        if (health == 0)
            HandleDie();
        else
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayHurtSound();

            StartCoroutine(Flash());
        }
    }


    // Chỉ để hiển thị hiệu ứng nhấp nháy
    private IEnumerator Flash()
    {
        while (Time.time < invulnerableUntil)
        {
            if (spriteRend != null) spriteRend.enabled = !spriteRend.enabled;
            yield return new WaitForSeconds(flashInterval);
        }
        if (spriteRend != null) spriteRend.enabled = true;
    }

    private void HandleDie()
    {
        isDead = true;

        // Trừ điểm + lưu game ở trạng thái đầu màn
        if (GameManager.Instance != null)
            GameManager.Instance.OnPlayerDeath(deathScorePenalty);

        if (QuizManager.Instance != null)
            QuizManager.Instance.AbortBossQuiz();

        StopAllCoroutines();
        if (spriteRend != null) spriteRend.enabled = true;

        // Dừng di chuyển ngang, khóa trục X nhưng vẫn rơi xuống đất
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        rb.gravityScale = 1f; // đổi lại nếu gravity gốc của bạn khác 1
        rb.constraints = RigidbodyConstraints2D.FreezePositionX
                       | RigidbodyConstraints2D.FreezeRotation;

        PlayerController movement = GetComponent<PlayerController>();
        if (movement != null) movement.enabled = false;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayDieSound();

        if (animator != null) animator.SetTrigger("Die");

        StartCoroutine(RestartAfterDie());
    }

    private IEnumerator RestartAfterDie()
    {
        // Chờ animation Die chạy xong
        yield return new WaitForSeconds(restartDelay);

        if (GameManager.Instance != null)
            GameManager.Instance.RestartLevel();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
