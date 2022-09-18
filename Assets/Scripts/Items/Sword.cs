using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sword : MonoBehaviour, IWeapon
{
    public List<BaseStatistic> stats { get; set; }
    BoxCollider hitBox;
    CharacterStats characterStats;

    void Awake() {
        hitBox = GetComponent<BoxCollider>();
        hitBox.enabled = false;
        characterStats = GameObject.Find("Lander").GetComponent<Player>().characterStats;
    }

    public void Attack() {
        Debug.Log(this.name + " attack!");
        StartCoroutine(WeaponStrike());

    }

    public void SpecialAttack() {
        Debug.Log(this.name + " special attack!");
        StartCoroutine(WeaponStrike());
    }

    void OnTriggerEnter(Collider other) {
        if (other.tag == "Enemy") {
            Debug.Log("Prepare to hurt, " + other.name);
            other.GetComponent<IEnemy>().TakeDamage(characterStats.GetStatistic(BaseStatistic.BaseStatisticType.power).GetFinalStatValue());
        }
    }
    
    IEnumerator WeaponStrike() {
        hitBox.enabled = true;
        yield return new WaitForSeconds(1f);
        hitBox.enabled = false;
    }

}
