using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public CharacterStats characterStats;
    Health health;
    public PlayerLevel playerLevel;

    void Awake() {
        Debug.Log("Calling the Player Awake function");

        health = GetComponent<Health>();
        playerLevel = GetComponent<PlayerLevel>();
        characterStats = new CharacterStats(10, 10, 10);
    }

    void TakeDamage(int dmg) {
        health.TakeDamage(dmg);
    }
}
