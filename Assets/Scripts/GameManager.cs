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

    [Header("Player Health Storage")]
    public int maxPlayerHealth = 3;
    public int currentPlayerHealth; // Lưu lượng máu hiện tại qua các màn

    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        // Implement Singleton pattern to persist across scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Keep this object when loading new scenes
            currentPlayerHealth = maxPlayerHealth; // Khởi tạo máu ban đầu
            SceneManager.sceneLoaded += OnSceneLoaded; // Listen to when a new scene loads
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate GameManager if going back or reloading
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe from the event to avoid memory leaks
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    // Called automatically whenever a new scene is loaded
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindUIReferences();
        UpdateChip();
        UpdateScore();
        UpdateLevel();
    }
    void Start()
    {
        FindUIReferences();
        UpdateChip();
        UpdateScore();
        UpdateLevel();
    }

    public void PickChip(int points)
    {
        chipcount++;
        score += points;
        UpdateChip();
        UpdateScore();
    }
    public void KillEnemy(int points,int chips)
    {
        chipcount += chips;
        score += points;
        UpdateChip();
        UpdateScore();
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
}