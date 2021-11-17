using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour, IEnemy
{
    public Spawner spawner {get; set;}

    public int ID { get; set; }
    public int  power, toughness, agility;
    public int experience { get; set; }
    public DropTable dropTable;
    public PickupItem pickupItem;
    public float attackRate;

    NavMeshAgent navMeshAgent;
    Health health;
    CharacterStats characterStats;
    
    int poweredDamage, toughenedDmg, agileAttackRate;

    void Awake() {
        navMeshAgent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();

        characterStats = new CharacterStats(power, toughness, agility);

        dropTable = new DropTable();
        dropTable.lootDrops = new List<LootDrop> {
            new LootDrop("sword", 25),
            new LootDrop("staff", 25),
            new LootDrop("potion_log", 25)
        };
    }

    void Start() {
        poweredDamage = 5 + (int)Mathf.Floor((toughness - 10)/2);
        attackRate = 2 / (100/agility);
    }
 
    public void Attack() {
<<<<<<< Updated upstream
        Debug.Log("I don't have an attack function yet!");
=======
        //Debug.Log("I don't have an attack function yet!");
>>>>>>> Stashed changes
    }   

    public void TakeDamage(int dmg) {
        dmg = dmg - (int)Mathf.Floor(toughenedDmg-10)/2;

        if ((this.health.GetCurrentHealth() - dmg) <= 0) {
            Die();
        }
        health.TakeDamage(dmg);
    } 

    public void Die() {
        CombatEvents.EnemyDied(this);
        DropLoot();
        this.spawner.Respawn();
    }

    void DropLoot() {
        Item item = dropTable.GetDrop();
        if (item != null) {
            PickupItem instance = Instantiate(pickupItem, transform.position, Quaternion.identity);
            instance.ItemDrop = item;
        }
    }
}
