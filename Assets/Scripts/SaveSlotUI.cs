using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SlotUI : MonoBehaviour
{
    [Header("Cấu hình Slot")]
    public int slotNumber;
    public NewGameUI NewGameUI;
    public ConfirmDeleteUI confirmDeleteUI; // <--- THÊM MỚI: Tham chiếu đến bảng xác nhận xóa

    [Header("UI References")]
    public TextMeshProUGUI slotInfoText;
    public Button deleteButton;
    [SerializeField] private GameObject saveSlotPanel;

    void Start()
    {
        if (deleteButton != null)
        {
            deleteButton.onClick.RemoveAllListeners();
            deleteButton.onClick.AddListener(OnDeleteClicked);
        }

        UpdateUI();
    }

    void OnEnable()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (GameManager.Instance == null) return;

        SaveData data = GameManager.Instance.GetSaveSlotInfo(slotNumber);

        if (data != null)
        {
            slotInfoText.text = $"Tên: {data.playerName}\n" +
                $"Màn: {data.sceneName}\n" +
                $"Điểm: {data.score}\n" +
                $"Thời gian: {GameManager.FormatTime(data.playTime)}";

            if (deleteButton != null)
                deleteButton.gameObject.SetActive(true);
        }
        else
        {
            slotInfoText.text = $"Slot {slotNumber}\n[ New Game ]";

            if (deleteButton != null)
                deleteButton.gameObject.SetActive(false);
        }
    }

    public void OnSlotClicked()
    {
        if (GameManager.Instance == null) return;

        if (GameManager.Instance.HasSaveFile(slotNumber))
        {
            GameManager.Instance.LoadGame(slotNumber);
        }
        else
        {
            NewGameUI.OpenInputNamePanel(slotNumber);
        }
    }

    public void OnDeleteClicked()
    {
        if (confirmDeleteUI != null)
        {
            confirmDeleteUI.OpenConfirmPanel(this);
            saveSlotPanel.SetActive(false);
        }
    }
}