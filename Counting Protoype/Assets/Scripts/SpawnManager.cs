using UnityEngine;

public class PrefabSpawner : MonoBehaviour
{
    [Header("Prefab Settings")]
    public GameObject prefabToSpawn;
    public Transform spawnPoint;

    [Header("Timing Settings")]
    public float spawnInterval = 2f;   // Time between spawns
    public float spawnDuration = 10f;  // Total time to keep spawning

    private float timer = 0f;
    private float durationTimer = 0f;

    void Update()
    {
        // Track total duration
        durationTimer += Time.deltaTime;

        if (durationTimer >= spawnDuration)
            return;

        // Track interval
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnPrefab();
            timer = 0f;
        }
    }

    void SpawnPrefab()
    {
        Instantiate(prefabToSpawn, spawnPoint.position, spawnPoint.rotation);
    }
}