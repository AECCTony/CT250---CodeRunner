using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

// Gắn lên panel Leaderboard
public class LeaderboardText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameColumn;
    [SerializeField] private TextMeshProUGUI scoreColumn;
    [SerializeField] private TextMeshProUGUI timeColumn;
    [SerializeField] private int maxRows = 10;

    // Mỗi lần panel được bật sẽ tải lại dữ liệu mới nhất
    private void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        List<LeaderboardEntry> top = Leaderboard.GetTop(maxRows);

        StringBuilder names = new StringBuilder("<b>Tên</b>\n");
        StringBuilder scores = new StringBuilder("<b>Điểm</b>\n");
        StringBuilder times = new StringBuilder("<b>Thời gian</b>\n");

        foreach (LeaderboardEntry e in top)
        {
            string safeName = e.playerName.Replace("<", "").Replace(">", ""); // tránh tên chứa thẻ rich text
            names.AppendLine(safeName);
            scores.AppendLine(e.score.ToString());
            times.AppendLine(GameManager.FormatTime(e.playTime));
        }

        nameColumn.text = names.ToString();
        scoreColumn.text = scores.ToString();
        timeColumn.text = times.ToString();
    }
}