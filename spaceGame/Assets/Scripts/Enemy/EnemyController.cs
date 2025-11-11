using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float moveSpeed = 3f;

    [Header("Explosion & Drop")]
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] GameObject starPrefab;
    [SerializeField] GameObject shieldPrefab;
    [Range(0f, 1f)][SerializeField] float dropChance = 0.45f;
    [Range(0f, 1f)][SerializeField] float shieldChance = 0.35f;

    [Header("Health")]
    [SerializeField] int maxHealth = 1;

    int currentHealth;
    float camHeight;

    void Start()
    {
        camHeight = Camera.main.orthographicSize;
        currentHealth = maxHealth;
    }

    void Update()
    {
        transform.Translate(Vector2.down * moveSpeed * Time.deltaTime);

        if (transform.position.y < -camHeight - 1f)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerBullet"))
        {
            currentHealth--;

            if (currentHealth <= 0)
            {
                if (explosionPrefab)
                    Instantiate(explosionPrefab, transform.position, Quaternion.identity);

                TryDropItem();
                Destroy(gameObject);
            }

            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Player"))
        {
            if (explosionPrefab)
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    void TryDropItem()
    {
        float roll = Random.value;
        if (roll <= dropChance)
        {
            float subRoll = Random.value;
            GameObject prefabToDrop = subRoll <= shieldChance ? shieldPrefab : starPrefab;

            if (prefabToDrop != null)
            {
                Instantiate(prefabToDrop, transform.position, Quaternion.identity);
            }
        }
    }
}
