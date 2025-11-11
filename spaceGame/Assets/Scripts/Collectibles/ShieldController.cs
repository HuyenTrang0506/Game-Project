using UnityEngine;

public class ShieldController : MonoBehaviour
{
    [Header("Falling Settings")]
    [SerializeField] float fallSpeed = 2f;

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
            PlayerHealth health = other.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.ActivateShield(3f);
            }

            Destroy(gameObject);
        }
    }

}
