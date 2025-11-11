using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    [SerializeField] GameObject asteroidPrefab;
    [SerializeField] float spawnInterval = 2.5f;
    [SerializeField] float xRange = 7.5f;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            Vector2 spawnPos = new Vector2(Random.Range(-xRange, xRange), 6.5f);
            Instantiate(asteroidPrefab, spawnPos, Quaternion.identity);
        }
    }
}
