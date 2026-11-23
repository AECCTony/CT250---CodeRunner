using UnityEngine;
using UnityEngine.UIElements;

public class portal : MonoBehaviour
{
    [SerializeField] private WinPanel winPanel;   // kéo WinPanel (đang ẩn) vào đây

    private bool triggered;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered) return;
        if (!collision.gameObject.CompareTag("Player")) return;
        triggered = true;

        if (GameManager.Instance != null)
            GameManager.Instance.SaveProgress();

        if (winPanel != null)
            winPanel.Show();   // hiện panel + lưu leaderboard
        else
            Debug.LogWarning("Portal chưa được gán WinPanel!");
    }
}
