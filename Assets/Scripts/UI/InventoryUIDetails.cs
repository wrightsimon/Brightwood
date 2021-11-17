using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUIDetails : MonoBehaviour
{
    Item item;
    Button selectedItemButton, itemInteractButton;
    TextMeshProUGUI itemNameText, itemDescriptionText, itemInteractButtonText;

    public TextMeshProUGUI itemAttributeText;

    void Start() {
        itemNameText = transform.Find("Item_Name").GetComponent<TextMeshProUGUI>();
        itemDescriptionText = transform.Find("Item_Description").GetComponent<TextMeshProUGUI>();
        itemInteractButton = transform.Find("Button").GetComponent<Button>();
        itemInteractButtonText = itemInteractButton.transform.Find("Text").GetComponent<TextMeshProUGUI>();
        gameObject.SetActive(false);
    }

    public void SetItem(Item item, Button selectedButton) {
        gameObject.SetActive(true);
        itemAttributeText.text = "";
        if (item.statistics != null) {
            foreach (BaseStatistic statistic in item.statistics) {
                itemAttributeText.text += statistic.statName + ": " + statistic.baseValue + "\n";
            }
        }
        itemInteractButton.onClick.RemoveAllListeners();
        this.item = item;
        this.selectedItemButton = selectedButton;
        itemNameText.text = item.name;
        itemDescriptionText.text = item.description;
        itemInteractButtonText.text = item.actionName;
        itemInteractButton.onClick.AddListener(OnItemInteract);
    }

    public void OnItemInteract() {
        if (item.itemType == Item.ItemTypes.Consumable) {
            InventoryController.instance.ConsumeItem(item);
            Destroy(selectedItemButton.gameObject);
        } else if (item.itemType == Item.ItemTypes.Weapon) {
            InventoryController.instance.EquipItem(item);
            Destroy(selectedItemButton.gameObject);
        }

        RemoveItem();
    }

    void RemoveItem() {
        item = null;
        gameObject.SetActive(false);
    }
}
