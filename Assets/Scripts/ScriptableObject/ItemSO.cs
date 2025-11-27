using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Items/Item")]
public class ItemSO : ScriptableObject
{
    public string itemID;
    public string itemName;
    [TextArea] public string description;
    
    public Rarity rarity;
    public ItemType itemType;
   
    public Sprite icon;
    public int maxStackSize = 1;
}


