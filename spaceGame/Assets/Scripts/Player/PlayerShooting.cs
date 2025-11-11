using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Shooting Settings")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] float fireRate = 0.25f;   
    [SerializeField] bool autoFire = true;     

    float fireTimer;

    void Update()
    {
        fireTimer += Time.deltaTime;

        if (autoFire)
        {
            TryShoot();
        }
        else
        {
            if (Input.GetKey(KeyCode.Space))
                TryShoot();
        }
    }

    void TryShoot()
    {
        if (fireTimer >= fireRate && bulletPrefab && firePoint)
        {
            fireTimer = 0f;
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        }
    }
}
