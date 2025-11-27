using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventorySlot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    private Image slotImage;
    private Color originalColor;
    private DraggableItem itemInSlot;
    [SerializeField] private float hoverBrightness = 1.3f;
    [SerializeField] private List<ItemType> itemTypes;

    // Hover
    private void Start()
    {
        slotImage = GetComponent<Image>();
        if (slotImage != null)
        {
            originalColor = slotImage.color;
        }

        itemInSlot = GetComponentInChildren<DraggableItem>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (slotImage != null)
        {
            slotImage.color = originalColor * hoverBrightness;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (slotImage != null)
        {
            slotImage.color = originalColor;
        }
    }

    // Click
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            HandleLeftClick();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            HandleRightClick();
        }
        else
        {
            Debug.LogWarning("Unhandled pointer click event: " + eventData.button);
        }
    }

    private void HandleLeftClick()
    {
        // Check if there's a selected item to place here
        if (DraggableItem.selectedItem != null)
        {
            DraggableItem selectedItem = DraggableItem.selectedItem;
            DraggableItem existingItem = GetComponentInChildren<DraggableItem>();

            if (InventoryManager.Instance.VerifyInventorySlot(this, selectedItem.GetItemSO()) == false) return;

            if (existingItem == null)
            {
                // Empty slot - move the selected item here
                selectedItem.SetParentAfterDrag(transform);
                DraggableItem.DeselectCurrentItem();
            }
            else if (existingItem.GetItemSO() == selectedItem.GetItemSO())
            {
                // Same item type - try to stack
                int maxStack = selectedItem.GetItemSO().maxStackSize;
                int existingCount = existingItem.GetItemCount();
                int selectedCount = selectedItem.GetItemCount();

                if (existingCount < maxStack)
                {
                    int canStack = Mathf.Min(selectedCount, maxStack - existingCount);
                    existingItem.SetItemCount(existingCount + canStack);
                    existingItem.RefreshItemCountText();

                    if (canStack == selectedCount)
                    {
                        // All items stacked - destroy the selected item
                        Destroy(selectedItem.gameObject);
                        DraggableItem.selectedItem = null;
                    }
                    else
                    {
                        // Partial stack - reduce selected item count and update parent
                        selectedItem.SetItemCount(selectedCount - canStack);
                        selectedItem.RefreshItemCountText();
                    }
                }
                else
                {
                    // Stack is full
                }
            }
            else
            {
                // Different item type - swap items
                Transform existingParent = existingItem.transform.parent;
                existingItem.SetParentAfterDrag(selectedItem.GetParentAfterDrag());
                selectedItem.SetParentAfterDrag(existingParent);
                DraggableItem.DeselectCurrentItem();
                existingItem.SelectItem();
            }
        }
    }

    private void HandleRightClick()
    {
        // Check if there's a selected item to place here
        if (DraggableItem.selectedItem != null)
        {
            DraggableItem selectedItem = DraggableItem.selectedItem;
            DraggableItem existingItem = GetComponentInChildren<DraggableItem>();

            if (InventoryManager.Instance.VerifyInventorySlot(this, selectedItem.GetItemSO()) == false) return;


            if (existingItem == null)
            {
                // Empty slot - Add 1
                InventoryManager.Instance.SpawnNewItem(selectedItem.GetItemSO(), this);
                selectedItem.SetItemCount(selectedItem.GetItemCount() - 1);
                selectedItem.RefreshItemCountText();

                if (selectedItem.GetItemCount() <= 0)
                {
                    Destroy(selectedItem.gameObject);
                    DraggableItem.selectedItem = null;
                }
            }
            else if (existingItem.GetItemSO() == selectedItem.GetItemSO())
            {
                // Same item type - Add 1
                int maxStack = selectedItem.GetItemSO().maxStackSize;
                int existingCount = existingItem.GetItemCount();
                int selectedCount = selectedItem.GetItemCount();

                if (existingCount < maxStack)
                {
                    existingItem.SetItemCount(existingCount + 1);
                    existingItem.RefreshItemCountText();
                    selectedItem.SetItemCount(selectedCount - 1);
                    selectedItem.RefreshItemCountText();
                    if (selectedItem.GetItemCount() <= 0)
                    {
                        Destroy(selectedItem.gameObject);
                        DraggableItem.selectedItem = null;
                    }
                }
            }
            else
            {
                // Different item type - swap items
                Transform existingParent = existingItem.transform.parent;
                existingItem.SetParentAfterDrag(selectedItem.GetParentAfterDrag());
                selectedItem.SetParentAfterDrag(existingParent);
                DraggableItem.DeselectCurrentItem();
                existingItem.SelectItem();
            }
        }
    }

    private void OnTransformChildrenChanged()
    {
        itemInSlot = GetComponentInChildren<DraggableItem>();
    }


    public DraggableItem GetDraggableItem()
    {
        return itemInSlot;
    }

    public ItemType[] GetAllowedItemTypes()
    {
        return itemTypes.ToArray();
    }
}
