using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    Animator _animator;
    public HealthBar healthBar;

    public int maxHealth = 100;
    int currentHealth;

    void Awake() {
        _animator = GetComponent<Animator>();
    }

    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth;
        if (healthBar != null) {
            healthBar.SetMaxHealth(maxHealth);
        }
    }

    public void TakeDamage(int dmg) {
        currentHealth -= dmg;
        _animator.SetTrigger("Hurt");

        if (healthBar != null) {
            healthBar.SetHealth(currentHealth);
        }

        if (currentHealth <= 0) {
            Die();
        }
    }

    void Die() {
        _animator.SetBool("IsDead", true);
        GetComponent<Collider>().enabled = false;
        this.enabled = false;
    }

    public int GetCurrentHealth() {
        return currentHealth;
    }
}
