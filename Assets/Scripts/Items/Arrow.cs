using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    public Vector3 direction;
    float range = 20f;
    int damage = 4;
    Vector3 spawnPosition;
    Cinemachine.CinemachineImpulseSource source;

    void Start() {
        GetComponent<Rigidbody>().AddForce(direction * 500f);
        spawnPosition = transform.position;

        source = GetComponent<Cinemachine.CinemachineImpulseSource>();
        source.GenerateImpulse(Camera.main.transform.forward);
    }

    void Update() {
        if (Vector3.Distance(spawnPosition, transform.position) >= range) {
            RemoveArrow();
        }
    }

    void OnCollisionEnter(Collision other) {
        if (other.transform.tag == "Enemy") {
            other.transform.GetComponent<IEnemy>().TakeDamage(damage);
        }
        RemoveArrow();
    }

    void RemoveArrow() {
        Destroy(gameObject);
    }
}
