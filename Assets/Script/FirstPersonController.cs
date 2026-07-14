using UnityEngine;

public class FirstPersonController : MonoBehaviour
{
    [Header("Movement Speeds")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;

    [Header("Jump Parameters")]
    [SerializeField] private float gravityMultiplier = 1f;

    [Header("References")]
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Camera mainCamera;

    [Header("Mobile Joystick")]
    [SerializeField] private FixedJoystick joystick;

    private Vector3 currentMovement;

    private void Update()
    {
        HandleMovement();
    }

    private Vector3 CalculateWorldDirection()
    {
        if (joystick == null)
            return Vector3.zero;

        Vector3 inputDirection = new Vector3(
            joystick.Horizontal,
            0f,
            joystick.Vertical
        );

        return transform.TransformDirection(inputDirection).normalized;
    }

    private void HandleJumping()
    {
        if (characterController.isGrounded)
        {
            currentMovement.y = -0.5f;
        }
        else
        {
            currentMovement.y +=
                Physics.gravity.y *
                gravityMultiplier *
                Time.deltaTime;
        }
    }

    private void HandleMovement()
    {
        Vector3 worldDirection = CalculateWorldDirection();
        float currentSpeed = RunToggle.isRunning ? runSpeed : walkSpeed;

        currentMovement.x = worldDirection.x * currentSpeed;
        currentMovement.z = worldDirection.z * currentSpeed;

        HandleJumping();

        characterController.Move(
            currentMovement * Time.deltaTime
        );
    }
}