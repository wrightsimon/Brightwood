using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    int level;
    int currentExperience;
    int requiredExperience {get {return level * 25;}}

    // Start is called before the first frame update
    void Start()
    {
        CombatEvents.OnEnemyDeath += EnemyToExperience;
        level = 1;
    }

    public void EnemyToExperience(IEnemy enemy) {
        GainExperience(enemy.experience);
    }

    public void GainExperience(int amount) {
        currentExperience += amount;
        while(currentExperience >= requiredExperience) {
            currentExperience -= requiredExperience;
            level++;
        }

        // UIEventHandler.PlayerLevelChanged(); TODO implement UIEventHandler
    }
}
