using UnityEngine;

public class AsteroidController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float moveSpeed = 2.5f;
    [SerializeField] float rotationSpeed = 60f;

    [Header("Explosion & Drop")]
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] GameObject starPrefab;
    [SerializeField] GameObject shieldPrefab;
    [Range(0f, 1f)][SerializeField] float dropChance = 0.5f;
    [Range(0f, 1f)][SerializeField] float shieldChance = 0.2f;

    [Header("Health")]
    [SerializeField] int maxHealth = 1;

    int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        transform.Translate(Vector2.down * moveSpeed * Time.deltaTime, Space.World);
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);

        if (transform.position.y < -6f)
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
            GameObject dropPrefab = subRoll <= shieldChance ? shieldPrefab : starPrefab;
            if (dropPrefab)
                Instantiate(dropPrefab, transform.position, Quaternion.identity);
        }
    }
}