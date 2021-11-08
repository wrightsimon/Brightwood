using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public RectTransform inventoryPanel;
    public RectTransform inventoryContent;
    InventoryUIItem inventorySpace;
    Item currentSelectedItem;

    // Start is called before the first frame update
    void Start()
    {
        inventorySpace = Resources.Load<InventoryUIItem>("UI/Inventory_Space");
        UIEventHandler.OnItemAddedToInventory += ItemAdded;
    }

    public void ItemAdded(Item item) {
        InventoryUIItem emptyItem = Instantiate(inventorySpace);
        emptyItem.SetItem(item);
        emptyItem.transform.SetParent(inventoryContent);
    }
}
