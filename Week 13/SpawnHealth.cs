using UnityEngine;

public class SpawnHealth : MonoBehaviour
{
    public GameObject healthPrefab;
    public float spawnRangeX;
    public float spawnRangeY;

    void Start()
    {
        Spawn();
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = new Vector3(randomX, randomY, 0f);

        Instantiate(healthPrefab, spawnPosition, Quaternion.identity);
    }
}