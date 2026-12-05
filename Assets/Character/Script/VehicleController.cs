
using UnityEngine;

public class VehicleController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float reverseSpeed = 4f;

    [Header("Steering")]
    [SerializeField] private float turnSpeed = 100f;

    private bool isDriving;

    public void SetDriving(bool driving)
    {
        isDriving = driving;
    }

    private void Update()
    {
        if (!isDriving)
            return;

        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");

        // Forward and reverse movement.
        float speed = inputY >= 0f
            ? moveSpeed
            : reverseSpeed;

        transform.Translate(
            Vector3.forward * inputY * speed * Time.deltaTime,
            Space.Self
        );

        // Steering.
        if (Mathf.Abs(inputY) > 0.01f)
        {
            float direction = inputY > 0f ? 1f : -1f;

            float rotation = inputX
                * turnSpeed
                * direction
                * Time.deltaTime;

            transform.Rotate(0f, rotation, 0f);
        }
    }
}
