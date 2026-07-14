using UnityEngine;

public class GunPickup : MonoBehaviour
{
    [Header("Referensi")]
    public Transform gunHolder;
    public Transform mainCamera;
    public GameObject btnShootUI;

    private bool isPickedUp = false;

    void Start()
    {
        DoPickup();
    }

    void Update()
    {
        if (isPickedUp && mainCamera != null)
        {
            transform.rotation = mainCamera.rotation;
        }
    }

    void DoPickup()
    {
        if (isPickedUp) return;

        isPickedUp = true;

        transform.SetParent(gunHolder);
        transform.localPosition = new Vector3(0.3f, -0.2f, 0.5f);
        transform.localRotation = Quaternion.identity;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        foreach (Collider col in GetComponents<Collider>())
        {
            col.enabled = false;
        }

        GunShoot gunShoot = GetComponent<GunShoot>();
        if (gunShoot != null)
        {
            gunShoot.enabled = true;
            gunShoot.isEquipped = true;
        }

        if (btnShootUI != null)
            btnShootUI.SetActive(true);

        Debug.Log("Gun otomatis diambil saat game mulai!");
    }
}