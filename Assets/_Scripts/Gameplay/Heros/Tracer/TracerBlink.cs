using UnityEngine;
using System.Collections;

public class TracerBlink : HeroAbility
{
    [Header("Blink Settings")]
    [SerializeField] private int maxCharges = 3;
    [SerializeField] private float blinkDistance = 7.5f;
    [SerializeField] private float blinkDuration = 0.15f;
    [SerializeField] private float chargeRecoveryTime = 3f;

    [Header("References")]
    [SerializeField] private LayerMask collisionMask = -1;

    [Header("Effects")]
    [SerializeField] private ParticleSystem blinkStartEffect;
    [SerializeField] private ParticleSystem blinkEndEffect;
    [SerializeField] private TrailRenderer blinkTrail;
    [SerializeField] private AudioClip blinkSound;

    private int currentCharges;
    private float currentRecoveryCooldown = 0f;
    private bool isBlinking = false;
    private CharacterController characterController;

    public int CurrentCharges => currentCharges;
    public int MaxCharges => maxCharges;
    public float ChargeProgress => currentCharges >= maxCharges ? 1f : (currentRecoveryCooldown > 0 ? (chargeRecoveryTime - currentRecoveryCooldown) / chargeRecoveryTime : 1f);

    private void Awake()
    {
        abilityName = "Blink";
        cooldown = 0f;

        currentCharges = maxCharges;
        currentRecoveryCooldown = 0f;
        characterController = GetComponent<CharacterController>();
    }

    protected override void Update()
    {
        base.Update();
        UpdateChargeRecovery();
    }

    private void UpdateChargeRecovery()
    {
        if (currentCharges < maxCharges)
        {
            currentRecoveryCooldown -= Time.deltaTime;

            if (currentRecoveryCooldown <= 0f)
            {
                currentCharges++;
                Debug.Log($"Blink recharged! Charges: {currentCharges}/{maxCharges}");

                if (currentCharges < maxCharges)
                {
                    currentRecoveryCooldown = chargeRecoveryTime;
                }
                else
                {
                    currentRecoveryCooldown = 0f;
                }
            }
        }
    }

    public override bool CanUse()
    {
        return currentCharges > 0 && !isBlinking;
    }

    protected override void ExecuteAbility()
    {
        if (blinkTrail != null)
            blinkTrail.emitting = true;

        Vector3 blinkDirection = CalculateBlinkDirection();
        if (blinkDirection.magnitude < 0.1f)
            return;

        StartCoroutine(PerformBlink(blinkDirection));
        StartCoroutine(DisableTrail());
    }

    private Vector3 CalculateBlinkDirection()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null)
            return transform.forward;

        TracerController controller = GetComponent<TracerController>();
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

    private IEnumerator PerformBlink(Vector3 direction)
    {
        isBlinking = true;
        isActive = true;

        Vector3 startPosition = transform.position;
        UseCharge();

        if (blinkStartEffect != null)
            blinkStartEffect.Play();

        if (blinkSound != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(blinkSound);
        }

        Vector3 targetPosition = CalculateBlinkTarget(startPosition, direction);

        if (characterController != null)
        {
            characterController.enabled = false;
            transform.position = targetPosition;
            characterController.enabled = true;
        }
        else
        {
            transform.position = targetPosition;
        }

        if (blinkTrail != null)
        {
            blinkTrail.enabled = true;
            yield return new WaitForSeconds(blinkDuration);
            blinkTrail.enabled = false;
        }
        else
        {
            yield return new WaitForSeconds(blinkDuration);
        }

        if (blinkEndEffect != null)
            blinkEndEffect.Play();

        isBlinking = false;
        isActive = false;
    }

    private IEnumerator DisableTrail()
    {
        yield return new WaitForSeconds(0.3f);
        if (blinkTrail != null)
            blinkTrail.emitting = false;
    }

    private Vector3 CalculateBlinkTarget(Vector3 start, Vector3 direction)
    {
        Vector3 target = start + direction * blinkDistance;

        RaycastHit hit;
        if (Physics.SphereCast(start, 0.5f, direction, out hit, blinkDistance, collisionMask))
        {
            target = start + direction * (hit.distance - 0.6f);
        }

        return target;
    }

    private void UseCharge()
    {
        if (currentCharges > 0)
        {
            currentCharges--;

            if (currentCharges == maxCharges - 1)
            {
                currentRecoveryCooldown = chargeRecoveryTime;
                Debug.Log($"Blink used! Charges: {currentCharges}/{maxCharges} - Starting {chargeRecoveryTime}s cooldown");
            }
            else
            {
                Debug.Log($"Blink used! Charges: {currentCharges}/{maxCharges}");
            }
        }
    }
}