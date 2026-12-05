using UnityEngine;

public class DronePatrol : MonoBehaviour
{
    [Header("Patrol Points")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float waitAtPoint = 0.5f;
    [SerializeField] private float turnSpeed = 8f;

    private Transform targetPoint;
    private float waitTimer;

    private void Start()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogError(
                "DronePatrol: Assign Point A and Point B in the Inspector.",
                this
            );
            enabled = false;
            return;
        }

        // Begin at whichever endpoint is closer to the drone.
        float distanceToA = Vector3.Distance(transform.position, pointA.position);
        float distanceToB = Vector3.Distance(transform.position, pointB.position);

        targetPoint = distanceToA <= distanceToB ? pointB : pointA;
    }

    private void Update()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        Vector3 toTarget = targetPoint.position - transform.position;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPoint.position,
            moveSpeed * Time.deltaTime
        );

        Vector3 flatDirection = Vector3.ProjectOnPlane(toTarget, Vector3.up);

        if (flatDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(flatDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );
        }

        if (Vector3.Distance(transform.position, targetPoint.position) < 0.05f)
        {
            targetPoint = targetPoint == pointA ? pointB : pointA;
            waitTimer = waitAtPoint;
        }
    }

    private void OnDrawGizmos()
    {
        if (pointA == null || pointB == null)
            return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(pointA.position, pointB.position);
        Gizmos.DrawWireSphere(pointA.position, 0.25f);
        Gizmos.DrawWireSphere(pointB.position, 0.25f);
    }
}