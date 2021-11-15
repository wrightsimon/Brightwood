using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUIItem : MonoBehaviour
{
    public Item item;

    public Image itemImage;

    public void SetItem(Item item) {
        this.item = item;
        SetupItemValues();
    }

    void SetupItemValues() {
        itemImage.sprite = Resources.Load<Sprite>("UI/Icons/Items/" + item.objectSlug);
    }

    public void OnSelectItemButton() {
        InventoryController.Instance.SetItemDetails(item, GetComponent<Button>());
    }
}
