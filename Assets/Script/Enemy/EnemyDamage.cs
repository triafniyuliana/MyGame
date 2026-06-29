using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float damageInterval = 1f;

    private float nextDamageTime;

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (Time.time >= nextDamageTime)
        {
            PlayerHealth.Instance.TakeDamage(damage);
            nextDamageTime = Time.time + damageInterval;
        }
    }
}