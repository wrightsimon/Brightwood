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
    float distanceFromPlayer;
    float minSpawnDistance = 100f;
    float maxSpawnDistance = 150f;
    Player player;

    // Start is called before the first frame update
    void Start()
    {
        player = FindObjectOfType<Player>();
        distanceFromPlayer = Vector3.Distance(transform.position, player.transform.position);
        if (distanceFromPlayer > minSpawnDistance && distanceFromPlayer <= maxSpawnDistance) {
            Spawn();
            currentTime = respawnDelay;
        } else {
            Respawn();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnReady) {
            currentTime -= Time.deltaTime;
            if (currentTime <= 0) {
                distanceFromPlayer = Vector3.Distance(transform.position, player.transform.position);
                if (distanceFromPlayer > minSpawnDistance && distanceFromPlayer <= maxSpawnDistance) {
                    Spawn();
                }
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
        IEnemy instance = Instantiate(spawnee, transform.position, Quaternion.identity, this.transform).GetComponent<IEnemy>();
        instance.spawner = this;

        spawnReady = false;
    }

    private void OnDrawGizmos() {
        Gizmos.color = Color.red;
        Gizmos.DrawMesh(spawnee.GetComponent<MeshFilter>().sharedMesh, transform.position, Quaternion.identity, Vector2.one);
        Gizmos.DrawIcon(transform.position, "Portal.png", true);
    }
}
