using UnityEngine;
using UnityEngine.UI;

public class HealthDisplay : MonoBehaviour
{
    public int health;
    public int maxHealth;
    public Sprite emptyHeart;
    public Sprite fullHeart;
    public Image[] hearts;
    public PlayerHealth playerHealth;

    // Giá trị đã vẽ lần trước, chỉ vẽ lại khi có thay đổi
    private int lastHealth = int.MinValue;
    private int lastMaxHealth = int.MinValue;

    void Start()
    {
        FindPlayerHealth();
        Refresh(true);
    }

    void Update()
    {
        // Mất tham chiếu (đổi scene / chơi lại màn tạo Player mới) -> tìm lại
        if (playerHealth == null)
        {
            FindPlayerHealth();
            if (playerHealth == null) return;
        }

        health = playerHealth.health;
        maxHealth = playerHealth.maxHealth;

        Refresh(false);
    }

    private void FindPlayerHealth()
    {
        playerHealth = FindFirstObjectByType<PlayerHealth>();
    }

    private void Refresh(bool force)
    {
        if (playerHealth == null) return;

        if (!force && health == lastHealth && maxHealth == lastMaxHealth)
            return;

        lastHealth = health;
        lastMaxHealth = maxHealth;

        if (hearts != null && maxHealth > hearts.Length)
        {
            Debug.LogWarning("HealthDisplay: máu tối đa (" + maxHealth +
                ") lớn hơn số ô tim (" + hearts.Length +
                "). Hãy thêm Image tim vào mảng Hearts (cần ít nhất bằng giới hạn tim ở ShopManager).");
        }

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null) continue;

            hearts[i].sprite = i < health ? fullHeart : emptyHeart;
            hearts[i].enabled = i < maxHealth;
        }
    }
}
