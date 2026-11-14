using System;

[Serializable]
public class QuestionData
{
    public string questionId;
    public string topicId;
    public string content;
    public string knowledgeGroup;
    public string difficulty;
    public int timeLimitSeconds;
    public string[] answers;
    public int correctAnswerIndex;
    public int usageCount;
}