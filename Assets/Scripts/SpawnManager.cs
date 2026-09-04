using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] insects;

    public GameObject eagle;

    public float startSpawnDelay = 2f;
    public float eagleSpawnRate = 4f;
    public float insectSpawnRate = 2f;

    GameObject player;

    bool canSpawnInsect;
    bool canSpawnEagle;

    private int currentDifficulty;
    // Start is called before the first frame update
    void Start()
    {
        canSpawnEagle = true;
        canSpawnInsect = true;

        currentDifficulty = GameManager.Instance.difficultyLevel;

        player = GameObject.FindWithTag("Player");

        //InvokeRepeating("SpawnBirds", startSpawnDelay, spawnRate);
        InvokeRepeating("SpawnInsects", startSpawnDelay, eagleSpawnRate);
    }

    private void Update()
    {
        if (canSpawnEagle)
        {
            canSpawnEagle = false;
            StartCoroutine(SpawnBirds());
        }

        if (canSpawnInsect)
        {
            canSpawnInsect = false;
            StartCoroutine(SpawnInsects());
        }
    }

    IEnumerator SpawnBirds()
    {
        float difficulty = GameManager.Instance.difficultyLevel;
        float spawnRate = eagleSpawnRate - ((difficulty - 1) * 0.25f);
        yield return new WaitForSeconds(spawnRate);

        if (player == null)
            yield break;

        GameObject enemy = Instantiate(eagle, GenerateSpawnArea(10f), Quaternion.identity);
        Obstacle enemyScript = enemy.GetComponent<Obstacle>();

        enemyScript.speed += (difficulty - 1) * 2.5f;

        canSpawnEagle = true;
    }

    IEnumerator SpawnInsects()
    {
        float difficulty = GameManager.Instance.difficultyLevel;
        float spawnRate = insectSpawnRate + ((difficulty - 1) * 0.25f);

        yield return new WaitForSeconds(spawnRate);

        if (player == null)
            yield break;

        int index = Random.Range(0, insects.Length);

        GameObject insect = Instantiate(insects[index], GenerateSpawnArea(4f), Quaternion.identity);
        Insects insectScript = insect.GetComponent<Insects>();

        insectScript.speed += (difficulty - 1) * 0.5f; 

        canSpawnInsect = true;
    }

    private Vector3 GenerateSpawnArea(float offset)
    {
        Camera cam = Camera.main;

        Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1, 1, cam.nearClipPlane));
        Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, cam.nearClipPlane));

        int side = Random.Range(0, 4);

        float x;
        float y;

        switch (side)
        {
            case 0:
                x = bottomLeft.x - offset;
                y = Random.Range(bottomLeft.y, topRight.y);
                break;

            case 1:
                x = topRight.x + offset;
                y = Random.Range(bottomLeft.y, topRight.y);
                break;

            case 2:
                x = Random.Range(bottomLeft.x, topRight.x);
                y = bottomLeft.y - offset;
                break;

            default:
                x = Random.Range(bottomLeft.x, topRight.x);
                y = topRight.y + offset;
                break;
        }

        return new Vector3(x, y, 0f);
    }
}
