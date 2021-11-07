using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sword : MonoBehaviour, IWeapon
{
    public List<BaseStatistic> stats { get; set; }
    BoxCollider hitBox;

    void Awake() {
        hitBox = GetComponent<BoxCollider>();
    }

    public void Attack() {
        Debug.Log(this.name + " attack!");
        WeaponStrike();

    }

    public void SpecialAttack() {
        Debug.Log(this.name + " special attack!");
        WeaponStrike();
    }

    void OnTriggerEnter(Collider other) {
        if (other.tag == "Enemy") {
            other.GetComponent<IEnemy>().TakeDamage(stats[0].GetFinalStatValue());
        }
    }
    
    IEnumerator WeaponStrike() {
        hitBox.enabled = true;
        yield return new WaitForSeconds(0.5f);
        hitBox.enabled = false;
    }
}
