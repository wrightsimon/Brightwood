using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public CharacterStats characterStats;
<<<<<<< HEAD
    public Health health;
    public PlayerLevel playerLevel;
=======
    Health health;
    PlayerLevel playerLevel;
>>>>>>> new

    void Awake() {
        health = GetComponent<Health>();
        playerLevel = GetComponent<PlayerLevel>();
        
        characterStats = new CharacterStats(10, 10, 10);
    }

    void TakeDamage(int dmg) {
        health.TakeDamage(dmg);
    }
}
