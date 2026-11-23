using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

// Gắn script này lên chính WinPanel (panel đang ẩn)
public class WinPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timeText;

    // Portal gọi hàm này khi người chơi chạm vào
    public void Show()
    {
        GameManager gm = GameManager.Instance;
        string playerName = "Player";
        int score = 0;
        float time = 0f;

        if (gm != null)
        {
            gm.StopTimer();
            playerName = gm.GetPlayerName();
            score = gm.GetScore();
            time = gm.GetPlayTime();
        }

        if (nameText != null) nameText.text = playerName;
        if (scoreText != null) scoreText.text = score.ToString();
        if (timeText != null) timeText.text = GameManager.FormatTime(time);

        // Lưu vào file leaderboard
        Leaderboard.AddEntry(playerName, score, time);

        gameObject.SetActive(true);
        Time.timeScale = 0f; // dừng game phía sau panel
    }

    // Gắn vào nút "Về menu"
    public void OnMainMenuButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
    }
}
