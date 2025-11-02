using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public float accelerationRate = 10f;
    public float linearDamping = 0.5f;

    [Header("Jump Settings")]
    public float jumpForce = 8f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private float moveInput;
    private bool jumpPressed;
    private bool isGrounded;

    private PlayerInputActions inputActions;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearDamping = linearDamping;

        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Car.Enable();
        inputActions.Car.Move.performed += ctx => moveInput = ctx.ReadValue<float>();
        inputActions.Car.Move.canceled += ctx => moveInput = 0f;
        inputActions.Car.Jump.performed += ctx => jumpPressed = true;
    }

    private void OnDisable()
    {
        inputActions.Car.Disable();
    }

    private void FixedUpdate()
    {
        // Check if car is grounded
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Apply acceleration only if grounded
        if (isGrounded)
        {
            float targetSpeed = moveInput * moveSpeed;
            float speedDifference = targetSpeed - rb.linearVelocity.x;
            float movementForce = speedDifference * accelerationRate;
            rb.AddForce(Vector2.right * movementForce);
        }

        // Jump
        if (jumpPressed && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpPressed = false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
