using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CinemachineCamera virtualCamera;
    [SerializeField] private Transform cameraRoot;
    [SerializeField] private PlayerInput playerInput;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float sprintMultiplier = 1.5f;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -20f;

    [Header("Camera Settings")]
    [SerializeField] private float mouseSensitivity = 1f;
    [SerializeField] private float fieldOfView = 103f;
    [SerializeField] private float minPitch = -89f;
    [SerializeField] private float maxPitch = 89f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.4f;
    [SerializeField] private LayerMask groundMask;

    // Components
    private CharacterController controller;

    // Movement
    private Vector2 moveInput;
    private Vector2 lookInput;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isSprinting;

    // Camera
    private float pitch = 0f;

    // State
    private bool canMove = true;
    private bool canLook = true;

    // Properties
    public Vector3 Velocity => velocity;
    public bool IsGrounded => isGrounded;
    public bool IsSprinting => isSprinting;
    public float CurrentSpeed => moveSpeed * (isSprinting ? sprintMultiplier : 1f);
    public Vector3 MoveDirection { get; private set; }

    #region Initialization

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (playerInput == null)
            playerInput = GetComponent<PlayerInput>();

        ValidateComponents();
    }

    private void Start()
    {
        SetupCamera();
        LockCursor();
    }

    private void ValidateComponents()
    {
        if (controller == null)
            Debug.LogError("CharacterController not found on PlayerController!");

        if (virtualCamera == null)
            Debug.LogError("Virtual Camera not assigned!");

        if (cameraRoot == null)
            Debug.LogError("Camera Root not assigned!");
    }

    private void SetupCamera()
    {
        if (virtualCamera != null)
        {
            virtualCamera.Lens.FieldOfView = fieldOfView;
        }

        if (PlayerPreferences.Instance != null)
        {
            mouseSensitivity = PlayerPreferences.Instance.Data.mouseSensitivity;
        }
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    #endregion

    #region Update Loop

    private void Update()
    {
        CheckGrounded();
        HandleMovement();
        HandleCamera();
        ApplyGravity();
    }

    #endregion

    #region Ground Check

    private void CheckGrounded()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        }
        else
        {
            isGrounded = controller.isGrounded;
        }

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
    }

    #endregion

    #region Movement

    private void HandleMovement()
    {
        if (!canMove)
            return;

        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        MoveDirection = move.normalized;

        float speed = CurrentSpeed;
        controller.Move(move * speed * Time.deltaTime);
    }

    private void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    public void Jump()
    {
        if (isGrounded && canMove)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    #endregion

    #region Camera

    private void HandleCamera()
    {
        if (!canLook)
            return;

        float mouseX = lookInput.x * mouseSensitivity;
        float mouseY = lookInput.y * mouseSensitivity;

        if (PlayerPreferences.Instance != null && PlayerPreferences.Instance.Data.invertY)
        {
            mouseY = -mouseY;
        }

        transform.Rotate(Vector3.up * mouseX);

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        if (cameraRoot != null)
        {
            cameraRoot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    #endregion

    #region Input Callbacks

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Jump();
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        isSprinting = context.performed;
    }

    #endregion

    #region Public Methods

    public void SetMovementEnabled(bool enabled)
    {
        canMove = enabled;
        if (!enabled)
        {
            moveInput = Vector2.zero;
        }
    }

    public void SetLookEnabled(bool enabled)
    {
        canLook = enabled;
    }

    public void SetMoveSpeed(float speed)
    {
        moveSpeed = speed;
    }

    public void ApplyKnockback(Vector3 force)
    {
        velocity += force;
    }

    public void Teleport(Vector3 position)
    {
        controller.enabled = false;
        transform.position = position;
        controller.enabled = true;
    }

    #endregion

    #region Gizmos

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
        }
    }

    #endregion
}