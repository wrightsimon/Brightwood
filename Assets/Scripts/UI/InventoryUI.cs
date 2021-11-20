using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public RectTransform inventoryPanel;
    public RectTransform inventoryContent;
    InventoryUIItem itemContainer;
    List<InventoryUIItem> itemUIList = new List<InventoryUIItem>();
    Item currentSelectedItem;

    // Start is called before the first frame update
    void Start()
    {
        UIEventHandler.OnItemAddedToInventory += ItemAdded;
        itemContainer = Resources.Load<InventoryUIItem>("UI/Item_Container");
    }

    public void ItemAdded(Item item) {
        Debug.Log("An item has been added!");
        InventoryUIItem emptyItem = Instantiate(itemContainer, inventoryContent);
        emptyItem.SetItem(item);
        itemUIList.Add(emptyItem);
    }
}
