
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizManager : MonoBehaviour
{
    public static QuizManager Instance { get; private set; }

    // Event thông báo khi Player trả lời sai
    public static event Action<int> OnWrongAnswer;

    [Header("Quiz UI")]
    [SerializeField] private GameObject quizPanel;
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private Button[] answerButtons;

    [Header("Settings")]
    [SerializeField] private int wrongAnswerDamage = 1;
    [SerializeField] private float resultDelay = 1f;

    [Header("Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color correctColor = Color.green;
    [SerializeField] private Color wrongColor = Color.red;

    private EnemyQuizTrigger currentEnemy;
    private bool answered;
    private float previousTimeScale;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        quizPanel.SetActive(false);
    }

    public bool ShowQuiz(EnemyQuizTrigger enemy)
    {
        if (currentEnemy != null || enemy == null)
            return false;

        if (answerButtons.Length != 4 ||
            enemy.answers == null ||
            enemy.answers.Length != 4 ||
            enemy.correctAnswerIndex < 0 ||
            enemy.correctAnswerIndex >= 4)
        {
            Debug.LogError("Invalid quiz configuration!");
            return false;
        }

        currentEnemy = enemy;
        answered = false;

        questionText.text = enemy.question;

        for (int i = 0; i < 4; i++)
        {
            int index = i;
            Button button = answerButtons[i];

            button.interactable = true;
            button.transition = Selectable.Transition.None;
            button.image.color = normalColor;

            button.GetComponentInChildren<TMP_Text>().text =
                enemy.answers[i];

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(
                () => CheckAnswer(index)
            );
        }

        quizPanel.SetActive(true);

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        return true;
    }

    private void CheckAnswer(int selectedIndex)
    {
        if (answered || currentEnemy == null)
            return;

        answered = true;

        bool isCorrect =
            selectedIndex == currentEnemy.correctAnswerIndex;

        answerButtons[selectedIndex].image.color =
            isCorrect ? correctColor : wrongColor;

        foreach (Button button in answerButtons)
            button.interactable = false;

        StartCoroutine(CompleteQuiz(isCorrect));
    }

    private IEnumerator CompleteQuiz(bool isCorrect)
    {
        yield return new WaitForSecondsRealtime(resultDelay);

        EnemyQuizTrigger enemy = currentEnemy;
        currentEnemy = null;

        quizPanel.SetActive(false);
        Time.timeScale = previousTimeScale;

        if (isCorrect)
        {
            if (enemy != null)
            {
                enemy.Die();
                GameManager.Instance.KillEnemy(100, 1);
            }
                
        }
        else
        {
            // Thông báo cho hệ thống máu của Player
            OnWrongAnswer?.Invoke(wrongAnswerDamage);

  
            if (enemy != null)
                enemy.ResetQuiz();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            if (currentEnemy != null)
                Time.timeScale = previousTimeScale;

            Instance = null;
        }
    }
}
