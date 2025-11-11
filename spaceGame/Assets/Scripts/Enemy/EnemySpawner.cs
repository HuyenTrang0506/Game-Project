using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] float spawnInterval = 1.5f;

    float timer;
    float screenHalfWidth;

    void Start()
    {
        float camHalfHeight = Camera.main.orthographicSize;
        screenHalfWidth = camHalfHeight * Camera.main.aspect;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        if (!enemyPrefab) return;

        float halfWidth = 0.5f;
        SpriteRenderer sr = enemyPrefab.GetComponent<SpriteRenderer>();
        if (sr != null)
            halfWidth = sr.bounds.extents.x;

        float xMin = -screenHalfWidth + halfWidth;
        float xMax = screenHalfWidth - halfWidth;
        float randomX = Random.Range(xMin, xMax);

        Vector2 spawnPos = new Vector2(randomX, Camera.main.orthographicSize + 1f);
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
