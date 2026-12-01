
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
    public static event Action<int> OnBossWrongAnswer;

    [Header("Quiz UI")]
    [SerializeField] private GameObject quizPanel;
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private TMP_Text timerText;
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
    private bool bossQuiz;
    private int bossQuestionNumber;
    private float bossTimeRemaining;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (timerText != null)
        {
            RectTransform timerRect = timerText.rectTransform;
            timerRect.anchorMin = Vector2.one;
            timerRect.anchorMax = Vector2.one;
            timerRect.pivot = Vector2.one;
            timerRect.anchoredPosition = new Vector2(-24f, -24f);
            timerText.gameObject.SetActive(false);
        }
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
        bossQuiz = enemy.IsBoss;
        bossQuestionNumber = 1;
        bossTimeRemaining = enemy.BossTimeLimit;

        DisplayQuestion();
        quizPanel.SetActive(true);

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        return true;
    }

    private void DisplayQuestion()
    {
        questionText.text = currentEnemy.question;

        for (int i = 0; i < 4; i++)
        {
            int index = i;
            Button button = answerButtons[i];

            button.interactable = true;
            button.transition = Selectable.Transition.None;
            button.image.color = normalColor;

            button.GetComponentInChildren<TMP_Text>().text =
                currentEnemy.answers[i];

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(
                () => CheckAnswer(index)
            );
        }

        UpdateBossTimerDisplay();
    }

    private void Update()
    {
        if (!bossQuiz || answered || currentEnemy == null)
            return;

        bossTimeRemaining -= Time.unscaledDeltaTime;
        UpdateBossTimerDisplay();

        if (bossTimeRemaining <= 0f)
            CompleteAnswer(false, -1);
    }

    private void UpdateBossTimerDisplay()
    {
        if (!bossQuiz || currentEnemy == null)
            return;

        string timer = "Câu " + bossQuestionNumber + "/" +
                       currentEnemy.BossQuestionCount + " - " +
                       Mathf.CeilToInt(bossTimeRemaining) + "s";

        if (timerText != null)
        {
            timerText.gameObject.SetActive(true);
            timerText.text = timer;
        }
        else
            questionText.text = timer + "\n" + currentEnemy.question;
    }

    private void CheckAnswer(int selectedIndex)
    {
        if (answered || currentEnemy == null)
            return;

        bool isCorrect = selectedIndex == currentEnemy.correctAnswerIndex;
        CompleteAnswer(isCorrect, selectedIndex);
    }

    private void CompleteAnswer(bool isCorrect, int selectedIndex)
    {
        if (answered || currentEnemy == null)
            return;

        answered = true;

        if (selectedIndex >= 0)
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
        if (enemy == null)
        {
            EndQuiz();
            yield break;
        }

        if (!isCorrect)
        {
            if (bossQuiz)
                OnBossWrongAnswer?.Invoke(wrongAnswerDamage);
            else
                OnWrongAnswer?.Invoke(wrongAnswerDamage);
        }

        if (currentEnemy != enemy)
            yield break;

        if (bossQuiz && !isCorrect)
        {
            answered = false;
            bossTimeRemaining = enemy.BossTimeLimit;
            DisplayQuestion();
            yield break;
        }

        if (bossQuiz && bossQuestionNumber < enemy.BossQuestionCount)
        {
            if (enemy.LoadNextQuestion())
            {
                bossQuestionNumber++;
                bossTimeRemaining = enemy.BossTimeLimit;
                answered = false;
                DisplayQuestion();
                yield break;
            }

            Debug.LogError("Boss quiz ended because another question could not be loaded.");
            EndQuiz();
            enemy.ResetQuiz();
            yield break;
        }

        bool defeatedBoss = bossQuiz;
        EndQuiz();
        if (defeatedBoss || isCorrect)
        {
            enemy.Die();
            if (GameManager.Instance != null)
                GameManager.Instance.KillEnemy(100, 1);
        }
        else
            enemy.ResetQuiz();
    }

    private void EndQuiz()
    {
        currentEnemy = null;
        quizPanel.SetActive(false);
        Time.timeScale = previousTimeScale;
        bossQuiz = false;
        if (timerText != null)
        {
            timerText.text = string.Empty;
            timerText.gameObject.SetActive(false);
        }
    }

    public void AbortBossQuiz()
    {
        if (!bossQuiz)
            return;

        EnemyQuizTrigger enemy = currentEnemy;
        StopAllCoroutines();
        if (enemy != null)
            enemy.ResetQuiz();
        EndQuiz();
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
