using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] insects;

    public GameObject birds;


    public float startSpawnDelay = 2f;
    public float spawnRate = 2f;
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("SpawnBirds", startSpawnDelay, spawnRate);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnBirds()
    {
        Vector3 spawnPos = new Vector3(14, Random.Range(-18,18), 0);

        Instantiate(birds, spawnPos, Quaternion.identity);
    }
}
