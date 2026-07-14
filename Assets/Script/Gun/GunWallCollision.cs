using UnityEngine;

public class GunWallCollision : MonoBehaviour
{
    [Header("Referensi")]
    public Transform mainCamera;       // drag Main Camera di sini
    public LayerMask wallLayer;        // pilih layer tembok/map di Inspector

    [Header("Posisi Normal Gun")]
    public Vector3 normalLocalPosition = new Vector3(0.3f, -0.2f, 0.5f);

    [Header("Setting")]
    public float pushDistance = 0.3f;  // jarak aman dari tembok
    public float smoothSpeed = 10f;    // kecepatan gun narik/balik posisi

    void LateUpdate()
    {
        if (mainCamera == null) return;

        Vector3 targetWorldPos = mainCamera.TransformPoint(normalLocalPosition);
        Vector3 direction = targetWorldPos - mainCamera.position;
        float distance = direction.magnitude;

        Vector3 desiredLocalPos = normalLocalPosition;

        if (Physics.Raycast(mainCamera.position, direction.normalized, out RaycastHit hit, distance, wallLayer))
        {
            float safeDistance = Mathf.Max(hit.distance - pushDistance, 0.1f);
            float ratio = safeDistance / distance;

            desiredLocalPos = normalLocalPosition * ratio;
        }

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            desiredLocalPos,
            Time.deltaTime * smoothSpeed
        );
    }
}