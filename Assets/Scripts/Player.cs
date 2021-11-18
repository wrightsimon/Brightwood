using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public CharacterStats characterStats;
    Health health;
    public PlayerLevel playerLevel;

    void Awake() {
        health = GetComponent<Health>();
        playerLevel = GetComponent<PlayerLevel>();
        
        characterStats = new CharacterStats(10, 10, 10);
    }

    void Start() {
        Debug.Log("Lander's level is: " + playerLevel.level);
    }

    void TakeDamage(int dmg) {
        health.TakeDamage(dmg);
    }
}
