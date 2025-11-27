using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.XR;
using Unity.VisualScripting;
using System.Linq;

public class DraggableItem : MonoBehaviour, IPointerClickHandler
{


    [SerializeField] private Image image;
    [SerializeField] private TextMeshProUGUI itemCountText;
    [SerializeField] private int count = 1;
    private Transform parentAfterDrag;
    private ItemSO itemSO;

    public static DraggableItem selectedItem = null;
    private bool isSelected = false;
    private Vector3 originalPosition;

    [SerializeField] private float doubleClickTimeMax = 0.1f;
    private float doubleClickTime = 0f;
    private int clickCount = 0;

    // INITIALIZATION

    public void Awake()
    {
        parentAfterDrag = transform.parent;
    }

    private void Start()
    {
        GameInput.Instance.OnClickPerformed += GameInput_OnClickPerformed;
    }

    public void InitialiseItem(ItemSO newItem)
    {
        itemSO = newItem;
        image.sprite = newItem.icon;
        RefreshItemCountText();
    }

    private void HandleTimer()
    {
        if (clickCount > 0)
        {
            if (clickCount <= 1) doubleClickTime -= Time.deltaTime;
            if (doubleClickTime > 0 && clickCount > 1)
            {
                clickCount = 0;
                HandleDoubleClick();
            }
            if (doubleClickTime <= 0)
            {
                clickCount = 0;
            }
        }
    }

    private void GameInput_OnClickPerformed(object sender, System.EventArgs e)
    {
        if (clickCount >= 1) clickCount++;
    }

    // POINTER EVENTS

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            PointerLeftClick();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            PointerRightClick();
        }
        else
        {
            Debug.LogWarning("Unhandled pointer click event: " + eventData.button);
        }
    }

    private void PointerLeftClick()
    {
        if (selectedItem == null)
        {
            // First click - select this item
            clickCount++;
            doubleClickTime = doubleClickTimeMax;
            SelectItem();
        }
        else if (selectedItem == this)
        {
            // Clicking on the same item - increment click count for potential double click
            clickCount++;
            doubleClickTime = doubleClickTimeMax;
            // Don't deselect immediately - let HandleDoubleClick handle it or timeout will deselect
        }
        else
        {
            // Clicking on a different item - try to move the selected item here
            TryMoveItem(PointerEventData.InputButton.Left);
        }
    }

    private void HandleDoubleClick()
    {
        if (itemSO == null) return;

        // Find all items of the same type in the inventory and stack them onto this item
        InventorySlot[] allSlots = InventoryManager.Instance.inventorySlots;
        int currentCount = count;
        int maxStackSize = itemSO.maxStackSize;
        
        // Don't proceed if already at max stack
        if (currentCount >= maxStackSize) 
        {
            SelectItem();
            return;
        }

        for (int i = 0; i < allSlots.Length; i++)
        {
            DraggableItem slotItem = allSlots[i].GetComponentInChildren<DraggableItem>();
            
            // Skip if no item, different item type, or this is the same item we're double-clicking
            if (slotItem == null || slotItem.GetItemSO() != itemSO || slotItem == this)
                continue;

            int spaceAvailable = maxStackSize - currentCount;
            if (spaceAvailable <= 0) break; // Can't stack any more

            int itemsToTake = Mathf.Min(slotItem.GetItemCount(), spaceAvailable);
            
            // Add items to this stack
            currentCount += itemsToTake;
            SetItemCount(currentCount);
            RefreshItemCountText();

            // Remove items from source stack
            int remainingItems = slotItem.GetItemCount() - itemsToTake;
            if (remainingItems <= 0)
            {
                // Remove the item completely if no items left
                if (DraggableItem.selectedItem == slotItem)
                {
                    DraggableItem.selectedItem = null;
                }
                Destroy(slotItem.gameObject);
            }
            else
            {
                // Update the remaining count
                slotItem.SetItemCount(remainingItems);
                slotItem.RefreshItemCountText();
            }
        }

        // Select this item after stacking is complete
        SelectItem();
    }

    private void PointerRightClick()
    {
        if (selectedItem == null)
        {
            // First click 
            SplitItem();

        }
        else if (selectedItem == this)
        {
            // Clicking on the same item - Add 1
        }
        else
        {
            // Clicking on a different item - try to move the selected item here
            TryMoveItem(PointerEventData.InputButton.Right);
        }

    }

    private void SplitItem()
    {
        if (count > 1)
        {
            int halfStack = Mathf.CeilToInt(count / 2f);

            // Create new item with half stack through InventoryManager
            InventorySlot currentSlot = GetComponentInParent<InventorySlot>();
            DraggableItem newItem = InventoryManager.Instance.CreateItemForSplit(itemSO, halfStack, currentSlot);

            // Reduce current stack
            SetItemCount(count - halfStack);
            RefreshItemCountText();

            // Force layout update before selecting to ensure graphics are properly displayed
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(newItem.GetComponent<RectTransform>());

            // Select the new half stack
            newItem.SelectItem();
        }
    }

    public void SelectItem()
    {
        selectedItem = this;
        isSelected = true;
        // Store original position and start following mouse
        originalPosition = transform.localPosition;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;
    }

    private void DeselectItem()
    {
        if (selectedItem == this)
        {
            selectedItem = null;
            isSelected = false;
            // Return to original position
            transform.SetParent(parentAfterDrag);
            transform.localPosition = originalPosition;
            image.raycastTarget = true;
        }
    }

    private void TryMoveItem(PointerEventData.InputButton buttonType = PointerEventData.InputButton.Left)
    {
        // Check if the clicked object is an inventory slot or item
        InventorySlot targetSlot = null;
        DraggableItem targetItem = null;

        // Try to find the target slot or item from the current mouse position
        var raycastResults = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
        var eventSystem = UnityEngine.EventSystems.EventSystem.current;
        var pointerEventData = new UnityEngine.EventSystems.PointerEventData(eventSystem)
        {
            position = Input.mousePosition,
            button = buttonType
        };
        eventSystem.RaycastAll(pointerEventData, raycastResults);

        foreach (var result in raycastResults)
        {
            targetSlot = result.gameObject.GetComponent<InventorySlot>();
            if (targetSlot != null) break;

            targetItem = result.gameObject.GetComponent<DraggableItem>();
            if (targetItem != null)
            {
                targetSlot = targetItem.GetComponentInParent<InventorySlot>();
                break;
            }
        }

        if (targetSlot != null)
        {
            // Let the slot handle the interaction
            targetSlot.OnPointerClick(pointerEventData);
        }
        else
        {
            // No valid target found - deselect
            DeselectCurrentItem();
        }
    }

    public static void DeselectCurrentItem()
    {
        if (selectedItem != null)
        {
            selectedItem.transform.SetParent(selectedItem.parentAfterDrag);
            selectedItem.transform.localPosition = selectedItem.originalPosition;
            selectedItem.image.raycastTarget = true;
            selectedItem.isSelected = false;
            selectedItem.originalPosition = selectedItem.transform.localPosition; // Update original position
            selectedItem = null;
        }
    }

    // UNITY LIFECYCLE

    private void Update()
    {
        if (isSelected)
        {
            transform.position = Input.mousePosition;
        }
        HandleTimer();
    }

    // UTILITY METHODS

    public void RefreshItemCountText()
    {
        itemCountText.text = count.ToString();
        itemCountText.gameObject.SetActive(count > 1);
    }

    

    // GETTERS AND SETTERS

    public void SetParentAfterDrag(Transform newParent)
    {
        parentAfterDrag = newParent;
        transform.SetParent(newParent);
        transform.localPosition = Vector3.zero;
        originalPosition = Vector3.zero; // Update original position when parent changes
    }

    public Transform GetParentAfterDrag()
    {
        return parentAfterDrag;
    }

    public void SetItemSO(ItemSO item)
    {
        itemSO = item;
    }

    public ItemSO GetItemSO()
    {
        return itemSO;
    }

    public void SetItemCount(int newCount)
    {
        count = newCount;
    }

    public int GetItemCount()
    {
        return count;
    }
}
