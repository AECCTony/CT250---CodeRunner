using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI chipText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI scoreText;

    private int chipcount;
    private int score;

    // Mốc chip và điểm lúc bắt đầu màn (dùng khi chết để trả về)
    private int chipAtLevelStart;
    private int scoreAtLevelStart;

    [Header("Player Health Storage")]
    public int maxPlayerHealth = 3;
    public int currentPlayerHealth; // Lưu lượng máu hiện tại qua các màn

    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            currentPlayerHealth = maxPlayerHealth;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    void Start()
    {
        FindUIReferences();
        UpdateChip();
        UpdateScore();
        UpdateLevel();

        // Mốc cho màn đầu tiên
        chipAtLevelStart = chipcount;
        scoreAtLevelStart = score;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindUIReferences();
        UpdateChip();
        UpdateScore();
        UpdateLevel();
    }

    // Gọi khi người chơi hoàn thành màn, trước khi load màn sau
    public void SaveProgress()
    {
        chipAtLevelStart = chipcount;
        scoreAtLevelStart = score;
    }

    // Gọi khi người chơi chết: trả chip, điểm, máu về mốc đầu màn rồi chơi lại màn
    public void RestartLevel()
    {
        chipcount = chipAtLevelStart;
        score = scoreAtLevelStart;
        currentPlayerHealth = maxPlayerHealth;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PickChip(int points)
    {
        chipcount++;
        score += points;
        UpdateChip();
        UpdateScore();
    }

    public void KillEnemy(int points, int chips)
    {
        chipcount += chips;
        score += points;
        UpdateChip();
        UpdateScore();
    }

    public int GetChips()
    {
        return chipcount;
    }

    public bool SpendChips(int amount)
    {
        if (amount < 0 || chipcount < amount)
        {
            return false;
        }

        chipcount -= amount;
        UpdateChip();
        return true;
    }

    private void UpdateChip()
    {
        if (chipText != null) chipText.text = chipcount.ToString();
    }

    private void UpdateScore()
    {
        if (scoreText != null) scoreText.text = score.ToString();
    }

    private void UpdateLevel()
    {
        if (levelText != null) levelText.text = "Màn " + SceneManager.GetActiveScene().name;
    }

    private void FindUIReferences()
    {
        if (chipText == null)
            chipText = GameObject.Find("ChipText")?.GetComponent<TextMeshProUGUI>();

        if (scoreText == null)
            scoreText = GameObject.Find("ScoreText")?.GetComponent<TextMeshProUGUI>();

        if (levelText == null)
            levelText = GameObject.Find("LevelText")?.GetComponent<TextMeshProUGUI>();
    }
}