using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IEnemy
{
    Spawner spawner { get; set; }
    int ID { get; set; }
    int experience { get; set; }

    void TakeDamage(int amount);
    void Attack();
    void Die();
}
