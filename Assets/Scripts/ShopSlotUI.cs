using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopSlotUI : MonoBehaviour
{
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI priceText;
    public Button slotButton;

    private Item currentItem;
    private ShopManager shopManager;

    public void Setup(Item item, ShopManager manager)
    {
        currentItem = item;
        shopManager = manager;

        if (item != null)
        {
            if (iconImage != null) iconImage.sprite = item.itemIcon;
            if (nameText != null) nameText.text = item.itemName;
            if (priceText != null) priceText.text = item.itemPrice.ToString() + " C";

            if (slotButton != null)
            {
                slotButton.onClick.RemoveAllListeners();
                slotButton.onClick.AddListener(() => shopManager.SelectShopItem(currentItem));
            }
        }
    }
}