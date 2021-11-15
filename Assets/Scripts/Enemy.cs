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
    public float attackTime;

    NavMeshAgent navMeshAgent;
    Health health;
    CharacterStats characterStats;

    void Awake() {
        navMeshAgent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();

        characterStats = new CharacterStats(power, toughness, agility);
    }
 
    public void Attack() {
<<<<<<< HEAD

=======
        Debug.Log("I don't have an attack function yet!");
>>>>>>> new
    }   

    public void TakeDamage(int dmg) {
        if ((this.health.GetCurrentHealth() - dmg) <= 0) {
            Die();
        }
        health.TakeDamage(dmg);
    } 

    public void Die() {
        CombatEvents.EnemyDied(this);
        this.spawner.Respawn();
    }
}
