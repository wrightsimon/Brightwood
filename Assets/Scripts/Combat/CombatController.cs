using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatController : MonoBehaviour
{

    Animator _animator;
    public Transform attackPoint;
    public LayerMask enemyLayers;

    public float attackRange = 0.5f;
    public int attackDamage = 40;
    public float attackRate = 2f;   //currently unused

    float nextAttackTime = 0;   //currently unused

    void Awake() 
    {
        _animator = GetComponent<Animator>();
    }

    public void Attack() {
        // Play attack animation
        _animator.SetTrigger("Attack");
    }

    void DealDamage() {
        // detect enemies in range of attack
        Collider[] hitEnemies = Physics.OverlapSphere(attackPoint.position, attackRange, enemyLayers);
        // damage those enemies
        foreach(Collider enemy in hitEnemies) {
            enemy.GetComponent<Health>().TakeDamage(attackDamage);
        }
    }

    void OnDrawGizmosSelected() {
        if (attackPoint == null) { return; }

        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
