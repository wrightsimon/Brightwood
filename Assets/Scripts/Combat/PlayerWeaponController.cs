using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWeaponController : MonoBehaviour
{
    public GameObject playerHand;
    GameObject equippedWeaponObject;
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
        equippedWeaponInterface.stats = itemToEquip.statistics;
        equippedWeaponObject.transform.SetParent(playerHand.transform);
        characterStats.AddStatisticBonus(itemToEquip.statistics);
    }

    void update() {
        if (Input.GetKeyDown(KeyCode.X)) { PerformWeaponAttack(); }
    }

    public void PerformWeaponAttack() {
        equippedWeaponInterface.Attack();
    }

    public void PerformSpecialAttack() {
        equippedWeaponInterface.SpecialAttack();
    }
}
