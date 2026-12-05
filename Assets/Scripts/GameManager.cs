using System;
using System.Collections.Generic;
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
    public float playTime;

    // Danh sách sách đã mở khóa (file save cũ không có field này -> đọc ra rỗng)
    public List<string> unlockedTopics = new List<string>();
}

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI chipText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Play Time")]
    [SerializeField] private string mainMenuSceneName = "Main Menu";
    private float playTime;          // giây
    private bool isTimerRunning;

    private int chipcount;
    private int score;
    private int currentSlot;
    private string currentPlayerName = "Player";

    // Mốc chip và điểm lúc bắt đầu màn (dùng khi chết để trả về)
    private int chipAtLevelStart;
    private int scoreAtLevelStart;

    // Sách đã mở khóa hiện tại (đọc từ save, dùng khi BookUnlockManager chưa tồn tại)
    private List<string> savedUnlockedTopics = new List<string>();

    // Mốc sách đã mở khóa lúc bắt đầu màn (dùng khi chết để trả về)
    private List<string> unlockedTopicsAtLevelStart = new List<string>();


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
        unlockedTopicsAtLevelStart = CollectUnlockedTopics();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Chỉ đếm giờ khi đang ở trong màn chơi
        isTimerRunning = scene.name != mainMenuSceneName;

        FindUIReferences();
        UpdateChip();
        UpdateScore();
        UpdateLevel();
    }

    // Chuyển scene có hiệu ứng nếu có SceneController, không thì chuyển thẳng
    private void GoToScene(int buildIndex)
    {
        if (SceneController.Instance != null)
            SceneController.Instance.LoadScene(buildIndex);
        else
            SceneManager.LoadScene(buildIndex);
    }

    // =====================================
    // SÁCH ĐÃ MỞ KHÓA
    // =====================================

    // Lấy danh sách sách đang mở khóa (cập nhật cache nếu manager đang tồn tại)
    private List<string> CollectUnlockedTopics()
    {
        if (BookUnlockManager.Instance != null)
            savedUnlockedTopics = BookUnlockManager.Instance.GetUnlockedTopics();

        return new List<string>(savedUnlockedTopics);
    }

    // Áp danh sách đã lưu vào BookUnlockManager (BookUnlockManager.Awake cũng gọi hàm này)
    public void ApplyUnlockedTopics()
    {
        if (BookUnlockManager.Instance != null)
            BookUnlockManager.Instance.SetUnlockedTopics(savedUnlockedTopics);
    }

    // Gọi khi người chơi hoàn thành màn, trước khi load màn sau
    public void SaveProgress()
    {
        chipAtLevelStart = chipcount;
        scoreAtLevelStart = score;
        unlockedTopicsAtLevelStart = CollectUnlockedTopics();
    }

    // Gọi khi người chơi chết: trả chip, điểm, máu, sách về mốc đầu màn rồi chơi lại màn
    public void RestartLevel()
    {
        chipcount = chipAtLevelStart;
        score = scoreAtLevelStart;
        currentPlayerHealth = maxPlayerHealth;

        // Trả sách về mốc đầu màn (sách mua trong màn này sẽ bị mất, cùng lúc chip được hoàn lại)
        savedUnlockedTopics = new List<string>(unlockedTopicsAtLevelStart);
        ApplyUnlockedTopics();

        GoToScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Gọi khi người chơi chết: trừ điểm + lưu game ở trạng thái đầu màn
    public void OnPlayerDeath(int scorePenalty)
    {
        // Trừ cả điểm hiện tại lẫn mốc đầu màn để RestartLevel() không xóa mất phần bị trừ
        score = Mathf.Max(0, score - scorePenalty);
        scoreAtLevelStart = Mathf.Max(0, scoreAtLevelStart - scorePenalty);
        UpdateScore();

        // Lưu đúng trạng thái sẽ có sau khi chơi lại màn (chip/điểm/sách đầu màn, máu đầy)
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        string sceneName = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(sceneIndex));

        SaveData data = new SaveData
        {
            slotIndex = currentSlot,
            sceneBuildIndex = sceneIndex,
            sceneName = sceneName,
            chipCount = chipAtLevelStart,
            score = scoreAtLevelStart,
            currentPlayerHealth = maxPlayerHealth,
            maxPlayerHealth = maxPlayerHealth,
            playerName = currentPlayerName,
            playTime = playTime,
            unlockedTopics = new List<string>(unlockedTopicsAtLevelStart)
        };

        File.WriteAllText(GetSaveFilePath(currentSlot), JsonUtility.ToJson(data, true));
    }

    //Bộ đếm thời gian chơi game----------------------------------------------------------------
    private void Update()
    {
        if (Instance != this) return;

        // Time.deltaTime = 0 khi pause (timeScale = 0), nên thời gian tạm dừng không bị tính
        if (isTimerRunning)
            playTime += Time.deltaTime;
    }

    public float GetPlayTime()
    {
        return playTime;
    }

    // Định dạng giây -> 00:00:00 (giờ:phút:giây)
    public static string FormatTime(float seconds)
    {
        int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
        int h = total / 3600;
        int m = (total % 3600) / 60;
        int s = total % 60;
        return $"{h:00}:{m:00}:{s:00}";
    }
    //Cho leaderboard
    public int GetScore()
    {
        return score;
    }

    public string GetPlayerName()
    {
        return currentPlayerName;
    }

    public void StopTimer()
    {
        isTimerRunning = false;
    }
    //----------------------------------------------------------------------------------------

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

        List<string> topics = CollectUnlockedTopics();

        chipAtLevelStart = chipcount;
        scoreAtLevelStart = score;
        unlockedTopicsAtLevelStart = new List<string>(topics);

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
            playerName = currentPlayerName,
            playTime = playTime,
            unlockedTopics = topics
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
        playTime = data.playTime;

        // Nạp sách đã mở khóa; mốc đầu màn = đúng trạng thái vừa load
        savedUnlockedTopics = data.unlockedTopics ?? new List<string>();
        unlockedTopicsAtLevelStart = new List<string>(savedUnlockedTopics);
        ApplyUnlockedTopics();

        GoToScene(data.sceneBuildIndex);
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
        playTime = 0f;
        chipAtLevelStart = 0;
        scoreAtLevelStart = 0;
        currentPlayerHealth = maxPlayerHealth;

        // Xóa sách đã mở khóa của lần chơi trước
        savedUnlockedTopics = new List<string>();
        unlockedTopicsAtLevelStart = new List<string>();
        BookUnlockManager.Instance?.SetUnlockedTopics(null);

        SaveGame(firstLevelBuildIndex, currentSlot);
        GoToScene(firstLevelBuildIndex);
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

    // Xóa file save của slot người chơi đang dùng (gọi khi thắng game)
    public void DeleteCurrentSave()
    {
        DeleteSaveFile(currentSlot);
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
