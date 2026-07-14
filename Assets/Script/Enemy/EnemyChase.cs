using UnityEngine;
using UnityEngine.AI;

public class EnemyChase : MonoBehaviour
{
    public Transform player;
    public NavMeshAgent agent;
    public float detectionRange = 10f;
    public float attackRange = 2f;

    private EnemyPatrol patrol; // referensi ke script patrol yang sudah ada

    void Start()
    {
        patrol = GetComponent<EnemyPatrol>(); // ambil otomatis, tanpa ubah EnemyPatrol
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {
            // Player kedeteksi -> matikan patrol, aktifkan chase
            if (patrol != null) patrol.enabled = false;

            agent.SetDestination(player.position);

            if (distance <= attackRange)
            {
                agent.isStopped = true;
                // panggil fungsi attack di sini
            }
            else
            {
                agent.isStopped = false;
            }
        }
        else
        {
            // Player kabur jauh -> nyalain lagi patrol
            if (patrol != null) patrol.enabled = true;
        }
    }
}