using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class LeaderboardEntry
{
    public string playerName;
    public int score;
    public float playTime; // giây
}

[Serializable]
public class LeaderboardData
{
    public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
}

// Lớp static: gọi ở đâu cũng được, không cần gắn vào GameObject
public static class Leaderboard
{
    private const string FileName = "leaderboard.json";
    private const int MaxEntries = 10; // chỉ giữ tối đa 10 kết quả tốt nhất

    private static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

    // Thêm một kết quả mới và ghi ra file
    public static void AddEntry(string playerName, int score, float playTime)
    {
        LeaderboardData data = Load();

        data.entries.Add(new LeaderboardEntry
        {
            playerName = playerName,
            score = score,
            playTime = playTime
        });

        // Điểm cao hơn xếp trước; bằng điểm thì thời gian ngắn hơn xếp trước
        data.entries.Sort((a, b) =>
        {
            int c = b.score.CompareTo(a.score);
            return c != 0 ? c : a.playTime.CompareTo(b.playTime);
        });

        if (data.entries.Count > MaxEntries)
            data.entries.RemoveRange(MaxEntries, data.entries.Count - MaxEntries);

        File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
    }

    // Đọc toàn bộ bảng xếp hạng (đã sắp xếp)
    public static LeaderboardData Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                LeaderboardData data = JsonUtility.FromJson<LeaderboardData>(File.ReadAllText(FilePath));
                if (data != null && data.entries != null) return data;
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("Không đọc được leaderboard: " + e.Message);
        }
        return new LeaderboardData();
    }

    // Lấy top N để hiển thị lên UI
    public static List<LeaderboardEntry> GetTop(int count)
    {
        List<LeaderboardEntry> all = Load().entries;
        return all.GetRange(0, Mathf.Min(count, all.Count));
    }
}
