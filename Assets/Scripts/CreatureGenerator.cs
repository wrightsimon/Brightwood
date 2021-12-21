using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreatureGenerator : MonoBehaviour
{
    public Terrain terrain;
    public TerrainGenerator generator;
    public int pixWidth;
    public int pixHeight;
    [SerializeField]
    public List<Spawner> spawners;
    public GameObject category;

    void Start() {
        terrain = FindObjectOfType<Terrain>();
        generator = terrain.GetComponent<TerrainGenerator>();
        pixWidth = generator.width;
        pixHeight = generator.height;
        CalcNoise();
        transform.position = Vector3.zero;
    }

    void CalcNoise() {
        for (int indexx = 0; indexx < pixWidth; indexx += 32) {
            float xValue = indexx;
            for (int indexy = 0; indexy < pixHeight; indexy += 32) {
                float yValue = indexy;
                float noiseValue = Mathf.PerlinNoise(xValue, yValue);
                if (noiseValue <= 0.99) {
                    GenerateSpawner(xValue, yValue);
                }
            }
        }
    }

    void GenerateSpawner(float x, float z) {
        int num = Random.Range(0, spawners.Count);
        
        Vector3 pos = new Vector3(x, 40, z);
        pos.y = terrain.SampleHeight(pos);
        transform.position = pos;

        Instantiate(spawners[num], transform.position, Quaternion.identity, category.transform);
    }
}
