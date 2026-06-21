using UnityEngine;

public class GunPickup : MonoBehaviour
{
    public Transform gunHolder;
    public Transform mainCamera;

    private bool isPickedUp = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isPickedUp)
        {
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

            // Disable semua collider setelah pickup
            foreach (Collider col in GetComponents<Collider>())
            {
                col.enabled = false;
            }
        }
    }

    void Update()
    {
        if (isPickedUp && mainCamera != null)
        {
            transform.rotation = mainCamera.rotation;
        }
    }
}