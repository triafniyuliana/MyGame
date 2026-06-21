using UnityEngine;

public class GunShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform spawnPoint;
    public float bulletSpeed = 30f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Shoot triggered");
            Shoot();
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null)
        {
            Debug.Log("Bullet Prefab kosong!");
            return;
        }
        if (spawnPoint == null)
        {
            Debug.Log("Spawn Point kosong!");
            return;
        }

        GameObject bullet = Instantiate(
            bulletPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = spawnPoint.forward * bulletSpeed;
        }
        else
        {
            Debug.Log("Bullet tidak punya Rigidbody!");
        }
    }
}