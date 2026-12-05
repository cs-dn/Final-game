
using UnityEngine;

public class VehicleInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform vehicle;
    [SerializeField] private Transform seatPosition;
    [SerializeField] private Transform exitPosition;
    [SerializeField] private VehicleController vehicleController;

    [SerializeField] private PlayerControls playerControls;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private TopDownCameraFollow cameraFollow;

    [Header("Settings")]
    [SerializeField] private float enterDistance = 3f;

    private bool isInVehicle;
    private Transform originalParent;

    private void Awake()
    {
        if (playerControls == null)
            playerControls = GetComponent<PlayerControls>();

        if (characterController == null)
            characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (isInVehicle)
            {
                ExitVehicle();
            }
            else
            {
                TryEnterVehicle();
            }
        }
    }

    private void TryEnterVehicle()
    {
        if (vehicle == null || seatPosition == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            vehicle.position
        );

        if (distance > enterDistance)
            return;

        EnterVehicle();
    }

    private void EnterVehicle()
    {
        isInVehicle = true;

        originalParent = transform.parent;

        // Stop normal player movement.
        if (playerControls != null)
            playerControls.enabled = false;

        // Disable CharacterController while attached.
        if (characterController != null)
            characterController.enabled = false;

        // Attach player to vehicle.
        transform.SetParent(vehicle);

        // Move player to seat.
        transform.position = seatPosition.position;
        transform.rotation = seatPosition.rotation;

        // Make camera follow vehicle.
        if (cameraFollow != null)
            cameraFollow.SetTarget(vehicle);

        if (vehicleController != null)
            vehicleController.SetDriving(true);
    }

    private void ExitVehicle()
    {
        isInVehicle = false;

        if (vehicleController != null)
            vehicleController.SetDriving(false);

        // Detach player.
        transform.SetParent(originalParent);

        // Move player to exit position.
        if (exitPosition != null)
        {
            transform.position = exitPosition.position;
            transform.rotation = exitPosition.rotation;
        }
        else
        {
            transform.position = vehicle.position
                + vehicle.right * 2f;
        }

        // Re-enable player movement.
        if (characterController != null)
            characterController.enabled = true;

        if (playerControls != null)
            playerControls.enabled = true;

        // Camera follows player again.
        if (cameraFollow != null)
            cameraFollow.SetTarget(transform);
    }
}
