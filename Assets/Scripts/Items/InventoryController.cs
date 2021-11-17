using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryController : MonoBehaviour
{
    public static InventoryController instance;
    PlayerWeaponController _playerWeaponController;
    PlayerConsumableController _playerConsumableController;
    public InventoryUIDetails inventoryDetailsPanel;
    public List<Item> playerItems = new List<Item>();

    void Start() {
        if (instance != null && instance != this) {
            Destroy(gameObject);
        } else {
            instance = this;
        }

        _playerWeaponController = GetComponent<PlayerWeaponController>();
        _playerConsumableController = GetComponent<PlayerConsumableController>();

        GiveItem("sword");
        GiveItem("bow");
    }

    public void GiveItem(string itemSlug) {
        Item item = ItemDatabase.Instance.GetItem(itemSlug);
        playerItems.Add(item);
        UIEventHandler.ItemAddedToInventory(item);
    }

    public void GiveItem(Item item) {
        playerItems.Add(item);
        UIEventHandler.ItemAddedToInventory(item);
    }

    public void GiveItem(List<Item> items) {
        playerItems.AddRange(items);
        UIEventHandler.ItemAddedToInventory(items);
    }

    public void SetItemDetails(Item item, Button selectedButton) {
        inventoryDetailsPanel.SetItem(item, selectedButton);
    }

    public void EquipItem(Item itemToEquip) {
        _playerWeaponController.EquipWeapon(itemToEquip);
    }

    public void ConsumeItem(Item itemToConsume) {
        _playerConsumableController.ConsumeItem(itemToConsume);
    }
}
