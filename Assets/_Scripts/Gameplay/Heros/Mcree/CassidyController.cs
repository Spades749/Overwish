using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class CassidyController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionAsset inputActions;

    [Header("Camera")]
    [SerializeField] private Transform cameraRoot;
    [SerializeField] private float mouseSensitivity = 1f;
    [SerializeField] private float minPitch = -89f;
    [SerializeField] private float maxPitch = 89f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5.5f;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -20f;

    [Header("Abilities")]
    [SerializeField] private CassidyCombatRoll combatRoll;
    [SerializeField] private CassidyMagneticGrenade magneticGrenade;
    [SerializeField] private CassidyDeadeye deadeye;

    [Header("Weapon")]
    [SerializeField] private CassidyPeacekeeper weapon;

    private CharacterController controller;
    private Vector3 velocity;
    private float pitch = 0f;

    private InputActionMap playerMap;
    private bool jumpPressed = false;
    private bool firePressed = false;
    private bool altFirePressed = false;
    private bool reloadPressed = false;
    private bool ability1Pressed = false;
    private bool ability2Pressed = false;
    private bool ultimatePressed = false;
    private bool ultimateCancelPressed = false;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (combatRoll == null)
            combatRoll = GetComponent<CassidyCombatRoll>();
        if (magneticGrenade == null)
            magneticGrenade = GetComponent<CassidyMagneticGrenade>();
        if (deadeye == null)
            deadeye = GetComponent<CassidyDeadeye>();
        if (weapon == null)
            weapon = GetComponentInChildren<CassidyPeacekeeper>();

        if (inputActions != null)
        {
            playerMap = inputActions.FindActionMap("Player");

            if (playerMap != null)
            {
                SetupInputCallbacks();
            }
            else
            {
                Debug.LogError("Player action map not found!");
            }
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Cassidy initialized!");
    }

    private void SetupInputCallbacks()
    {
        var jumpAction = playerMap.FindAction("Jump");
        if (jumpAction != null)
        {
            jumpAction.performed += ctx => jumpPressed = true;
            jumpAction.canceled += ctx => jumpPressed = false;
        }

        var fireAction = playerMap.FindAction("Fire");
        if (fireAction != null)
        {
            fireAction.performed += ctx => firePressed = true;
            fireAction.canceled += ctx => firePressed = false;
        }

        var altFireAction = playerMap.FindAction("AltFire");
        if (altFireAction != null)
        {
            altFireAction.performed += ctx => altFirePressed = true;
        }

        var reloadAction = playerMap.FindAction("Reload");
        if (reloadAction != null)
        {
            reloadAction.performed += ctx => reloadPressed = true;
        }

        var ability1Action = playerMap.FindAction("Ability1");
        if (ability1Action != null)
        {
            ability1Action.performed += ctx => ability1Pressed = true;
        }

        var ability2Action = playerMap.FindAction("Ability2");
        if (ability2Action != null)
        {
            ability2Action.performed += ctx => ability2Pressed = true;
        }

        var ultAction = playerMap.FindAction("Ult");
        if (ultAction != null)
        {
            ultAction.performed += ctx => ultimatePressed = true;
        }
    }

    private void OnEnable()
    {
        if (inputActions != null)
            inputActions.Enable();
    }

    private void OnDisable()
    {
        if (inputActions != null)
            inputActions.Disable();
    }

    private void Update()
    {
        HandleMovement();
        HandleCamera();
        HandleActions();
        HandleCursorToggle();
    }

    private void HandleCursorToggle()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Cursor.lockState == CursorLockMode.None &&
            Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void HandleMovement()
    {
        bool isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (playerMap != null)
        {
            var moveAction = playerMap.FindAction("Move");
            if (moveAction != null)
            {
                Vector2 input = moveAction.ReadValue<Vector2>();
                Vector3 move = transform.right * input.x + transform.forward * input.y;
                controller.Move(move * moveSpeed * Time.deltaTime);
            }
        }

        if (jumpPressed && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpPressed = false;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleCamera()
    {
        if (playerMap == null || cameraRoot == null)
            return;

        var lookAction = playerMap.FindAction("Look");
        if (lookAction != null)
        {
            Vector2 look = lookAction.ReadValue<Vector2>();

            float mouseX = look.x * mouseSensitivity;
            float mouseY = look.y * mouseSensitivity;

            transform.Rotate(Vector3.up * mouseX);

            pitch -= mouseY;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            cameraRoot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    private void HandleActions()
    {
        if (deadeye != null && deadeye.IsChanneling)
        {
            if (firePressed)
            {
                deadeye.Use();
                firePressed = false;
            }

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                deadeye.CancelDeadeye();
            }

            return;
        }

        if (weapon != null)
        {
            if (firePressed)
                weapon.StartFiring();
            else
                weapon.StopFiring();

            if (altFirePressed)
            {
                weapon.FanTheHammer();
                altFirePressed = false;
            }
        }

        if (reloadPressed && weapon != null)
        {
            weapon.StartReload();
            reloadPressed = false;
        }

        if (ability1Pressed && combatRoll != null)
        {
            if (combatRoll.CanUse())
            {
                combatRoll.Use();
            }
            ability1Pressed = false;
        }

        if (ability2Pressed && magneticGrenade != null)
        {
            if (magneticGrenade.CanUse())
            {
                magneticGrenade.Use();
            }
            ability2Pressed = false;
        }

        if (ultimatePressed && deadeye != null)
        {
            if (deadeye.CanUse())
            {
                deadeye.Use();
            }
            ultimatePressed = false;
        }
    }

    public void SetMoveSpeed(float speed)
    {
        moveSpeed = speed;
    }

    public float GetMoveSpeed()
    {
        return moveSpeed;
    }
}