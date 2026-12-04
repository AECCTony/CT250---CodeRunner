using System.Collections;
using UnityEngine;

public class EnemyQuizTrigger : MonoBehaviour
{
    [Header("Question Selection")]
    [Tooltip("Nhập một hoặc nhiều chủ đề, phân cách bằng dấu phẩy. Ví dụ: basic, loop, ifElse")]
    [SerializeField] private string questionTopic = "loop";
    [SerializeField] private QuestionDifficulty questionDifficulty = QuestionDifficulty.Easy;

    [Header("Boss")]
    [SerializeField] private bool isBoss;
    [SerializeField, Min(1)] private int bossQuestionCount = 5;
    [SerializeField, Min(1f)] private float bossTimeLimit = 30f;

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

    public bool IsBoss => isBoss;
    public int BossQuestionCount => Mathf.Max(1, bossQuestionCount);
    public float BossTimeLimit => Mathf.Max(1f, bossTimeLimit);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;

        if (!other.CompareTag("Player")) return;

        if (QuizManager.Instance == null) return;

        if (!LoadNextQuestion())
            return;

        if (QuizManager.Instance.ShowQuiz(this))
            hasTriggered = true;
    }

    public bool LoadNextQuestion()
    {
        if (QuestionBank.Instance == null)
        {
            Debug.LogError("Không tìm thấy QuestionBank!");
            return false;
        }

        selectedQuestion = QuestionBank.Instance.GetRandomQuestion(
            questionTopic,
            questionDifficulty.ToString().ToLowerInvariant()
        );

        if (selectedQuestion == null)
            return false;

        if (selectedQuestion.answers == null ||
            selectedQuestion.answers.Length != 4 ||
            selectedQuestion.correctAnswerIndex < 0 ||
            selectedQuestion.correctAnswerIndex >= 4)
        {
            Debug.LogError("Invalid question data for enemy quiz.");
            return false;
        }

        selectedQuestion.usageCount++;
        question = selectedQuestion.content;
        answers = selectedQuestion.answers;
        correctAnswerIndex = selectedQuestion.correctAnswerIndex;
        return true;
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
