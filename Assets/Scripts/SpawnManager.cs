using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] insects;

    public GameObject birds;


    public float startSpawnDelay = 2f;
    public float spawnRate = 2f;

    GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player");

        InvokeRepeating("SpawnBirds", startSpawnDelay, spawnRate);
        InvokeRepeating("SpawnInsects", startSpawnDelay, spawnRate);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnBirds()
    {
        if (player == null)
            return;

        Vector3 spawnPos = new Vector3(14, Random.Range(-18,18), 0);

        Instantiate(birds, spawnPos, Quaternion.identity);
    }

    void SpawnInsects()
    {
        if (player == null)
            return;

        int index = Random.Range(0, insects.Length);
        Vector3 spawnPos = new Vector3(14, Random.Range(-18, 18), 0);

        Instantiate(insects[index], spawnPos, Quaternion.identity);
    }
}
