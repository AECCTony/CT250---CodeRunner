using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Một dòng trong túi đồ khi lưu file (JsonUtility không lưu được Dictionary)
[System.Serializable]
public class InventoryEntry
{
    public string itemName;
    public int quantity;
}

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

    // Vật phẩm đã mua trong túi đồ (file save cũ không có field này -> đọc ra rỗng)
    public List<InventoryEntry> inventoryItems = new List<InventoryEntry>();

    // Người chơi đang có khiên hay không (file save cũ không có field này -> false)
    public bool hasShield;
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

    // Túi đồ hiện tại: key = itemName, value = số lượng
    private Dictionary<string, int> inventory = new Dictionary<string, int>();

    // Mốc túi đồ lúc bắt đầu màn (dùng khi chết để trả về)
    private Dictionary<string, int> inventoryAtLevelStart = new Dictionary<string, int>();

    // Trạng thái khiên hiện tại và mốc lúc bắt đầu màn
    private bool hasShield;
    private bool hasShieldAtLevelStart;

    // Máu tối đa lúc bắt đầu màn (dùng khi chết để trả về: tim mua trong màn bị thu hồi cùng lúc chip được hoàn lại)
    private int maxHealthAtLevelStart;

    // Máu tối đa mặc định (giá trị gán trong Inspector), dùng cho game mới / file save cũ
    private int defaultMaxHealth;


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
            defaultMaxHealth = Mathf.Max(1, maxPlayerHealth);
            maxHealthAtLevelStart = maxPlayerHealth;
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
        inventoryAtLevelStart = CloneInventory(inventory);
        hasShieldAtLevelStart = hasShield;
        maxHealthAtLevelStart = maxPlayerHealth;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Chỉ đếm giờ khi đang ở trong màn chơi
        isTimerRunning = scene.name != mainMenuSceneName;

        FindUIReferences();
        UpdateChip();
        UpdateScore();
        UpdateLevel();

        // Thử áp khiên ngay (nếu PlayerShield chưa kịp tạo thì
        // PlayerShield.Start sẽ gọi lại ApplyShieldToPlayer)
        ApplyShieldToPlayer();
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
    // KHIÊN
    // =====================================

    public bool HasShield
    {
        get { return hasShield; }
    }

    // Gọi khi mua khiên (true) hoặc khi khiên bị vỡ (false)
    public void SetShield(bool value)
    {
        hasShield = value;
    }

    // Bật lại khiên cho Player nếu đang sở hữu (gọi từ PlayerShield.Start)
    public void ApplyShieldToPlayer()
    {
        if (!hasShield) return;

        if (PlayerShield.Instance != null && !PlayerShield.Instance.HasShield)
            PlayerShield.Instance.ActivateShield();
    }

    // =====================================
    // TÚI ĐỒ (VẬT PHẨM ĐÃ MUA)
    // =====================================

    public int GetItemCount(string itemKey)
    {
        if (string.IsNullOrEmpty(itemKey)) return 0;
        return inventory.TryGetValue(itemKey, out int count) ? count : 0;
    }

    public void AddItem(string itemKey, int amount = 1)
    {
        if (string.IsNullOrEmpty(itemKey) || amount <= 0) return;

        if (inventory.ContainsKey(itemKey))
            inventory[itemKey] += amount;
        else
            inventory.Add(itemKey, amount);
    }

    public bool RemoveItem(string itemKey, int amount = 1)
    {
        if (string.IsNullOrEmpty(itemKey) || amount <= 0) return false;
        if (GetItemCount(itemKey) < amount) return false;

        inventory[itemKey] -= amount;

        if (inventory[itemKey] <= 0)
            inventory.Remove(itemKey);

        return true;
    }

    // Trả về bản sao danh sách túi đồ để ShopManager hiển thị
    public List<KeyValuePair<string, int>> GetInventoryEntries()
    {
        return new List<KeyValuePair<string, int>>(inventory);
    }

    private Dictionary<string, int> CloneInventory(Dictionary<string, int> source)
    {
        return source != null
            ? new Dictionary<string, int>(source)
            : new Dictionary<string, int>();
    }

    private List<InventoryEntry> InventoryToList(Dictionary<string, int> source)
    {
        List<InventoryEntry> list = new List<InventoryEntry>();

        foreach (var pair in source)
        {
            if (pair.Value <= 0) continue;

            list.Add(new InventoryEntry
            {
                itemName = pair.Key,
                quantity = pair.Value
            });
        }

        return list;
    }

    private Dictionary<string, int> ListToInventory(List<InventoryEntry> list)
    {
        Dictionary<string, int> dict = new Dictionary<string, int>();

        if (list == null) return dict;

        foreach (InventoryEntry entry in list)
        {
            if (entry == null ||
                string.IsNullOrEmpty(entry.itemName) ||
                entry.quantity <= 0)
                continue;

            if (dict.ContainsKey(entry.itemName))
                dict[entry.itemName] += entry.quantity;
            else
                dict.Add(entry.itemName, entry.quantity);
        }

        return dict;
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

    // =====================================
    // MÁU
    // =====================================

    // Gọi khi máu tối đa / máu hiện tại thay đổi (mua tim, hồi máu...)
    // Luôn giữ 1 <= max và 0 <= current <= max
    public void SetPlayerHealth(int current, int max)
    {
        maxPlayerHealth = Mathf.Max(1, max);
        currentPlayerHealth = Mathf.Clamp(current, 0, maxPlayerHealth);
    }

    // Gọi khi người chơi hoàn thành màn, trước khi load màn sau
    public void SaveProgress()
    {
        chipAtLevelStart = chipcount;
        scoreAtLevelStart = score;
        unlockedTopicsAtLevelStart = CollectUnlockedTopics();
        inventoryAtLevelStart = CloneInventory(inventory);
        hasShieldAtLevelStart = hasShield;
        maxHealthAtLevelStart = maxPlayerHealth;
    }

    // Gọi khi người chơi chết: trả chip, điểm, máu tối đa, sách, vật phẩm, khiên về mốc đầu màn rồi chơi lại màn
    public void RestartLevel()
    {
        chipcount = chipAtLevelStart;
        score = scoreAtLevelStart;

        // Trả máu tối đa về mốc đầu màn (tim mua trong màn bị thu hồi, chip đã được hoàn lại),
        // rồi hồi đầy máu. Phải gán max TRƯỚC khi gán máu hiện tại.
        maxPlayerHealth = Mathf.Max(1, maxHealthAtLevelStart);
        currentPlayerHealth = maxPlayerHealth;

        // Trả sách về mốc đầu màn (sách mua trong màn này sẽ bị mất, cùng lúc chip được hoàn lại)
        savedUnlockedTopics = new List<string>(unlockedTopicsAtLevelStart);
        ApplyUnlockedTopics();

        // Trả túi đồ về mốc đầu màn (đồ mua trong màn bị mất, đồ đã dùng được trả lại)
        inventory = CloneInventory(inventoryAtLevelStart);

        // Trả khiên về mốc đầu màn (khiên mua trong màn bị thu hồi, khiên đã vỡ được trả lại)
        hasShield = hasShieldAtLevelStart;

        // Cập nhật UI ngay, tránh hiện số cũ trong lúc chờ load scene
        UpdateChip();
        UpdateScore();

        // Phòng trường hợp màn hình chết đã pause game
        Time.timeScale = 1f;

        GoToScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Gọi khi người chơi chết: trừ điểm + lưu game ở trạng thái đầu màn
    public void OnPlayerDeath(int scorePenalty)
    {
        // Trừ cả điểm hiện tại lẫn mốc đầu màn để RestartLevel() không xóa mất phần bị trừ
        score = Mathf.Max(0, score - scorePenalty);
        scoreAtLevelStart = Mathf.Max(0, scoreAtLevelStart - scorePenalty);
        UpdateScore();

        // Lưu đúng trạng thái sẽ có sau khi chơi lại màn (chip/điểm/sách/đồ/khiên/máu tối đa đầu màn, máu đầy)
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        string sceneName = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(sceneIndex));

        // Máu tối đa đúng với mốc đầu màn (không lưu tim vừa mua trong màn khi chip đã được hoàn lại)
        int savedMaxHealth = Mathf.Max(1, maxHealthAtLevelStart);

        SaveData data = new SaveData
        {
            slotIndex = currentSlot,
            sceneBuildIndex = sceneIndex,
            sceneName = sceneName,
            chipCount = chipAtLevelStart,
            score = scoreAtLevelStart,
            currentPlayerHealth = savedMaxHealth,
            maxPlayerHealth = savedMaxHealth,
            playerName = currentPlayerName,
            playTime = playTime,
            unlockedTopics = new List<string>(unlockedTopicsAtLevelStart),
            inventoryItems = InventoryToList(inventoryAtLevelStart),
            hasShield = hasShieldAtLevelStart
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
        inventoryAtLevelStart = CloneInventory(inventory);
        hasShieldAtLevelStart = hasShield;
        maxHealthAtLevelStart = maxPlayerHealth;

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
            currentPlayerHealth = Mathf.Clamp(currentPlayerHealth, 1, Mathf.Max(1, maxPlayerHealth)),
            maxPlayerHealth = Mathf.Max(1, maxPlayerHealth),
            playerName = currentPlayerName,
            playTime = playTime,
            unlockedTopics = topics,
            inventoryItems = InventoryToList(inventory),
            hasShield = hasShield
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

        // File save cũ / hỏng có thể có máu = 0 -> dùng giá trị mặc định
        int loadedMax = data.maxPlayerHealth > 0 ? data.maxPlayerHealth : defaultMaxHealth;
        int loadedCurrent = data.currentPlayerHealth > 0 ? data.currentPlayerHealth : loadedMax;
        SetPlayerHealth(loadedCurrent, loadedMax);
        maxHealthAtLevelStart = maxPlayerHealth;

        currentPlayerName = data.playerName;
        playTime = data.playTime;

        // Nạp sách đã mở khóa; mốc đầu màn = đúng trạng thái vừa load
        savedUnlockedTopics = data.unlockedTopics ?? new List<string>();
        unlockedTopicsAtLevelStart = new List<string>(savedUnlockedTopics);
        ApplyUnlockedTopics();

        // Nạp túi đồ; mốc đầu màn = đúng trạng thái vừa load
        inventory = ListToInventory(data.inventoryItems);
        inventoryAtLevelStart = CloneInventory(inventory);

        // Nạp khiên; mốc đầu màn = đúng trạng thái vừa load
        hasShield = data.hasShield;
        hasShieldAtLevelStart = hasShield;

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

        // Trả máu tối đa về mặc định (không giữ tim đã nâng cấp của lần chơi trước)
        SetPlayerHealth(defaultMaxHealth, defaultMaxHealth);
        maxHealthAtLevelStart = maxPlayerHealth;

        // Xóa sách đã mở khóa của lần chơi trước
        savedUnlockedTopics = new List<string>();
        unlockedTopicsAtLevelStart = new List<string>();
        BookUnlockManager.Instance?.SetUnlockedTopics(null);

        // Xóa túi đồ của lần chơi trước
        inventory = new Dictionary<string, int>();
        inventoryAtLevelStart = new Dictionary<string, int>();

        // Xóa khiên của lần chơi trước
        hasShield = false;
        hasShieldAtLevelStart = false;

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