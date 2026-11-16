using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ConfirmDeleteUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject confirmPanel;      // Panel xác nhận xóa (mặc định tắt)
    [SerializeField] private TextMeshProUGUI messageText;  // Text hiển thị câu hỏi (Tùy chọn)
    [SerializeField] private Button yesButton;             // Nút Đồng ý xóa
    [SerializeField] private Button noButton;              // Nút Hủy
    [SerializeField] private GameObject saveSlotPanel;
    private SlotUI targetSlot; // Lưu lại slot đang được yêu cầu xóa

    void Start()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        if (yesButton != null)
        {
            yesButton.onClick.RemoveAllListeners();
            yesButton.onClick.AddListener(OnConfirmYes);
        }

        if (noButton != null)
        {
            noButton.onClick.RemoveAllListeners();
            noButton.onClick.AddListener(OnConfirmNo);
        }
    }

    // Hàm này được SlotUI gọi khi bấm nút Xóa của slot đó
    public void OpenConfirmPanel(SlotUI slot)
    {
        targetSlot = slot;

        if (messageText != null)
        {
            messageText.text = $"Bạn có chắc chắn muốn xóa dữ liệu ở Slot {slot.slotNumber} không?";
        }

        if (confirmPanel != null)
            confirmPanel.SetActive(true);
    }

    // Khi bấm nút Đồng ý (Yes)
    private void OnConfirmYes()
    {
        if (targetSlot != null && GameManager.Instance != null)
        {
            // Thực hiện xóa file save và cập nhật lại UI của slot đó
            GameManager.Instance.DeleteSaveFile(targetSlot.slotNumber);
            targetSlot.UpdateUI();
        }

        ClosePanel();
        saveSlotPanel.SetActive(true);
    }

    // Khi bấm nút Hủy (No)
    private void OnConfirmNo()
    {
        ClosePanel();
        saveSlotPanel.SetActive(true);
    }

    private void ClosePanel()
    {
        targetSlot = null;
        if (confirmPanel != null)
            confirmPanel.SetActive(false);
    }
}