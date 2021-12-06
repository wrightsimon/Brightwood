using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour, IEnemy
{
    public Spawner spawner {get; set;}

    public int ID { get; set; }
    public int enemyID;
    public int  power, toughness, agility;
    public int experience { get; set; }
    public DropTable dropTable;
    public PickupItem pickupItem;
    public float attackRate;

    NavMeshAgent navMeshAgent;
    Health health;
    CharacterStats characterStats;
    SphereCollider hitBox;
    
    int poweredDamage, toughenedDmg, agileAttackRate;

    void Awake() {
        navMeshAgent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();
        hitBox = GetComponent<SphereCollider>();
        hitBox.enabled = false;

        characterStats = new CharacterStats(power, toughness, agility);

        dropTable = new DropTable();
        dropTable.lootDrops = new List<LootDrop> {
            new LootDrop("sword", 25),
            new LootDrop("bow", 25),
            new LootDrop("potion_log", 25)
        };
    }

    void Start() {
        ID = enemyID;
        poweredDamage = 5 + (int)Mathf.Floor((power - 10)/2);
        attackRate = 2 / (100/agility);
    }
 
    public void Attack() {
        CreatureAttack();
    }   

    public void TakeDamage(int dmg) {
        dmg = dmg - (int)Mathf.Floor(toughenedDmg-10)/2;

        if ((this.health.GetCurrentHealth() - dmg) <= 0) {
            Die();
            return;
        }
        health.TakeDamage(dmg);
    } 

    public void Die() {
        CombatEvents.EnemyDied(this);
        DropLoot();
        this.spawner.Respawn();
        health.Die();
    }

    void DropLoot() {
        Item item = dropTable.GetDrop();
        if (item != null) {
            Debug.Log(name + " dropped a " + item.name);
            PickupItem instance = Instantiate(pickupItem, transform.position, Quaternion.identity);
            instance.ItemDrop = item;
        }
    }

    void OnTriggerEnter(Collider other) {
        if (other.GetComponent<Health>() != null && hitBox.enabled == true) {
            other.GetComponent<Health>().TakeDamage(poweredDamage);
        }
    }

    IEnumerator CreatureAttack() {
        hitBox.enabled = true;
        yield return new WaitForSeconds(attackRate);
        hitBox.enabled = false;
    }
}
