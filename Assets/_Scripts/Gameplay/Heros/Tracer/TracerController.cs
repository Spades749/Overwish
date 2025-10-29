using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class TracerController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionAsset inputActions;

    [Header("Camera")]
    [SerializeField] private Transform cameraRoot;
    [SerializeField] private float mouseSensitivity = 1f;
    [SerializeField] private float minPitch = -89f;
    [SerializeField] private float maxPitch = 89f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -20f;

    [Header("Abilities")]
    [SerializeField] private TracerBlink blink;
    [SerializeField] private TracerRecall recall;
    [SerializeField] private TracerPulseBomb pulseBomb;

    [Header("Weapon")]
    [SerializeField] private TracerPulsePistols weapon;

    // Components
    private CharacterController controller;
    private Vector3 velocity;
    private float pitch = 0f;

    // Input
    private InputActionMap playerMap;
    private bool jumpPressed = false;
    private bool firePressed = false;
    private bool reloadPressed = false;
    private bool ability1Pressed = false;
    private bool ability2Pressed = false;
    private bool ultimatePressed = false;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (blink == null)
            blink = GetComponent<TracerBlink>();
        if (recall == null)
            recall = GetComponent<TracerRecall>();
        if (pulseBomb == null)
            pulseBomb = GetComponent<TracerPulseBomb>();
        if (weapon == null)
            weapon = GetComponentInChildren<TracerPulsePistols>();

        if (inputActions != null)
        {
            playerMap = inputActions.FindActionMap("Player");

            if (playerMap != null)
            {
                SetupInputCallbacks();
            }
            else
            {
                Debug.LogError("Player action map not found in InputActions!");
            }
        }
        else
        {
            Debug.LogError("InputActions not assigned!");
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Tracer initialized!");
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

        var ultimateAction = playerMap.FindAction("Ult");
        if (ultimateAction != null)
        {
            Debug.Log("Ult action FOUND! Setting up callback for Q");
            ultimateAction.performed += ctx =>
            {
                Debug.Log("Ult action PERFORMED! Q was pressed!");
                ultimatePressed = true;
            };
        }
        else
        {
            Debug.LogError("Ult action NOT FOUND in Input Actions!");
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

    #region Movement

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

    #endregion

    #region Camera

    private void HandleCamera()
    {
        if (playerMap == null || cameraRoot == null)
            return;

        var lookAction = playerMap.FindAction("Look");
        if (lookAction != null)
        {
            Vector2 look = lookAction.ReadValue<Vector2>();

            // Les valeurs sont déjà en delta pixels
            float mouseX = look.x * mouseSensitivity;
            float mouseY = look.y * mouseSensitivity;

            transform.Rotate(Vector3.up * mouseX);

            pitch -= mouseY;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            cameraRoot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    #endregion

    #region Actions

    private void HandleActions()
    {
        if (weapon != null)
        {
            if (firePressed)
                weapon.StartFiring();
            else
                weapon.StopFiring();
        }

        if (reloadPressed && weapon != null)
        {
            weapon.StartReload();
            reloadPressed = false;
        }

        if (ability1Pressed && blink != null)
        {
            if (blink.CanUse())
            {
                blink.Use();
            }
            ability1Pressed = false;
        }

        if (ability2Pressed && recall != null)
        {
            if (recall.CanUse())
            {
                recall.Use();
            }
            ability2Pressed = false;
        }

        if (ultimatePressed && pulseBomb != null)
        {
            Debug.Log("Q pressed! ultimatePressed = true");

            bool canUse = pulseBomb.CanUse();
            Debug.Log($"pulseBomb.CanUse() = {canUse}");

            if (canUse)
            {
                Debug.Log("Calling pulseBomb.Use()");
                pulseBomb.Use();
            }
            else
            {
                Debug.LogWarning("Cannot use Pulse Bomb! (CanUse returned false)");
            }

            ultimatePressed = false;
        }
        else if (ultimatePressed)
        {
            Debug.LogError("Q pressed but pulseBomb is NULL!");
            ultimatePressed = false;
        }
    }

    #endregion

    #region Public Methods

    public void SetMoveSpeed(float speed)
    {
        moveSpeed = speed;
    }

    public float GetMoveSpeed()
    {
        return moveSpeed;
    }

    #endregion
}