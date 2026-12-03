using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public GameObject hotbarSlotParent;
    public GameObject inventorySlotParent;
    //test
    //public ItemSO testItem;
    //public ItemSO testItem1;
    public Image dragIcon;
    public ItemSO startingBomb;

    private List<Slot> inventorySlots = new List<Slot>();
    private List<Slot> hotbarSlots = new List<Slot>();
    private List<Slot> allSlots = new List<Slot>();

    private Slot draggedSlot = null;
    private bool isDrag = false;

    public GameObject inventoryPanel;

    private void Awake()
    {
        // Gets all inventory slots
        inventorySlots.AddRange(inventorySlotParent.GetComponentsInChildren<Slot>(true));

        // Gets all hotbar slots
        hotbarSlots.AddRange(hotbarSlotParent.GetComponentsInChildren<Slot>(true));

        // Combines both lists
        allSlots.AddRange(inventorySlots);
        allSlots.AddRange(hotbarSlots);
    }

    public void Start(){
        inventoryPanel.SetActive(false);
        hotbarSlots[0].SetItem(startingBomb, 3);
    }

    public void AddItem(ItemSO newItem, int amount)
    {
    // Checks if the item already exists
        foreach (Slot slot in allSlots)
        {
         if (slot.GetItem() == newItem)
            {
                slot.AddAmount(amount);
                return;
            }
        }

        // Finds an empty slot and sets the item there
        foreach (Slot slot in allSlots)
        {
            if (slot.GetItem() == null)
            {
                slot.SetItem(newItem);
                slot.AddAmount(amount);
                return;
            }
        }

    }

    //test
    private void Update()
    {   
        //if (Input.GetKeyDown(KeyCode.W)){
       //     AddItem(testItem, 3);
        //}   
        //if (Input.GetKeyDown(KeyCode.S)){
        //    AddItem(testItem1, 3);
        //}   
        StartDrag();
        UpdateDragIcon();
        EndDrag();

        if (Input.GetKeyDown(KeyCode.E)){
        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        }
        // Added to track quest
        if (inventoryPanel.activeSelf)
        {
            GameManager.instance.questTracker.InventoryOpened();
        }
    }

    //Checks if an item is being held down by the mouse, and starts to drag the item
    private void StartDrag () {
        if (!inventoryPanel.activeSelf)
            return;
        if (Input.GetMouseButtonDown(0)) {
            Slot hovered = GetHoveredSlot();
            if ( hovered != null && hovered.HasItem()){
                draggedSlot = hovered;
                isDrag = true;

                dragIcon.sprite = hovered.GetItem().icon;
                dragIcon.color = new Color(1, 1, 1, 0.5f);
                dragIcon.enabled = true;
            }
        }
    }

    //Checks if the drag button has been released and will stop dragging the item
    private void EndDrag () {
        if(Input.GetMouseButtonUp(0) && isDrag) {
            Slot hovered = GetHoveredSlot();
            if(hovered != null) {
                HandleDrop(draggedSlot, hovered);
                dragIcon.enabled = false;
                draggedSlot = null;
                isDrag = false;
            }
        }
    }

    //Returns the slot that is currently being hovered if there is one
    private Slot GetHoveredSlot() {
        foreach(Slot s in allSlots) {
            if (s.hovering)
            return s;
        }
        return null;
    }

    //Moves the item into the slot it has been dragged into
    private void HandleDrop(Slot from, Slot to) {
        if (from == to) return;
        if (to.HasItem() && to.GetItem() != from.GetItem()) {
            ItemSO tempItem = to.GetItem();
            int tempAmount = to.GetAmount();
            to.SetItem(from.GetItem(), from.GetAmount());
            from.SetItem(tempItem, tempAmount);
            return;
        }

        to.SetItem(from.GetItem(), from.GetAmount());
        from.ClearSlot();
    }

    //Keeps the drag icon underneath the mouse whilst an item is being dragged
    private void UpdateDragIcon(){
        if (isDrag) {
            dragIcon.transform.position = Input.mousePosition;
        }
    }

    public GameObject UseHotbarBomb()
    {
        

    Slot slot = hotbarSlots[0];

    

    if (!slot.HasItem())
        return null;

    GameObject prefab = slot.GetItem().itemPrefab;

    if (prefab == null)
        return null;

    slot.removeAmount(1);

    

    return prefab;
    }
}
