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

    public void Die() {
        _animator.SetBool("isDead", true);
        //GetComponent<Collider>().enabled = false;
        Destroy(this.gameObject, 5);
    }

    public int GetCurrentHealth() {
        return currentHealth;
    }
}
