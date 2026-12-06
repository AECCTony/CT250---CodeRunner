using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class NewGameUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject inputNamePanel; // Panel chứa ô nhập tên
    [SerializeField] private TMP_InputField nameInputField; // Ô nhập văn bản
    [SerializeField] private Button confirmButton; // Nút xác nhận
    [SerializeField] private Button cancelButton;
    [SerializeField] private GameObject saveSlotPanel;

    private int selectedSlot;

    void Start()
    {
        if (inputNamePanel != null)
            inputNamePanel.SetActive(false); // Ẩn panel khi mới vào menu
    }

    // Gọi hàm này khi người chơi bấm vào nút "New Game" ở một Slot cụ thể
    public void OpenInputNamePanel(int slotIndex)
    {
        selectedSlot = slotIndex;
        if (inputNamePanel != null)
        {
            inputNamePanel.SetActive(true);
            saveSlotPanel.SetActive(false); // Ẩn panel save slot khi mở panel nhập tên
            if (nameInputField != null)
                nameInputField.text = ""; // Reset ô nhập
        }
    }

    // Gắn hàm này vào sự kiện OnClick() của nút ConfirmButton
    public void OnConfirmNameAndStart()
    {
        string playerName = "Player"; // Tên mặc định nếu để trống
        if (nameInputField != null && !string.IsNullOrWhiteSpace(nameInputField.text))
        {
            playerName = nameInputField.text.Trim();
        }

        int firstLevelIndex = 1; // Thay bằng Build Index màn chơi đầu tiên của bạn

        // Gọi hàm NewGame trong GameManager, truyền vào slot, index màn đầu và tên người chơi
        if (GameManager.Instance != null)
        {
            GameManager.Instance.NewGame(selectedSlot, firstLevelIndex, playerName);
        }
    }
    public void OnCancel()
    {
        inputNamePanel.SetActive(false);
        saveSlotPanel.SetActive(true); // Hiện lại panel save slot khi hủy
    }
}