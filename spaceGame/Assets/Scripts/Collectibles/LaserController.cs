using UnityEngine;

public class LaserController : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] float maxY = 6.5f;
    [SerializeField] float lifeTime = 3f;

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rb.linearVelocity = Vector2.up * speed;
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        if (transform.position.y > maxY)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Destroy(gameObject);  
        }
    }
}
