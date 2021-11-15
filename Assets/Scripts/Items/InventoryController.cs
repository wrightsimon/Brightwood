using System.Collections;
using System.Collections.Generic;
using UnityEngine;
<<<<<<< HEAD

public class InventoryController : MonoBehaviour
{
    PlayerWeaponController _playerWeaponController;
    public Item sword;

    void Awake() {
        _playerWeaponController = GetComponent<PlayerWeaponController>();
    }

    // Start is called before the first frame update
    void Start()
    {
        List<BaseStatistic> swordStats = new List<BaseStatistic>();
        swordStats.Add(new BaseStatistic(BaseStatistic.BaseStatisticType.power, 6, "Power", "Your power level."));
        sword = new Item(swordStats, "sword");
    }

    void Update() {
        if (Input.GetKeyDown(KeyCode.V)) {
            _playerWeaponController.EquipWeapon(sword);
        }
=======
using UnityEngine.UI;

public class InventoryController : MonoBehaviour
{
    public static InventoryController Instance;
    PlayerWeaponController _playerWeaponController;
    PlayerConsumableController _playerConsumableController;
    public InventoryUIDetails inventoryDetailsPanel;
    public List<Item> playerItems = new List<Item>();

    void Start() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
        } else {
            Instance = this;
        }

        _playerWeaponController = GetComponent<PlayerWeaponController>();
        _playerConsumableController = GetComponent<PlayerConsumableController>();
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
>>>>>>> new
    }
}
