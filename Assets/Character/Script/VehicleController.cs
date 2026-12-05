
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CapsuleCollider vehicleCollider;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float reverseSpeed = 4f;

    [Header("Steering")]
    [SerializeField] private float turnSpeed = 100f;

    [Header("Collision")]
    [SerializeField] private float collisionPadding = 0.02f;

    private Rigidbody rb;
    private bool isDriving;

    private float inputX;
    private float inputY;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (vehicleCollider == null)
            vehicleCollider = GetComponentInChildren<CapsuleCollider>();
    }

    public void SetDriving(bool driving)
    {
        isDriving = driving;

        if (!driving)
        {
            inputX = 0f;
            inputY = 0f;
        }
    }

    private void Update()
    {
        if (!isDriving)
        {
            inputX = 0f;
            inputY = 0f;
            return;
        }

        inputX = Input.GetAxisRaw("Horizontal");
        inputY = Input.GetAxisRaw("Vertical");
    }

    private void FixedUpdate()
    {
        if (!isDriving || vehicleCollider == null)
            return;

        MoveVehicle();
        SteerVehicle();
    }


    private void MoveVehicle()
    {
        float speed = inputY >= 0f
            ? moveSpeed
            : reverseSpeed;

        Vector3 forward = Vector3.ProjectOnPlane(
            rb.rotation * Vector3.forward,
            Vector3.up
        ).normalized;

        Vector3 displacement =
            forward * inputY * speed * Time.fixedDeltaTime;

        float distance = displacement.magnitude;

        if (distance <= 0f)
            return;

        // This direction correctly accounts for forward AND reverse.
        Vector3 movementDirection = displacement.normalized;

        GetCapsulePoints(
            out Vector3 point1,
            out Vector3 point2,
            out float radius
        );

        // Check for obstacles in the actual movement direction.
        if (Physics.CapsuleCast(
            point1,
            point2,
            radius,
            movementDirection,
            out RaycastHit hit,
            distance + collisionPadding,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            distance = Mathf.Max(
                hit.distance - collisionPadding,
                0f
            );
        }

        // Move in the same direction that was checked for collisions.
        rb.MovePosition(
            rb.position + movementDirection * distance
        );
    }

    private void GetCapsulePoints(
        out Vector3 point1,
        out Vector3 point2,
        out float radius)
    {
        Transform t = vehicleCollider.transform;

        Vector3 scale = t.lossyScale;

        Vector3 center = t.TransformPoint(vehicleCollider.center);

        radius = vehicleCollider.radius *
            Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));

        float height = Mathf.Max(
            vehicleCollider.height * Mathf.Abs(scale.y),
            radius * 2f
        );

        float halfSegment = height * 0.5f - radius;

        Vector3 axis = t.up;

        point1 = center + axis * halfSegment;
        point2 = center - axis * halfSegment;
    }

    private void SteerVehicle()
    {
        if (Mathf.Abs(inputY) < 0.01f)
            return;

        float direction = inputY > 0f ? 1f : -1f;

        float rotation = inputX
            * turnSpeed
            * direction
            * Time.fixedDeltaTime;

        Quaternion targetRotation =
            rb.rotation * Quaternion.Euler(0f, rotation, 0f);

        rb.MoveRotation(targetRotation);
    }
}
