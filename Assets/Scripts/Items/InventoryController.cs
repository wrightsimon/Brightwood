using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    }
}
