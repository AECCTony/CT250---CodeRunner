using UnityEngine;

public class MapQuestionTopic : MonoBehaviour
{
    [SerializeField] private string topicId = "if_else";

    private void Start()
    {
        if (QuestionBank.Instance != null)
        {
            QuestionBank.Instance.SetCurrentTopic(topicId);
        }
        else
        {
            Debug.LogError("Không tìm thấy QuestionBank!");
        }
    }
}