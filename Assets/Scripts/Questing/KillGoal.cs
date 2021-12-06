using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillGoal : Goal
{

    public int enemyID;
    
    public KillGoal(Quest quest, int enemyID, string description, bool completed, int currentAmount, int requiredAmount) {
        this.quest = quest;
        this.enemyID = enemyID;
        this.description = description;
        this.completed = completed;
        this.currentAmount = currentAmount;
        this.requiredAmount = requiredAmount;
    }

    public override void Init()
    {
        base.Init();
        CombatEvents.OnEnemyDeath += EnemyDied; 
    }

    void EnemyDied(IEnemy enemy) {
        if (enemy.ID == this.enemyID) { 
            Debug.Log("Detected enemy death: " + enemyID); 
            this.currentAmount++;
            Evaluate();
        }
    }
}
