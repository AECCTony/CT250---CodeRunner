using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour
{
    public Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    public TextMeshProUGUI quantityText;
    public Button slotButton;

    private Item currentItem;
    private ShopManager shopManager;

    public void Setup(Item item, int quantity, ShopManager manager)
    {
        currentItem = item;
        shopManager = manager;
        if (nameText != null)
        {
            nameText.text = item.itemName;
        }
        if (item != null)
        {
            if (iconImage != null) iconImage.sprite = item.itemIcon;
            if (quantityText != null) quantityText.text = "Sở hữu: " + quantity.ToString();

            if (slotButton != null)
            {
                slotButton.onClick.RemoveAllListeners();
                slotButton.onClick.AddListener(() => shopManager.SelectInventoryItem(currentItem));
            }
        }
    }
}