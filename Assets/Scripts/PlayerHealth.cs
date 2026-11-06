using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int health;
    public int maxHealth = 3;

    [Header("Bất tử sau khi bị thương")]
    [SerializeField] private float invulnerableTime = 2f;   // 2 giây
    [SerializeField] private float flashInterval = 0.1f;    // tốc độ nhấp nháy

    private float invulnerableUntil;
    private SpriteRenderer spriteRend;

    void Awake()
    {
        spriteRend = GetComponent<SpriteRenderer>();
        if (spriteRend == null)
            spriteRend = GetComponentInChildren<SpriteRenderer>();
    }

    void Start()
    {
        // Lấy máu từ GameManager khi load màn mới nếu GameManager tồn tại
        if (GameManager.Instance != null)
        {
            maxHealth = GameManager.Instance.maxPlayerHealth;
            health = GameManager.Instance.currentPlayerHealth;
        }
        else
        {
            health = maxHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        // Còn trong thời gian bất tử thì bỏ qua
        if (Time.time < invulnerableUntil) return;

        health -= damage;
        invulnerableUntil = Time.time + invulnerableTime;

        // Cập nhật lại máu vào GameManager để lưu giữ qua màn
        if (GameManager.Instance != null)
        {
            GameManager.Instance.currentPlayerHealth = health;
        }

        if (health <= 0)
        {
            health = 0;
            // gameover logic ở đây
        }
        else
        {
            StartCoroutine(Flash());
        }
    }

    // Chỉ để hiển thị hiệu ứng, không ảnh hưởng logic bất tử
    private IEnumerator Flash()
    {
        while (Time.time < invulnerableUntil)
        {
            if (spriteRend != null) spriteRend.enabled = !spriteRend.enabled;
            yield return new WaitForSeconds(flashInterval);
        }
        if (spriteRend != null) spriteRend.enabled = true;
    }
}