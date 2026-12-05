using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class QuestionBank : MonoBehaviour
{
    public static QuestionBank Instance { get; private set; }

    private QuestionDatabase database;
    private string currentTopicId;
    private readonly HashSet<string> usedQuestionIds =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> usedQuestionContents =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, int> nextTopicIndices =
        new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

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

        List<string> topics = ParseTopics(topicId);
        string normalizedDifficulty = (difficulty ?? string.Empty).Trim();
        string rotationKey = string.Join(",", topics).ToLowerInvariant() +
                             "|" + normalizedDifficulty.ToLowerInvariant();
        int startIndex = 0;
        if (topics.Count > 0)
            nextTopicIndices.TryGetValue(rotationKey, out startIndex);

        int topicAttempts = Mathf.Max(1, topics.Count);
        for (int attempt = 0; attempt < topicAttempts; attempt++)
        {
            int topicIndex = topics.Count == 0
                ? 0
                : (startIndex + attempt) % topics.Count;
            string requestedTopic = topics.Count == 0 ? null : topics[topicIndex];
            List<QuestionData> availableQuestions =
                GetAvailableQuestions(requestedTopic, normalizedDifficulty);

            if (availableQuestions.Count == 0)
                continue;

            QuestionData selectedQuestion =
                availableQuestions[UnityEngine.Random.Range(0, availableQuestions.Count)];
            MarkQuestionUsed(selectedQuestion);

            if (topics.Count > 0)
                nextTopicIndices[rotationKey] = (topicIndex + 1) % topics.Count;

            return selectedQuestion;
        }

        Debug.LogError(
            "Không còn câu hỏi phù hợp với chủ đề: " + topicId +
            ", độ khó: " + difficulty
        );
        return null;
    }

    private List<QuestionData> GetAvailableQuestions(
        string requestedTopic,
        string requestedDifficulty)
    {
        List<QuestionData> availableQuestions = new List<QuestionData>();

        foreach (QuestionData question in database.questions)
        {
            string questionTopicId = (question.topicId ?? string.Empty).Trim();
            bool topicMatches = string.IsNullOrEmpty(requestedTopic) ||
                                string.Equals(questionTopicId, requestedTopic, StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(
                                    questionTopicId,
                                    requestedTopic + requestedDifficulty,
                                    StringComparison.OrdinalIgnoreCase
                                );
            bool difficultyMatches = string.IsNullOrEmpty(requestedDifficulty) ||
                                     string.Equals(question.difficulty, requestedDifficulty, StringComparison.OrdinalIgnoreCase);

            if (topicMatches &&
                difficultyMatches &&
                !WasQuestionUsed(question))
            {
                availableQuestions.Add(question);
            }
        }

        return availableQuestions;
    }

    private static List<string> ParseTopics(string topicIds)
    {
        List<string> topics = new List<string>();
        HashSet<string> uniqueTopics =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(topicIds))
            return topics;

        string[] entries = topicIds.Split(
            new[] { ',', ';', '\r', '\n' },
            StringSplitOptions.RemoveEmptyEntries
        );

        foreach (string entry in entries)
        {
            string topic = entry.Trim().TrimEnd('.');
            if (topic.Length > 0 && uniqueTopics.Add(topic))
                topics.Add(topic);
        }

        return topics;
    }

    private bool WasQuestionUsed(QuestionData question)
    {
        string questionId = (question.questionId ?? string.Empty).Trim();
        string content = (question.content ?? string.Empty).Trim();

        return (!string.IsNullOrEmpty(questionId) &&
                usedQuestionIds.Contains(questionId)) ||
               (!string.IsNullOrEmpty(content) &&
                usedQuestionContents.Contains(content));
    }

    private void MarkQuestionUsed(QuestionData question)
    {
        string questionId = (question.questionId ?? string.Empty).Trim();
        string content = (question.content ?? string.Empty).Trim();

        if (!string.IsNullOrEmpty(questionId))
            usedQuestionIds.Add(questionId);
        if (!string.IsNullOrEmpty(content))
            usedQuestionContents.Add(content);
    }
}