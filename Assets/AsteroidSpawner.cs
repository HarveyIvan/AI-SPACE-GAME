using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public Transform ship;

    public float spawnDistance = 15f;
    public float spawnInterval = 3f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnAsteroid), 1f, spawnInterval);
    }

    void SpawnAsteroid()
    {
        Vector3 spawnPosition = ship.position + ship.forward * spawnDistance;

        Instantiate(asteroidPrefab, spawnPosition, Quaternion.identity);
    }
}