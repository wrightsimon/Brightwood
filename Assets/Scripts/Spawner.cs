using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject spawnee;

    public bool respawn;
    public float respawnDelay;

    bool spawnReady;
    float currentTime;

    // Start is called before the first frame update
    void Start()
    {
        Spawn();
        currentTime = respawnDelay;
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnReady) {
            currentTime -= Time.deltaTime;
            if (currentTime <= 0) {
                Spawn();
            }
        }
    }

    public void Respawn() 
    {
        spawnReady = true;
        currentTime = respawnDelay;
    }

    void Spawn() 
    {
        IEnemy instance = Instantiate(spawnee, transform.position, Quaternion.identity).GetComponent<IEnemy>();
<<<<<<< HEAD
=======
        instance.spawner = this;
>>>>>>> new

        spawnReady = false;
    }
}
