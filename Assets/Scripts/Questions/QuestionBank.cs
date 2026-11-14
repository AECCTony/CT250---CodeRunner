using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class QuestionBank : MonoBehaviour
{
    public static QuestionBank Instance { get; private set; }

    private QuestionDatabase database;
    private string currentTopicId;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        LoadQuestions();

        LoadQuestions();
    }

    private void LoadQuestions()
    {
        string path = Path.Combine(
            Application.streamingAssetsPath,
            "questions.json"
        );

        if (!File.Exists(path))
        {
            Debug.LogError("Không tìm thấy file questions.json!");
            return;
        }

        string json = File.ReadAllText(path);

        database = JsonUtility.FromJson<QuestionDatabase>(json);

        if (database == null || database.questions == null)
        {
            Debug.LogError("Không đọc được dữ liệu câu hỏi!");
            return;
        }

        Debug.Log("Đã tải " + database.questions.Length + " câu hỏi.");
    }

    public void SetCurrentTopic(string topicId)
    {
        currentTopicId = topicId;
        Debug.Log("Chủ đề hiện tại: " + currentTopicId);
    }

    public QuestionData GetRandomQuestion()
    {
        if (database == null || database.questions == null)
            return null;

        List<QuestionData> availableQuestions =
            new List<QuestionData>();

        foreach (QuestionData q in database.questions)
        {
            if (q.topicId == currentTopicId)
            {
                availableQuestions.Add(q);
            }
        }

        if (availableQuestions.Count == 0)
        {
            Debug.LogError(
                "Không có câu hỏi thuộc chủ đề: " + currentTopicId
            );
            return null;
        }

        int randomIndex = Random.Range(0, availableQuestions.Count);

        return availableQuestions[randomIndex];
    }
}