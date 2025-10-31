using UnityEngine;
using System.Collections;

public class CassidyCombatRoll : HeroAbility
{
    [Header("Roll Settings")]
    [SerializeField] private float rollDistance = 6f;
    [SerializeField] private float rollDuration = 0.4f;
    [SerializeField] private AnimationCurve rollCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("References")]
    [SerializeField] private CassidyPeacekeeper weapon;
    [SerializeField] private CharacterController characterController;

    [Header("Effects")]
    [SerializeField] private ParticleSystem rollEffect;
    [SerializeField] private TrailRenderer rollTrail;
    [SerializeField] private AudioClip rollSound;

    private bool isRolling = false;
    private Vector3 rollDirection;

    public float CooldownProgress => IsOnCooldown ? (1f - CooldownPercent) : 1f;

    private void Awake()
    {
        abilityName = "Combat Roll";
        cooldown = 6f;

        if (weapon == null)
            weapon = GetComponentInChildren<CassidyPeacekeeper>();

        if (characterController == null)
            characterController = GetComponent<CharacterController>();
    }

    public override bool CanUse()
    {
        return base.CanUse() && !isRolling;
    }

    protected override void ExecuteAbility()
    {
        rollDirection = CalculateRollDirection();

        if (rollDirection.magnitude < 0.1f)
        {
            rollDirection = transform.forward;
        }

        StartCoroutine(PerformRoll());
    }

    private Vector3 CalculateRollDirection()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null)
            return transform.forward;

        CassidyController controller = GetComponent<CassidyController>();
        Vector2 moveInput = Vector2.zero;

        if (controller != null)
        {
            var playerMapField = controller.GetType().GetField("playerMap",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            if (playerMapField != null)
            {
                var playerMap = playerMapField.GetValue(controller) as UnityEngine.InputSystem.InputActionMap;
                if (playerMap != null)
                {
                    var moveAction = playerMap.FindAction("Move");
                    if (moveAction != null)
                    {
                        moveInput = moveAction.ReadValue<Vector2>();
                    }
                }
            }
        }

        if (moveInput.magnitude > 0.1f)
        {
            Vector3 forward = mainCam.transform.forward;
            Vector3 right = mainCam.transform.right;

            forward.y = 0;
            right.y = 0;
            forward.Normalize();
            right.Normalize();

            Vector3 direction = (forward * moveInput.y + right * moveInput.x).normalized;
            return direction;
        }

        Vector3 cameraForward = mainCam.transform.forward;
        cameraForward.y = 0;
        return cameraForward.normalized;
    }

    private IEnumerator PerformRoll()
    {
        isRolling = true;
        isActive = true;

        if (rollEffect != null)
            rollEffect.Play();

        if (rollTrail != null)
            rollTrail.emitting = true;

        if (rollSound != null && AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(rollSound);

        Vector3 startPosition = transform.position;
        Vector3 targetPosition = CalculateRollTarget(startPosition, rollDirection);

        float elapsed = 0f;

        while (elapsed < rollDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / rollDuration;
            float curveValue = rollCurve.Evaluate(t);

            Vector3 newPosition = Vector3.Lerp(startPosition, targetPosition, curveValue);

            if (characterController != null)
            {
                Vector3 movement = newPosition - transform.position;
                characterController.Move(movement);
            }
            else
            {
                transform.position = newPosition;
            }

            yield return null;
        }

        if (characterController != null)
        {
            characterController.Move(targetPosition - transform.position);
        }
        else
        {
            transform.position = targetPosition;
        }

        if (weapon != null)
        {
            weapon.InstantReload();
            Debug.Log("Combat Roll - Weapon reloaded!");
        }

        if (rollTrail != null)
            rollTrail.emitting = false;

        isRolling = false;
        isActive = false;

        Debug.Log("Combat Roll complete!");
    }

    private Vector3 CalculateRollTarget(Vector3 start, Vector3 direction)
    {
        Vector3 target = start + direction * rollDistance;

        RaycastHit hit;
        if (Physics.SphereCast(start + Vector3.up * 0.5f, 0.4f, direction, out hit, rollDistance))
        {
            target = start + direction * (hit.distance - 0.5f);
        }

        return target;
    }
}