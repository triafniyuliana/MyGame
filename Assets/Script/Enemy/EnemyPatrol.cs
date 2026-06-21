using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float patrolDistance = 5f;

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool movingForward = true;
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        startPosition = transform.position;
        targetPosition = startPosition + transform.forward * patrolDistance;

        Debug.Log("Start: " + startPosition + " | Target: " + targetPosition);
    }

    private void FixedUpdate()
    {
        Vector3 destination = movingForward ? targetPosition : startPosition;
        Vector3 direction = (destination - transform.position).normalized;
        direction.y = 0f;

        rb.MovePosition(transform.position + direction * moveSpeed * Time.fixedDeltaTime);

        float distance = Vector3.Distance(
            new Vector3(transform.position.x, 0, transform.position.z),
            new Vector3(destination.x, 0, destination.z)
        );

        if (distance < 0.2f)
            movingForward = !movingForward;

        // Rotate menghadap arah gerak
        if (direction != Vector3.zero)
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction),
                10f * Time.fixedDeltaTime
            );
    }
}