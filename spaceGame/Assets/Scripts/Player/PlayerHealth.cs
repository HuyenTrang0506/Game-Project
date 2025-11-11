using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("References")]
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Collider2D playerCollider;
    [SerializeField] GameObject shieldVisual;

    [Header("Settings")]
    [SerializeField] float invincibleTime = 2f;
    [SerializeField] int maxLives = 3;
    int currentLives;

    bool isInvincible = false;
    bool hasShield = false;

    void Reset()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        playerCollider = GetComponent<Collider2D>();
    }

    void Start()
    {
        currentLives = maxLives;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Star"))
        {
            ScoreManager.Instance?.AddScore(10);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Shield"))
        {
            ActivateShield(3f);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Enemy") || other.CompareTag("Meteor") || other.CompareTag("Asteroid"))
        {
            HandleDamage(other.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.CompareTag("Enemy") || col.collider.CompareTag("Meteor") || col.collider.CompareTag("Asteroid"))
        {
            HandleDamage(col.collider.gameObject);
        }
    }

    void HandleDamage(GameObject hitObject)
    {
        if (hasShield)
        {
            DeactivateShield();
            Destroy(hitObject);
        }
        else if (!isInvincible)
        {
            currentLives--;
            ScoreManager.Instance?.DeductScore(10);
            Destroy(hitObject);

            if (currentLives <= 0)
            {
                GameManager.Instance?.GameOver();
            }
            else
            {
                StartCoroutine(BlinkAndInvincible());
            }
        }
    }

    IEnumerator BlinkAndInvincible()
    {
        isInvincible = true;
        playerCollider.enabled = false;

        float elapsed = 0f;
        while (elapsed < invincibleTime)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(0.12f);
            elapsed += 0.12f;
        }

        spriteRenderer.enabled = true;
        playerCollider.enabled = true;
        isInvincible = false;
    }

    public void ActivateShield(float duration)
    {
        hasShield = true;
        if (shieldVisual) shieldVisual.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(ShieldTimer(duration));
    }

    IEnumerator ShieldTimer(float time)
    {
        yield return new WaitForSeconds(time);
        DeactivateShield();
    }

    void DeactivateShield()
    {
        hasShield = false;
        if (shieldVisual) shieldVisual.SetActive(false);
    }

    public int GetLives() => currentLives;
}