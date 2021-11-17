using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWeaponController : MonoBehaviour
{
    public GameObject playerHand;
    GameObject equippedWeaponObject;
    Item currentlyEquippedItem;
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
        equippedWeaponObject.transform.SetParent(playerHand.transform);
        equippedWeaponInterface.stats = itemToEquip.statistics;
        currentlyEquippedItem = itemToEquip;
        Debug.Log("Attempting to add weapon bonuses to the player!");
        characterStats.AddStatisticBonus(itemToEquip.statistics);
        UIEventHandler.ItemEquipped(itemToEquip);
        UIEventHandler.PlayerStatsChanged();
    }

    public void UnequipWeapon() {
        InventoryController.instance.GiveItem(currentlyEquippedItem.objectSlug);  
        characterStats.RemoveStatisticBonus(equippedWeaponInterface.stats);
        Destroy(equippedWeaponObject.transform.gameObject);
        UIEventHandler.PlayerStatsChanged();
    }

    public void PerformWeaponAttack() {
        equippedWeaponInterface.Attack();
    }

    public void PerformSpecialAttack() {
        equippedWeaponInterface.SpecialAttack();
    }
}
