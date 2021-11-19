using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    public static int level;
    public static  int currentExperience;
    public static int requiredExperience {get {return level * (level * 25);}}

    // Start is called before the first frame update
    void Start()
    {
        CombatEvents.OnEnemyDeath += EnemyToExperience;
        level = 1;
        GainExperience(1);
    }

    public static void EnemyToExperience(IEnemy enemy) {
        GainExperience(enemy.experience);
    }

    public static void GainExperience(int amount) {
        currentExperience += amount;
        while(currentExperience >= requiredExperience) {
            currentExperience -= requiredExperience;
            level++;
        }

        UIEventHandler.PlayerLevelChanged();
    }
}
