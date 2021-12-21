using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bow : MonoBehaviour, IWeapon, IProjectileWeapon
{
    public List<BaseStatistic> stats { get; set; }
    public Transform projectileSpawn { get; set; }
    Arrow arrow;

    void Awake() {
        projectileSpawn = transform.Find("spawnPoint");
        arrow = Resources.Load<Arrow>("Weapons/Projectiles/Arrow");
    }

    public void Attack() {
        ShootProjectile();
        Debug.Log(this.name + " attack!");
    }

    public void SpecialAttack() {
        Debug.Log(this.name + " special attack!");
    }

    public void ShootProjectile() {
        Arrow arrowInstance = (Arrow)Instantiate(arrow, projectileSpawn.position, Quaternion.LookRotation(projectileSpawn.right, projectileSpawn.forward));
        arrowInstance.direction = projectileSpawn.right;
    }
    
}
