using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("Currency & Items")]
    public List<Item> availableShopItems = new List<Item>();

    [Header("Heart Upgrade")]
    [SerializeField] private int maxHeartLimit = 6;

    // Túi đồ giờ được lưu trong GameManager (qua màn + lưu file),
    // ShopManager chỉ hiển thị và thao tác thông qua GameManager.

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

    // Mỗi lần mở shop, đồng bộ lại túi đồ từ GameManager
    // (phòng khi vừa load game hoặc vừa chơi lại màn)
    private void OnEnable()
    {
        RefreshInventoryUI();
    }

    // =========================
    // KHÓA VẬT PHẨM (dùng để lưu file)
    // =========================

    private string GetItemKey(Item item)
    {
        return item != null ? item.itemName : null;
    }

    // Tìm lại Item từ tên đã lưu
    private Item FindItemByKey(string key)
    {
        foreach (Item item in availableShopItems)
        {
            if (item != null && item.itemName == key)
                return item;
        }

        return null;
    }

    private int GetOwnedQuantity(Item item)
    {
        if (GameManager.Instance == null || item == null)
            return 0;

        return GameManager.Instance.GetItemCount(GetItemKey(item));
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

        if (GameManager.Instance == null)
            return;

        foreach (var pair in GameManager.Instance.GetInventoryEntries())
        {
            if (pair.Value <= 0) continue;

            Item item = FindItemByKey(pair.Key);

            if (item == null)
            {
                Debug.LogWarning(
                    "ShopManager: Không tìm thấy vật phẩm '" + pair.Key +
                    "' trong availableShopItems để hiển thị túi đồ!");
                continue;
            }

            GameObject slotObj =
                Instantiate(inventorySlotPrefab, inventoryContainer);

            InventorySlotUI slotUI =
                slotObj.GetComponent<InventorySlotUI>();

            if (slotUI != null)
                slotUI.Setup(item, pair.Value, this);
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
            bool heartLimitReached = false;

                if (selectedItem.itemType == "HeartUpgrade")
                {
                    GameObject player =
                        GameObject.FindGameObjectWithTag("Player");

                    PlayerHealth hp = player != null
                        ? player.GetComponent<PlayerHealth>()
                        : null;

                    heartLimitReached =
                        hp == null ||
                        hp.IsDead ||
                        selectedItem.effectValue <= 0 ||
                        hp.maxHealth >= maxHeartLimit;
                }

            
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
                    else if (heartLimitReached)
                    {
                        detailPrice.text = "Đã đạt giới hạn tim";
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
                !heartLimitReached &&
                bookValid;
        }

        }
        else
        {
            int quantity = GetOwnedQuantity(selectedItem);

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
        PlayerHealth heartUpgradeTarget = null;

        if (selectedItem.itemType == "HeartUpgrade")
        {
            GameObject player =
                GameObject.FindGameObjectWithTag("Player");

            if (player == null)
            {
                Debug.LogWarning("Khong tim thay Player!");
                return;
            }

            heartUpgradeTarget =
                player.GetComponent<PlayerHealth>();

            if (heartUpgradeTarget == null ||
                heartUpgradeTarget.IsDead ||
                selectedItem.effectValue <= 0 ||
                heartUpgradeTarget.maxHealth >= maxHeartLimit)
            {
                Debug.Log("Khong the nang cap them tim!");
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
        // (ActivateShield tự đồng bộ trạng thái sang GameManager)
        if (selectedItem.itemType == "HeartUpgrade")
            {
                UpgradeMaxHealth(selectedItem, heartUpgradeTarget);
            }
            else if (selectedItem.itemType == "Shield")
            {
                PlayerShield.Instance.ActivateShield();

                Debug.Log("Da mua va kich hoat Khien!");
            }
            else
            {
            // Thêm vật phẩm vào túi đồ (lưu trong GameManager)
            GameManager.Instance.AddItem(
                GetItemKey(selectedItem), 1);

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

        if (GameManager.Instance == null)
        {
            Debug.LogError("Không tìm thấy GameManager!");
            return;
        }

        // Kiểm tra vật phẩm trong túi đồ
        if (GetOwnedQuantity(selectedItem) <= 0)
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
        GameManager.Instance.currentPlayerHealth =
            playerHealth.health;

        // Trừ một vật phẩm trong GameManager
        GameManager.Instance.RemoveItem(
            GetItemKey(selectedItem), 1);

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

    private bool UpgradeMaxHealth(Item item, PlayerHealth playerHealth)
    {
        if (item == null || playerHealth == null)
            return false;

        if (item.effectValue <= 0)
            return false;

        if (playerHealth.IsDead)
            return false;

        int currentMax = playerHealth.maxHealth;

        if (currentMax >= maxHeartLimit)
            return false;

        int increase = Mathf.Min(
            item.effectValue,
            maxHeartLimit - currentMax
        );

        playerHealth.maxHealth += increase;
        playerHealth.health = Mathf.Min(
            playerHealth.health + increase,
            playerHealth.maxHealth
        );

        // Dong bo voi GameManager de chuyen man
        if (GameManager.Instance != null)
        {
            GameManager.Instance.maxPlayerHealth =
                playerHealth.maxHealth;

            GameManager.Instance.currentPlayerHealth =
                playerHealth.health;
        }

        Debug.Log(
            "Nang cap thanh cong! Tim toi da: " +
            playerHealth.maxHealth
        );

        return true;
    }

}