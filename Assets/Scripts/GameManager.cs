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
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        // Implement Singleton pattern to persist across scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Keep this object when loading new scenes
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

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PickChip(int points)
    {
        chipcount++;
        score += points;
        UpdateChip();
        UpdateScore();
    }
    private void UpdateChip()
    {
        chipText.text = chipcount.ToString();
    }
    private void UpdateScore()
    {
        scoreText.text = score.ToString();
    }
    private void UpdateLevel()
    {
        levelText.text = "Màn "+SceneManager.GetActiveScene().name;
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
