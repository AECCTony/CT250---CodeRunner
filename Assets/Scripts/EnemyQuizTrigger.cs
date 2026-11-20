using System.Collections;
using System.Collections;
using UnityEngine;

public class EnemyQuizTrigger : MonoBehaviour
{
    [Header("Question Selection")]
    [Tooltip("Ví dụ: loop, basic, ifElse")]
    [SerializeField] private string questionTopic = "loop";
    [SerializeField] private QuestionDifficulty questionDifficulty = QuestionDifficulty.Easy;

    [Header("Question")]
    [TextArea(2, 4)]
    public string question = "2x + 4 = 10. Find x?";

    [Header("Answers")]
    public string[] answers = new string[4]
    {
        "2", "3", "4", "5"
    };

    [Range(0, 3)]
    public int correctAnswerIndex = 1;

    private bool hasTriggered = false;
    private QuestionData selectedQuestion;

  private void OnTriggerEnter2D(Collider2D other)
    {
    if (hasTriggered) return;

    if (!other.CompareTag("Player")) return;

    if (QuizManager.Instance == null) return;

    if (QuestionBank.Instance == null)
    {
        Debug.LogError("Không tìm thấy QuestionBank!");
        return;
    }

    // Chỉ lấy câu hỏi nếu quái chưa có câu hỏi
    if (selectedQuestion == null)
    {
        selectedQuestion = QuestionBank.Instance.GetRandomQuestion(
            questionTopic,
            questionDifficulty.ToString().ToLowerInvariant()
        );

        if (selectedQuestion == null)
            return;

        selectedQuestion.usageCount++;
    }

    // Sử dụng lại câu hỏi đã lưu
    question = selectedQuestion.content;
    answers = selectedQuestion.answers;
    correctAnswerIndex = selectedQuestion.correctAnswerIndex;

    if (QuizManager.Instance.ShowQuiz(this))
    {
        hasTriggered = true;
    }
    }

    public void ResetQuiz()
    {
        hasTriggered = false;
    }

    [Header("Death Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private float deathDuration = 0.8f;

    private bool isDead = false;

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            col.enabled = false;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        yield return new WaitForSeconds(deathDuration);

        Destroy(gameObject);
    }

}

public enum QuestionDifficulty
{
    Easy,
    Medium,
    Hard
}
