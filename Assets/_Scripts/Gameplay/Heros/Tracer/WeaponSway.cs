using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponSway : MonoBehaviour
{
    [Header("Sway Settings")]
    [SerializeField] private float swayAmount = 0.02f;
    [SerializeField] private float maxSwayAmount = 0.06f;
    [SerializeField] private float smoothAmount = 6f;

    [Header("Rotation Sway")]
    [SerializeField] private float rotationSwayAmount = 4f;

    private Vector3 initialPosition;
    private Quaternion initialRotation;

    private void Start()
    {
        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;
    }

    private void Update()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float moveX = Mathf.Clamp(mouseDelta.x * swayAmount, -maxSwayAmount, maxSwayAmount);
        float moveY = Mathf.Clamp(mouseDelta.y * swayAmount, -maxSwayAmount, maxSwayAmount);

        Vector3 targetPosition = new Vector3(-moveX, -moveY, 0) + initialPosition;
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            Time.deltaTime * smoothAmount
        );

        float rotX = -mouseDelta.y * rotationSwayAmount;
        float rotY = mouseDelta.x * rotationSwayAmount;

        Quaternion targetRotation = initialRotation * Quaternion.Euler(rotX, rotY, 0);
        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            targetRotation,
            Time.deltaTime * smoothAmount
        );
    }
}