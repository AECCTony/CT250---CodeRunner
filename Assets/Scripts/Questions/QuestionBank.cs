using System;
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
        return GetRandomQuestion(currentTopicId, null);
    }

    public QuestionData GetRandomQuestion(string topicId, string difficulty)
    {
        if (database == null || database.questions == null)
            return null;

        List<QuestionData> availableQuestions =
            new List<QuestionData>();

        foreach (QuestionData q in database.questions)
        {
            string questionTopicId = (q.topicId ?? string.Empty).Trim();
            string requestedTopicId = (topicId ?? string.Empty).Trim();
            string requestedDifficulty = (difficulty ?? string.Empty).Trim();

            bool topicMatches = string.IsNullOrEmpty(requestedTopicId) ||
                                string.Equals(questionTopicId, requestedTopicId, StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(
                                    questionTopicId,
                                    requestedTopicId + requestedDifficulty,
                                    StringComparison.OrdinalIgnoreCase
                                );
            bool difficultyMatches = string.IsNullOrEmpty(requestedDifficulty) ||
                                     string.Equals(q.difficulty, requestedDifficulty, StringComparison.OrdinalIgnoreCase);

            if (topicMatches && difficultyMatches)
            {
                availableQuestions.Add(q);
            }
        }

        if (availableQuestions.Count == 0)
        {
            Debug.LogError(
                "Không có câu hỏi phù hợp với chủ đề: " + topicId +
                ", độ khó: " + difficulty
            );
            return null;
        }

        int randomIndex = UnityEngine.Random.Range(0, availableQuestions.Count);

        return availableQuestions[randomIndex];
    }
}