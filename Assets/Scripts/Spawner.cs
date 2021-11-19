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
        instance.spawner = this;

        spawnReady = false;
    }

    private void OnDrawGizmos() {
        Gizmos.color = Color.red;
        Gizmos.DrawMesh(spawnee.GetComponent<MeshFilter>().sharedMesh, transform.position, Quaternion.identity, Vector2.one);
        Gizmos.DrawIcon(transform.position, "Portal.png", true);
    }
}
