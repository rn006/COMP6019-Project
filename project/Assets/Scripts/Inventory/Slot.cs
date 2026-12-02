using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class Slot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Image iconImage;
    private ItemSO item;
    private int itemAmount;
    public bool hovering = false;
    
    //Finds the icon image inside the slot
    private void Awake() {
        iconImage = transform.Find("Icon").GetComponent<Image>();
    }

    //Sets an item into the slot
    public void SetItem(ItemSO newItem)
    {
        item = newItem;
        UpdateSlot();
    }

    //Gets the item that is currently in the slot
    public ItemSO GetItem()
    {
        return item;
    }

    
    public void UpdateSlot()
    {
        if (item != null)
        {
            //Displays the item icon in the slot 
            iconImage.enabled = true;
            iconImage.sprite = item.icon;
        }
        else
        {
            //Hides the icon is nothing is in the slot
            iconImage.enabled = false;
            iconImage.sprite = null;
        }
    }

    //Increases the items quantity
    public int AddAmount(int amountAdded) {
        itemAmount += amountAdded;
        UpdateSlot();
        return itemAmount;

    }

    //Decreases the items quantity and removes the item from the slot if there are none left
    public int removeAmount(int amountRemoved){
        itemAmount -= amountRemoved;
        if (itemAmount <= 0) {
            ClearSlot();
        }
        else {
            UpdateSlot();
        }
        return itemAmount;
    }

    //Removes an item and clears its quanitity if it reaches 0
    public void ClearSlot(){
        itemAmount = 0;
        item = null;
        UpdateSlot();
    }

    //Checks if a slot contains an item
    public bool HasItem(){
    return item != null;
    }   

    //Returns the current amount of the item
    public int GetAmount(){
    return itemAmount;
    }

    //Sets an item and its quantity
    public void SetItem(ItemSO newItem, int amount){
    item = newItem;
    itemAmount = amount;
    UpdateSlot();
    }

    //Sets a slot as being hovered on if it is
    public void OnPointerEnter(PointerEventData eventData){
    hovering = true;
    }

    //Sets a slot as not bein hovered on if it isnt
    public void OnPointerExit(PointerEventData eventData){
    hovering = false;
    }
}
