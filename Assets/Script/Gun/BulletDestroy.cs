using UnityEngine;

public class BulletDestroy : MonoBehaviour
{
    [Header("Bullet Setting")]
    public float destroyTime = 3f;
    public int damage = 1;

    private void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>();

        if (enemy == null)
        {
            enemy = collision.gameObject.GetComponentInParent<EnemyHealth>();
        }

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}