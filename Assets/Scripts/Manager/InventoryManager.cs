using UnityEngine;
using System.Linq;

public class InventoryManager : MonoBehaviour
{

    public static InventoryManager Instance { get; private set; }

    [SerializeField] public GameObject itemPrefab;
    public InventorySlot[] inventorySlots;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool AddItem(ItemSO item)
    {
        // Check if the item already exists in the inventory
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            InventorySlot slot = inventorySlots[i];
            DraggableItem draggableItem = slot.GetComponentInChildren<DraggableItem>();
            if (draggableItem != null && draggableItem.GetItemSO() == item && draggableItem.GetItemCount() < item.maxStackSize)
            {
                draggableItem.SetItemCount(draggableItem.GetItemCount() + 1);
                draggableItem.RefreshItemCountText();
                return true;
            }
        }

        // Find any empty slot
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            InventorySlot slot = inventorySlots[i];
            DraggableItem draggableItem = slot.GetComponentInChildren<DraggableItem>();
            if (draggableItem == null && VerifyInventorySlot(slot, item))
            {
                SpawnNewItem(item, slot);
                return true;
            }
        }
        return false;
    }

    public bool VerifyInventorySlot(InventorySlot slot, ItemSO itemSO)
    {
        if (slot == null) return false;
        if (slot.GetAllowedItemTypes().Contains(itemSO.itemType)) return true;
        else return false;
    }

    public void SpawnRandomAmountInRandomSlot(ItemSO item)
    {
        int randomAmount = Random.Range(1, 5);
        int attempts = 0;
        int maxAttempts = inventorySlots.Length * 3; // Prevent infinite loop
        
        for (int i = 0; i < randomAmount && attempts < maxAttempts; i++)
        {
            attempts++;
            InventorySlot randomSlot = inventorySlots[Random.Range(0, inventorySlots.Length)];
            DraggableItem existingItem = randomSlot.GetComponentInChildren<DraggableItem>();
            if (existingItem == null)
            {
                GameObject newItemObject = Instantiate(itemPrefab, randomSlot.transform);
                DraggableItem draggableItem = newItemObject.GetComponent<DraggableItem>();
                if (draggableItem != null)
                {
                    draggableItem.InitialiseItem(item);
                    draggableItem.SetItemCount(Random.Range(1, 15));
                    draggableItem.RefreshItemCountText();
                }
                return;
            }
        }
    }

    public void SpawnNewItem(ItemSO item, InventorySlot slot)
    {
        GameObject newItemObject = Instantiate(itemPrefab, slot.transform);
        DraggableItem draggableItem = newItemObject.GetComponent<DraggableItem>();
        draggableItem.InitialiseItem(item);
    }

    public DraggableItem CreateItemForSplit(ItemSO item, int count, InventorySlot parentSlot)
    {
        GameObject newItemObject = Instantiate(itemPrefab, parentSlot.transform);
        DraggableItem draggableItem = newItemObject.GetComponent<DraggableItem>();
        draggableItem.InitialiseItem(item);
        draggableItem.SetItemCount(count);
        draggableItem.SetParentAfterDrag(parentSlot.transform);
        draggableItem.RefreshItemCountText();
        
        // Position at mouse cursor immediately
        newItemObject.transform.position = Input.mousePosition;
        newItemObject.transform.SetAsLastSibling();
        
        // Force canvas update to ensure visual changes are applied immediately
        Canvas.ForceUpdateCanvases();
        
        return draggableItem;
    }


}
