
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
            if (detailPrice != null)
                detailPrice.text =
                    $"Giá mua: {selectedItem.itemPrice} C";

            if (buyButton != null)
                buyButton.interactable =
                    GameManager.Instance != null &&
                    GameManager.Instance.GetChips()
                        >= selectedItem.itemPrice;
        }
        else
        {
            int quantity =
                playerInventory.ContainsKey(selectedItem)
                ? playerInventory[selectedItem]
                : 0;

            if (detailPrice != null)
                detailPrice.text = $"Sở hữu: {quantity}";

            if (buyButton != null)
                buyButton.interactable = quantity > 0;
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

        if (!GameManager.Instance.SpendChips(
                selectedItem.itemPrice))
        {
            Debug.Log("Không đủ Chips để mua vật phẩm!");
            UpdateDetailPanel();
            return;
        }

        if (playerInventory.ContainsKey(selectedItem))
        {
            playerInventory[selectedItem]++;
        }
        else
        {
            playerInventory.Add(selectedItem, 1);
        }

        RefreshInventoryUI();
        UpdateDetailPanel();

        Debug.Log("Đã mua: " + selectedItem.itemName);
    }

    // =========================
    // SỬ DỤNG VẬT PHẨM
    // =========================

    private void UseSelectedItem()
    {
        if (selectedItem == null) return;

        if (!playerInventory.ContainsKey(selectedItem) ||
            playerInventory[selectedItem] <= 0)
        {
            Debug.Log("Không có vật phẩm để sử dụng!");
            return;
        }

        Debug.Log(
            "Đã chọn sử dụng: " + selectedItem.itemName);

        // TODO: Xử lý hiệu ứng vật phẩm.
        // Hiện tại chưa trừ số lượng vật phẩm.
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
