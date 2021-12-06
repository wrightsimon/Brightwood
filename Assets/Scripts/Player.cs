using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public CharacterStats characterStats;
    Health health;
    public PlayerLevel playerLevel;

    public Collider target;  //PUBLIC FOR DEBUG
    bool hasTarget;

    void Awake() {
        //Debug.Log("Calling the Player Awake function");

        health = GetComponent<Health>();
        playerLevel = GetComponent<PlayerLevel>();
        characterStats = new CharacterStats(10, 10, 10);
    }
    
    void TakeDamage(int dmg) {
        health.TakeDamage(dmg);
    }

    void OnTriggerEnter(Collider other) {
        //Debug.Log(other.name + " has entered the target sphere of " + name);
        if (other.tag == "Enemy" || other.tag == "Interactable"){
            target = other;
        }
    }

    void OnTriggerExit() {
        target = null;
    }

    public void LookAtTarget() {
        Vector3 lookTarget = target.gameObject.transform.position - transform.position; 
        Debug.DrawRay(transform.position, lookTarget, Color.red, 1f, false);
        float lookAngle = Vector3.SignedAngle(transform.forward, lookTarget, transform.up);
        transform.RotateAround(transform.position, transform.up, lookAngle);
        Debug.DrawRay(transform.position, transform.forward, Color.blue, 1f, false);
    }
}
