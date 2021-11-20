using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    public int level;
    public int currentExperience;
    public int requiredExperience {get {return level * (level * 25);}}

    void Awake() {
        Debug.Log("Calling the PlayerLevel Awake function");
    }

    // Start is called before the first frame update
    void Start()
    {
        CombatEvents.OnEnemyDeath += EnemyToExperience;
        level = 1;
        GainExperience(1);
    }

    public void EnemyToExperience(IEnemy enemy) {
        GainExperience(enemy.experience);
    }

    public void GainExperience(int amount) {
        Debug.Log("Player has gained experience!");
        currentExperience += amount;
        while(currentExperience >= requiredExperience) {
            currentExperience -= requiredExperience;
            level++;
        }

        Debug.Log("Calling the Event Handler now");
        UIEventHandler.PlayerLevelChanged();
    }
}
