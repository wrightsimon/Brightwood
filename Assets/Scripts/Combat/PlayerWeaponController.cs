using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWeaponController : MonoBehaviour
{
    public GameObject swordHand;
    public GameObject bowHand;
    InputController inputController;
    GameObject equippedWeaponObject;
    Item currentlyEquippedItem;
    IWeapon equippedWeaponInterface;
    CharacterStats characterStats;

    void Start() {
        //Debug.Log("Initiating PlayerWeaponController");
        characterStats = GetComponent<Player>().characterStats;
        inputController = GetComponent<InputController>();
    }

    void Update() {

    }

    public void EquipWeapon(Item itemToEquip) {
        GameObject playerHand = swordHand;
        if (equippedWeaponObject != null) {
            UnequipWeapon();
            if (swordHand.transform.childCount >= 1)
                Destroy(swordHand.transform.GetChild(0).gameObject);
            if (bowHand.transform.childCount >= 1)
                Destroy(bowHand.transform.GetChild(0).gameObject);
        }

        if (itemToEquip.objectSlug == "bow") {
            playerHand = bowHand;
        }

        equippedWeaponObject = (GameObject) Instantiate(Resources.Load<GameObject>("Weapons/" + itemToEquip.objectSlug), playerHand.transform.position, playerHand.transform.rotation);
        equippedWeaponObject.transform.SetParent(playerHand.transform);
        equippedWeaponInterface = equippedWeaponObject.GetComponent<IWeapon>();
        equippedWeaponInterface.stats = itemToEquip.statistics;
        currentlyEquippedItem = itemToEquip;
        Debug.Log("Attempting to add weapon bonuses to the player!");
        characterStats.AddStatisticBonus(itemToEquip.statistics);
        UIEventHandler.ItemEquipped(itemToEquip);
        UIEventHandler.PlayerStatsChanged();
    }

    public void UnequipWeapon() {
        Debug.Log("Adding item to Lander's inventory: "+ currentlyEquippedItem.objectSlug);
        InventoryController.instance.GiveItem(currentlyEquippedItem.objectSlug);  
        characterStats.RemoveStatisticBonus(equippedWeaponInterface.stats);
        Destroy(equippedWeaponObject.transform.gameObject);
        UIEventHandler.PlayerStatsChanged();
    }

    public void PerformWeaponAttack() {
        Debug.Log(name + " is performing a weapon attack!");
        equippedWeaponInterface.Attack();
    }

    public void PerformSpecialAttack() {
        equippedWeaponInterface.SpecialAttack();
    }

    public IWeapon GetEquippedWeaponInterface() {
        return equippedWeaponInterface;
    }
}
