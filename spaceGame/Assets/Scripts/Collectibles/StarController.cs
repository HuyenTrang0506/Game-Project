using UnityEngine;

public class StarController : MonoBehaviour
{
    [SerializeField] float fallSpeed = 2.5f;

    void Update()
    {
        transform.Translate(Vector2.down * fallSpeed * Time.deltaTime);
        if (transform.position.y < -6f)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreManager.Instance?.AddScore(10);
            Destroy(gameObject);
        }
    }
}
