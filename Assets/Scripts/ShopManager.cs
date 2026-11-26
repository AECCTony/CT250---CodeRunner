
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("Currency & Items")]
    public List<Item> availableShopItems = new List<Item>();

    private Dictionary<Item, int> playerInventory =
        new Dictionary<Item, int>();

    [Header("UI Containers")]
    public Transform shopGridContainer;
    public Transform inventoryContainer;

    [Header("Prefabs")]
    public GameObject shopSlotPrefab;
    public GameObject inventorySlotPrefab;

    [Header("Detail Panel UI")]
    public Image detailIcon;
    public TextMeshProUGUI detailName;
    public TextMeshProUGUI detailDescription;
    public TextMeshProUGUI detailPrice;

    [Header("Buttons")]
    public Button buyButton;
    public Button closeButton;

    [Header("Button Sprites")]
    public Sprite buySprite;
    public Sprite useSprite;

    [Header("Shop Interaction")]
    private ShopInteraction currentShopInteraction;

    private Item selectedItem;
    private bool isBuyingMode = true;

    private void Start()
    {
        RefreshShopUI();
        RefreshInventoryUI();
        ClearDetailPanel();

        if (buyButton != null)
            buyButton.onClick.AddListener(OnActionButtonClicked);

        if (closeButton != null)
            closeButton.onClick.AddListener(CloseShop);
    }

    // =========================
    // HIỂN THỊ VẬT PHẨM CỬA HÀNG
    // =========================

    public void RefreshShopUI()
    {
        if (shopGridContainer == null || shopSlotPrefab == null)
        {
            Debug.LogWarning(
                "ShopManager: Chưa gán Shop Grid Container hoặc Shop Slot Prefab!");
            return;
        }

        foreach (Transform child in shopGridContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (Item item in availableShopItems)
        {
            if (item == null) continue;

            GameObject slotObj =
                Instantiate(shopSlotPrefab, shopGridContainer);

            ShopSlotUI slotUI =
                slotObj.GetComponent<ShopSlotUI>();

            if (slotUI != null)
                slotUI.Setup(item, this);
        }
    }

    public void SetCurrentShop(ShopInteraction shop)
    {
        currentShopInteraction = shop;
    }

    // =========================
    // HIỂN THỊ TÚI ĐỒ
    // =========================

    public void RefreshInventoryUI()
    {
        if (inventoryContainer == null || inventorySlotPrefab == null)
        {
            Debug.LogWarning(
                "ShopManager: Chưa gán Inventory Container hoặc Inventory Slot Prefab!");
            return;
        }

        foreach (Transform child in inventoryContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (var pair in playerInventory)
        {
            if (pair.Value <= 0) continue;

            GameObject slotObj =
                Instantiate(inventorySlotPrefab, inventoryContainer);

            InventorySlotUI slotUI =
                slotObj.GetComponent<InventorySlotUI>();

            if (slotUI != null)
                slotUI.Setup(pair.Key, pair.Value, this);
        }
    }

    // =========================
    // CHỌN VẬT PHẨM
    // =========================

    public void SelectShopItem(Item item)
    {
        if (item == null) return;

        selectedItem = item;
        isBuyingMode = true;

        UpdateDetailPanel();
        UpdateActionButton();
    }

    public void SelectInventoryItem(Item item)
    {
        if (item == null) return;

        selectedItem = item;
        isBuyingMode = false;

        UpdateDetailPanel();
        UpdateActionButton();
    }

    // =========================
    // ĐỔI NÚT MUA / SỬ DỤNG
    // =========================

    private void UpdateActionButton()
    {
        if (buyButton == null) return;

        Image buttonImage = buyButton.targetGraphic as Image;

        if (buttonImage == null)
        {
            Debug.LogWarning("BuyButton chưa có Image!");
            return;
        }

        buttonImage.sprite =
            isBuyingMode ? buySprite : useSprite;

        buttonImage.preserveAspect = true;
    }

    // =========================
    // HIỂN THỊ CHI TIẾT
    // =========================

    private void UpdateDetailPanel()
    {
        if (selectedItem == null)
        {
            ClearDetailPanel();
            return;
        }

        if (detailIcon != null)
        {
            detailIcon.enabled = true;
            detailIcon.sprite = selectedItem.itemIcon;
            detailIcon.preserveAspect = true;
        }

        if (detailName != null)
            detailName.text = selectedItem.itemName;

        if (detailDescription != null)
            detailDescription.text = selectedItem.description;

        if (isBuyingMode)
        {
            bool enoughChips =
                GameManager.Instance != null &&
                GameManager.Instance.GetChips() >= selectedItem.itemPrice;

            bool alreadyHasShield =
                selectedItem.itemType == "Shield" &&
                PlayerShield.Instance != null &&
                PlayerShield.Instance.HasShield;

            bool isBook =
                selectedItem.itemType == "Book";

            bool bookValid =
                !isBook ||
                (BookUnlockManager.Instance != null &&
                 !string.IsNullOrEmpty(selectedItem.topicId));

            bool alreadyHasBook =
                isBook &&
                BookUnlockManager.Instance != null &&
                BookUnlockManager.Instance.IsUnlocked(
                    selectedItem.topicId
                );

            if (detailPrice != null)
            {
                if (alreadyHasShield)
                {
                    detailPrice.text = "Đã sở hữu khiên";
                }
                else if (alreadyHasBook)
                {
                    detailPrice.text = "Đã sở hữu sách";
                }
                else
                {
                    detailPrice.text =
                        $"Giá mua: {selectedItem.itemPrice} C";
                }
            }

            if (buyButton != null)
            {
                buyButton.interactable =
                    enoughChips &&
                    !alreadyHasShield &&
                    !alreadyHasBook &&
                    bookValid;
            }
        }
        else
        {
            int quantity =
                playerInventory.ContainsKey(selectedItem)
                ? playerInventory[selectedItem]
                : 0;

            bool isBook =
                selectedItem.itemType == "Book";

            if (detailPrice != null)
            {
                detailPrice.text = isBook
                    ? "Đã mở khóa trong Sổ tay"
                    : $"Sở hữu: {quantity}";
            }

            // Sách được đọc trong BookPanel,
            // không sử dụng như vật phẩm tiêu hao.
            if (buyButton != null)
            {
                buyButton.interactable =
                    quantity > 0 && !isBook;
            }
        }
    }

    // =========================
    // XÓA THÔNG TIN CHI TIẾT
    // =========================

    private void ClearDetailPanel()
    {
        selectedItem = null;

        if (detailIcon != null)
        {
            detailIcon.sprite = null;
            detailIcon.enabled = false;
        }

        if (detailName != null)
            detailName.text = "";

        if (detailDescription != null)
            detailDescription.text = "";

        if (buyButton != null)
            buyButton.interactable = false;

        if (detailPrice != null)
            detailPrice.text = "";
    }

    // =========================
    // MUA / SỬ DỤNG VẬT PHẨM
    // =========================

    public void OnActionButtonClicked()
    {
        if (selectedItem == null) return;

        if (isBuyingMode)
        {
            BuySelectedItem();
        }
        else
        {
            UseSelectedItem();
        }
    }

    // =========================
    // MUA VẬT PHẨM
    // =========================

    private void BuySelectedItem()
    {
        if (selectedItem == null) return;

        if (GameManager.Instance == null)
        {
            Debug.LogError("Không tìm thấy GameManager!");
            return;
        }

        // Kiểm tra vật phẩm Khiên
        if (selectedItem.itemType == "Shield")
        {
            if (PlayerShield.Instance == null)
            {
                Debug.LogWarning(
                    "Không tìm thấy PlayerShield!");
                return;
            }

            // Không cho mua nếu đang có khiên
            if (PlayerShield.Instance.HasShield)
            {
                Debug.Log("Player đã có khiên!");
                UpdateDetailPanel();
                return;
            }
        }

        // Kiểm tra sách TRƯỚC khi trừ Chips
        if (selectedItem.itemType == "Book")
        {
            if (BookUnlockManager.Instance == null)
            {
                Debug.LogWarning(
                    "Không tìm thấy BookUnlockManager!");
                return;
            }

            if (string.IsNullOrEmpty(selectedItem.topicId))
            {
                Debug.LogWarning(
                    "Sách chưa được gán Topic Id!");
                return;
            }

            if (BookUnlockManager.Instance.IsUnlocked(
                selectedItem.topicId))
            {
                Debug.Log("Đã sở hữu sách này!");
                UpdateDetailPanel();
                return;
            }
        }

        // Kiểm tra và trừ Chips
        if (!GameManager.Instance.SpendChips(
            selectedItem.itemPrice))
        {
            Debug.Log(
                "Không đủ Chips để mua vật phẩm!");

            UpdateDetailPanel();
            return;
        }

        // Mua Khiên: kích hoạt ngay
        if (selectedItem.itemType == "Shield")
        {
            PlayerShield.Instance.ActivateShield();

            Debug.Log(
                "Đã mua và kích hoạt Khiên!");
        }
        else
        {
            // Thêm vật phẩm vào Inventory
            if (playerInventory.ContainsKey(selectedItem))
            {
                playerInventory[selectedItem]++;
            }
            else
            {
                playerInventory.Add(selectedItem, 1);
            }

            RefreshInventoryUI();

            // Mua sách: mở khóa chương tương ứng
            if (selectedItem.itemType == "Book")
            {
                BookUnlockManager.Instance.UnlockTopic(
                    selectedItem.topicId
                );

                Debug.Log(
                    "Đã mua sách và mở khóa chương: " +
                    selectedItem.topicId
                );
            }
        }

        UpdateDetailPanel();

        Debug.Log(
            "Đã mua: " + selectedItem.itemName);
    }

    // =========================
    // SỬ DỤNG VẬT PHẨM
    // =========================

    private void UseSelectedItem()
    {
        if (selectedItem == null) return;

        // Kiểm tra vật phẩm trong túi đồ
        if (!playerInventory.ContainsKey(selectedItem) ||
            playerInventory[selectedItem] <= 0)
        {
            Debug.Log(
                "Không có vật phẩm để sử dụng!");
            return;
        }

        // Chỉ xử lý vật phẩm hồi máu
        if (selectedItem.itemType != "Heal")
        {
            Debug.Log(
                "Vật phẩm này không thể sử dụng!");
            return;
        }

        // Tìm Player
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogWarning(
                "Không tìm thấy Player!");
            return;
        }

        PlayerHealth playerHealth =
            player.GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            Debug.LogWarning(
                "Player chưa có PlayerHealth!");
            return;
        }

        // Không sử dụng khi chết hoặc đầy máu
        if (playerHealth.IsDead)
        {
            Debug.Log(
                "Không thể sử dụng khi đã chết!");
            return;
        }

        if (playerHealth.health >=
            playerHealth.maxHealth)
        {
            Debug.Log("Máu đã đầy!");
            return;
        }

        int healAmount =
            selectedItem.effectValue;

        if (healAmount <= 0)
        {
            Debug.LogWarning(
                "Lượng hồi máu không hợp lệ!");
            return;
        }

        // Hồi máu, không vượt quá máu tối đa
        playerHealth.health = Mathf.Min(
            playerHealth.health + healAmount,
            playerHealth.maxHealth
        );

        // Đồng bộ máu với GameManager
        // để giữ khi chuyển màn
        if (GameManager.Instance != null)
        {
            GameManager.Instance.currentPlayerHealth =
                playerHealth.health;
        }

        // Trừ một vật phẩm
        playerInventory[selectedItem]--;

        // Cập nhật giao diện
        RefreshInventoryUI();
        UpdateDetailPanel();

        Debug.Log(
            "Đã sử dụng " + selectedItem.itemName +
            ". Máu hiện tại: " + playerHealth.health);
    }

    // =========================
    // ĐÓNG CỬA HÀNG
    // =========================

    public void CloseShop()
    {
        if (currentShopInteraction != null)
        {
            currentShopInteraction.CloseShop();
            currentShopInteraction = null;
        }
        else
        {
            Debug.LogWarning(
                "Không có cửa hàng nào đang mở!");
        }
    }
}
