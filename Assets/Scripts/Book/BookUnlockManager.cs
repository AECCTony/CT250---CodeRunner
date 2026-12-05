using System.Collections.Generic;
using UnityEngine;

public class BookUnlockManager : MonoBehaviour
{
    public static BookUnlockManager Instance { get; private set; }

    private readonly HashSet<string> unlockedTopics =
        new HashSet<string>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Nạp sách đã mở khóa từ file save (nếu có)
        GameManager.Instance?.ApplyUnlockedTopics();
    }

    public bool IsUnlocked(string topicId)
    {
        return unlockedTopics.Contains(topicId);
    }

    public void UnlockTopic(string topicId)
    {
        if (string.IsNullOrEmpty(topicId))
            return;

        if (unlockedTopics.Add(topicId))
        {
            Debug.Log("Đã mở khóa chủ đề: " + topicId);
        }

        RefreshChapterButtons();
    }

    // Lấy danh sách để ghi vào file save
    public List<string> GetUnlockedTopics()
    {
        return new List<string>(unlockedTopics);
    }

    // Gán lại danh sách khi load game / restart màn (truyền null để xóa hết)
    public void SetUnlockedTopics(IEnumerable<string> topics)
    {
        unlockedTopics.Clear();

        if (topics != null)
        {
            foreach (string id in topics)
            {
                if (!string.IsNullOrEmpty(id))
                    unlockedTopics.Add(id);
            }
        }

        RefreshChapterButtons();
    }

    public void RefreshChapterButtons()
    {
        ChapterButtonUI[] buttons =
            FindObjectsByType<ChapterButtonUI>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        foreach (ChapterButtonUI button in buttons)
        {
            button.SetUnlocked(IsUnlocked(button.TopicId));
        }
    }
}
