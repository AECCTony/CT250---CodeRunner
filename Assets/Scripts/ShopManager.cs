using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("Currency & Items")]
    public int playerChips = 500;
    public List<Item> availableShopItems;
    private Dictionary<Item, int> playerInventory = new Dictionary<Item, int>();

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
    public TextMeshProUGUI chipsText;

    [Header("Buttons")]
    public Button buyButton;
    public Button closeButton;

    private Item selectedItem;
    private bool isBuyingMode = true;

    private void Start()
    {
        UpdateChipsUI();
        RefreshShopUI();
        RefreshInventoryUI();

        if (buyButton != null) buyButton.onClick.AddListener(OnActionButtonClicked);
        if (closeButton != null) closeButton.onClick.AddListener(CloseShop);
    }

    public void RefreshShopUI()
    {
        foreach (Transform child in shopGridContainer) Destroy(child.gameObject);

        foreach (Item item in availableShopItems)
        {
            GameObject slotObj = Instantiate(shopSlotPrefab, shopGridContainer);
            ShopSlotUI slotUI = slotObj.GetComponent<ShopSlotUI>();
            if (slotUI != null) slotUI.Setup(item, this);
        }
    }

    public void RefreshInventoryUI()
    {
        foreach (Transform child in inventoryContainer) Destroy(child.gameObject);

        foreach (var pair in playerInventory)
        {
            if (pair.Value > 0)
            {
                GameObject slotObj = Instantiate(inventorySlotPrefab, inventoryContainer);
                InventorySlotUI slotUI = slotObj.GetComponent<InventorySlotUI>();
                if (slotUI != null) slotUI.Setup(pair.Key, pair.Value, this);
            }
        }
    }

    public void SelectShopItem(Item item)
    {
        selectedItem = item;
        isBuyingMode = true;
        UpdateDetailPanel();
    }

    public void SelectInventoryItem(Item item)
    {
        selectedItem = item;
        isBuyingMode = false;
        UpdateDetailPanel();
    }

    private void UpdateDetailPanel()
    {
        if (selectedItem == null) return;

        if (detailIcon != null) detailIcon.sprite = selectedItem.itemIcon;
        if (detailName != null) detailName.text = selectedItem.itemName;

        if (detailDescription != null)
        {
            int price = isBuyingMode ? selectedItem.itemPrice : Mathf.RoundToInt(selectedItem.itemPrice * 0.8f);
            string actionText = isBuyingMode ? "Giá mua" : "Giá bán";
            detailDescription.text = $"{selectedItem.description}\n\n{actionText}: {price} C";
        }

        if (buyButton != null)
        {
            TextMeshProUGUI btnText = buyButton.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null) btnText.text = isBuyingMode ? "BUY" : "SELL";
        }
    }

    public void OnActionButtonClicked()
    {
        if (selectedItem == null) return;

        if (isBuyingMode)
        {
            if (playerChips >= selectedItem.itemPrice)
            {
                playerChips -= selectedItem.itemPrice;
                if (playerInventory.ContainsKey(selectedItem)) playerInventory[selectedItem]++;
                else playerInventory.Add(selectedItem, 1);

                UpdateChipsUI();
                RefreshInventoryUI();
            }
        }
        else
        {
            if (playerInventory.ContainsKey(selectedItem) && playerInventory[selectedItem] > 0)
            {
                int sellPrice = Mathf.RoundToInt(selectedItem.itemPrice * 0.8f);
                playerChips += sellPrice;
                playerInventory[selectedItem]--;

                if (playerInventory[selectedItem] <= 0)
                {
                    playerInventory.Remove(selectedItem);
                    selectedItem = null;
                }

                UpdateChipsUI();
                RefreshInventoryUI();
                UpdateDetailPanel();
            }
        }
    }

    private void UpdateChipsUI()
    {
        if (chipsText != null) chipsText.text = "CHIPS: " + playerChips.ToString() + " C";
    }

    public void CloseShop()
    {
        gameObject.SetActive(false);
    }
}