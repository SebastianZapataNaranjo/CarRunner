using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public float spawnZ = 20f;
    public float laneDistance = 2f;

    private float spawnInterval = 2f;
    private float minInterval = 0.6f;
    private float timer = 0f;
    private float difficultyTimer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        difficultyTimer += Time.deltaTime;

        // Cada 8 segundos, reduce el intervalo de spawn (más difícil)
        if (difficultyTimer >= 8f)
        {
            difficultyTimer = 0f;
            spawnInterval = Mathf.Max(minInterval, spawnInterval - 0.2f);
        }

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnObstacle();
        }
    }

    void SpawnObstacle()
    {
        int lane = Random.Range(0, 3);
        Vector3 pos = new Vector3((lane - 1) * laneDistance, 0.5f, spawnZ);
        Instantiate(obstaclePrefab, pos, Quaternion.identity);
    }
}