using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Shop/Item")]
public class Item : ScriptableObject
{
    public string itemId;
    public string itemName;
    public string itemType;
    public int itemPrice;
    public int effectValue;
    public Sprite itemIcon;

    [Header("Book Settings")]
    public string topicId;
    
    [TextArea] public string description;
}