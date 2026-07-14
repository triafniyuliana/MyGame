using UnityEngine;

public class GunShoot : MonoBehaviour
{
    [Header("Bullet Setting")]
    public GameObject bulletPrefab;
    public Transform spawnPoint;
    public float bulletSpeed = 30f;

    [Header("Aim Setting")]
    public Camera mainCamera;
    public float shootRange = 100f;
    public LayerMask raycastIgnoreMask; // isi dengan layer Player/Gun agar tidak kena diri sendiri

    [Header("Visual Aim (opsional)")]
    public Transform gunVisual;       // drag object mesh Gun ke sini kalau mau laras ikut menghadap crosshair
    public bool aimGunVisual = true;
    public float aimSmoothSpeed = 15f;

    [Header("Pickup Status")]
    public bool isEquipped = false;   // true setelah gun di-pickup

    private void Update()
    {
        if (isEquipped && aimGunVisual && gunVisual != null)
        {
            AimGunVisualAtCrosshair();
        }
    }

    private void AimGunVisualAtCrosshair()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (mainCamera == null) return;

        Vector3 targetPoint = GetCrosshairTargetPoint();
        Vector3 dir = (targetPoint - gunVisual.position).normalized;

        if (dir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            gunVisual.rotation = Quaternion.Slerp(gunVisual.rotation, targetRot, Time.deltaTime * aimSmoothSpeed);
        }
    }

    private Vector3 GetCrosshairTargetPoint()
    {
        // Titik tengah layar / arah crosshair
        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, shootRange, ~raycastIgnoreMask))
        {
            return hit.point;
        }
        else
        {
            return ray.GetPoint(shootRange);
        }
    }

    public void Shoot()
    {
        if (!isEquipped)
        {
            Debug.Log("Belum pickup gun, tidak bisa menembak!");
            return;
        }

        if (bulletPrefab == null)
        {
            Debug.LogWarning("Bullet Prefab belum diisi!");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogWarning("Spawn Point belum diisi!");
            return;
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null)
        {
            Debug.LogWarning("Main Camera belum ditemukan!");
            return;
        }

        Vector3 targetPoint = GetCrosshairTargetPoint();

        // Arah peluru dari spawnPoint menuju titik crosshair
        Vector3 shootDirection = (targetPoint - spawnPoint.position).normalized;

        GameObject bullet = Instantiate(
            bulletPrefab,
            spawnPoint.position,
            Quaternion.LookRotation(shootDirection)
        );

        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = shootDirection * bulletSpeed;
        }
        else
        {
            Debug.LogWarning("Bullet tidak punya Rigidbody!");
        }

        // Mainkan suara tembak
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayShootSound();
        }

        Debug.Log("Shoot ke arah crosshair!");
    }
}