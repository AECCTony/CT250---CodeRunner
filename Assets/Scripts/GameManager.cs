using System;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class SaveData
{
    public int slotIndex;
    public int sceneBuildIndex;
    public string sceneName;
    public int chipCount;
    public int score;
    public int currentPlayerHealth;
    public int maxPlayerHealth;
    public string playerName;
}

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI chipText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI scoreText;

    private int chipcount;
    private int score;
    private int currentSlot;
    private string currentPlayerName = "Player";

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

    // Hàm trả về đường dẫn file theo từng slot
    private string GetSaveFilePath(int slot)
    {
        return Path.Combine(Application.persistentDataPath, $"save_slot_{slot}.json");
    }

    // Lưu game vào slot hiện tại (hoặc slot chỉ định)
    public void SaveGame(int nextSceneIndex, int slot)
    {
        if (slot != -1) currentSlot = slot;

        chipAtLevelStart = chipcount;
        scoreAtLevelStart = score;

        int sceneToSave = (nextSceneIndex >= 0) ? nextSceneIndex : SceneManager.GetActiveScene().buildIndex;
        string scenePath = SceneUtility.GetScenePathByBuildIndex(sceneToSave);
        string sceneName = Path.GetFileNameWithoutExtension(scenePath);
        SaveData data = new SaveData
        {
            slotIndex = currentSlot,
            sceneBuildIndex = sceneToSave,
            sceneName = sceneName,
            chipCount = chipcount,
            score = score,
            currentPlayerHealth = currentPlayerHealth,
            maxPlayerHealth = maxPlayerHealth,
            playerName = currentPlayerName
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(GetSaveFilePath(currentSlot), json);
    }

    // Tải game từ một slot cụ thể
    public bool LoadGame(int slot)
    {
        currentSlot = slot;
        string path = GetSaveFilePath(currentSlot);

        if (!File.Exists(path)) return false;

        string json = File.ReadAllText(path);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        chipcount = data.chipCount;
        score = data.score;
        chipAtLevelStart = data.chipCount;
        scoreAtLevelStart = data.score;
        maxPlayerHealth = data.maxPlayerHealth;
        currentPlayerHealth = data.currentPlayerHealth;
        currentPlayerName = data.playerName;

        SceneManager.LoadScene(data.sceneBuildIndex);
        return true;
    }

    // Bắt đầu game mới ở một slot chọn trước
    public void NewGame(int slot, int firstLevelBuildIndex = 0, string playerNameInput = "")
    {
        currentSlot = slot;
        DeleteSaveFile(currentSlot);
        // Cập nhật tên người chơi nếu có truyền vào
        if (!string.IsNullOrEmpty(playerNameInput))
        {
            currentPlayerName = playerNameInput;
        }
        else
        {
            currentPlayerName = "Player"; // Tên mặc định nếu trống
        }
        chipcount = 0;
        score = 0;
        chipAtLevelStart = 0;
        scoreAtLevelStart = 0;
        currentPlayerHealth = maxPlayerHealth;
        SaveGame(firstLevelBuildIndex, currentSlot);
        SceneManager.LoadScene(firstLevelBuildIndex);
    }

    // Kiểm tra xem slot có dữ liệu hay không
    public bool HasSaveFile(int slot)
    {
        return File.Exists(GetSaveFilePath(slot));
    }

    // Xóa file save của slot
    public void DeleteSaveFile(int slot)
    {
        string path = GetSaveFilePath(slot);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    // Lấy thông tin tóm tắt của slot (dùng để hiển thị lên UI chọn màn/slot)
    public SaveData GetSaveSlotInfo(int slot)
    {
        string path = GetSaveFilePath(slot);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<SaveData>(json);
        }
        return null; // Slot trống
    }
    public void SetPlayerName(string name)
    {
        if (!string.IsNullOrEmpty(name))
        {
            currentPlayerName = name;
        }
    }
}