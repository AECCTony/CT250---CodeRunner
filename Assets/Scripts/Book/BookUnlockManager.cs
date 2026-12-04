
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
