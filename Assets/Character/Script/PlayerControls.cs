using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerControls : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float turnSpeed = 12f;

    [Header("Jump")]
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float jumpHeight = 1.5f;

    [Header("Dive")]
    [SerializeField] private float diveSpeed = 18f;
    [SerializeField] private float diveDuration = 0.65f;
    [SerializeField] private float diveTiltAngle = 80f;
    [SerializeField] private float diveTiltSpeed = 12f;

    private CharacterController controller;
    private float verticalSpeed;
    private float currentSpeed;
    private Vector3 smoothedMoveDirection;
    private Vector3 diveDirection;
    private float diveTimer;
    private bool hasDived;
    private float currentDiveTilt;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        if (cameraTransform == null)
        {
            Debug.LogError("PlayerControls: Assign the camera Transform in the Inspector.", this);
            return;
        }

        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");

        Vector3 input = Vector3.ClampMagnitude(
            new Vector3(inputX, 0f, inputY),
            1f
        );

        Vector3 cameraForward = Vector3.ProjectOnPlane(
            cameraTransform.forward,
            Vector3.up
        ).normalized;

        Vector3 cameraRight = Vector3.ProjectOnPlane(
            cameraTransform.right,
            Vector3.up
        ).normalized;

        Vector3 targetMoveDirection =
            cameraForward * input.z + cameraRight * input.x;

        smoothedMoveDirection = Vector3.MoveTowards(
            smoothedMoveDirection,
            targetMoveDirection,
            acceleration * Time.deltaTime
        );

        bool grounded = controller.isGrounded;

        if (grounded)
        {
            hasDived = false;

            if (verticalSpeed < 0f)
                verticalSpeed = -2f;
        }

        if (Input.GetButtonDown("Jump"))
        {
            if (grounded)
            {
                verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);

                if (animator != null)
                    animator.SetTrigger("Jump");
            }
            else if (!hasDived)
            {
                StartDive(cameraForward);
            }
        }

        if (smoothedMoveDirection.sqrMagnitude > 0.01f && !IsDiving())
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(smoothedMoveDirection, Vector3.up);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );
        }

        verticalSpeed += gravity * Time.deltaTime;

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float targetSpeed = isRunning ? runSpeed : moveSpeed;

        if (input.magnitude == 0f)
            targetSpeed = 0f;

        if (isRunning)
        {
            currentSpeed = targetSpeed;
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(
                currentSpeed,
                targetSpeed,
                acceleration * Time.deltaTime
            );
        }

        Vector3 horizontalVelocity;

        if (IsDiving())
        {
            diveTimer -= Time.deltaTime;
            horizontalVelocity = diveDirection * diveSpeed;

            if (diveTimer <= 0f)
                diveTimer = 0f;
        }
        else
        {
            horizontalVelocity = smoothedMoveDirection * currentSpeed;
        }

        Vector3 velocity = horizontalVelocity;
        velocity.y = verticalSpeed;

        controller.Move(velocity * Time.deltaTime);

        UpdateDiveTilt();

        if (animator != null)
        {
            float animationSpeed = runSpeed > 0f
                ? currentSpeed / runSpeed
                : 0f;

            animator.SetFloat("Speed", animationSpeed, 0.1f, Time.deltaTime);
            
        }
    }

    private void StartDive(Vector3 cameraForward)
    {
        hasDived = true;
        diveTimer = diveDuration;

        Vector3 direction = smoothedMoveDirection;

        if (direction.sqrMagnitude < 0.01f)
            direction = cameraForward;

        diveDirection = direction.normalized;
        verticalSpeed = 0f;
/*
        if (animator != null)
            animator.SetTrigger("Dive"); */
    }

    private void UpdateDiveTilt()
    {
        float targetTilt = IsDiving() ? diveTiltAngle : 0f;

        currentDiveTilt = Mathf.MoveTowards(
            currentDiveTilt,
            targetTilt,
            diveTiltSpeed * 90f * Time.deltaTime
        );

        // Tilt around the player's local X axis while preserving its facing direction.
        transform.rotation *= Quaternion.Euler(
            currentDiveTilt - transform.localEulerAngles.x,
            0f,
            0f
        );
    }

    private bool IsDiving()
    {
        return hasDived && diveTimer > 0f;
    }
}