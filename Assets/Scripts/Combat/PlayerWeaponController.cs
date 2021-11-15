using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWeaponController : MonoBehaviour
{
    public GameObject playerHand;
    GameObject equippedWeaponObject;
<<<<<<< HEAD
=======
    Item currentlyEquippedItem;
>>>>>>> new
    IWeapon equippedWeaponInterface;
    CharacterStats characterStats;

    void Start() {
        characterStats = GetComponent<Player>().characterStats;
    }

    public void EquipWeapon(Item itemToEquip) {
        if (equippedWeaponObject != null) {
            characterStats.RemoveStatisticBonus(equippedWeaponObject.GetComponent<IWeapon>().stats);
            Destroy(playerHand.transform.GetChild(0).gameObject);
        }
        equippedWeaponObject = (GameObject) Instantiate(Resources.Load<GameObject>("Weapons/" + itemToEquip.objectSlug), playerHand.transform.position, playerHand.transform.rotation);
        equippedWeaponInterface = equippedWeaponObject.GetComponent<IWeapon>();
<<<<<<< HEAD
        equippedWeaponInterface.stats = itemToEquip.statistics;
        equippedWeaponObject.transform.SetParent(playerHand.transform);
        characterStats.AddStatisticBonus(itemToEquip.statistics);
    }

    void update() {
        if (Input.GetKeyDown(KeyCode.X)) { PerformWeaponAttack(); }
=======
        equippedWeaponObject.transform.SetParent(playerHand.transform);
        equippedWeaponInterface.stats = itemToEquip.statistics;
        currentlyEquippedItem = itemToEquip;
        characterStats.AddStatisticBonus(itemToEquip.statistics);
        UIEventHandler.ItemEquipped(itemToEquip);
        UIEventHandler.PlayerStatsChanged();
    }

    public void UnequipWeapon() {
        InventoryController.Instance.GiveItem(currentlyEquippedItem.objectSlug);  
        characterStats.RemoveStatisticBonus(equippedWeaponInterface.stats);
        Destroy(equippedWeaponObject.transform.gameObject);
        UIEventHandler.PlayerStatsChanged();
>>>>>>> new
    }

    public void PerformWeaponAttack() {
        equippedWeaponInterface.Attack();
    }

    public void PerformSpecialAttack() {
        equippedWeaponInterface.SpecialAttack();
    }
}
