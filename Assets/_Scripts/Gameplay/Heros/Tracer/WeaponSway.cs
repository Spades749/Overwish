using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponSway : MonoBehaviour
{
    [SerializeField] private float swayAmount = 0.02f;
    [SerializeField] private float smoothAmount = 6f;

    private Vector3 initialPosition;
    private Vector2 lookInput;

    private void Start()
    {
        initialPosition = transform.localPosition;
    }

    private void Update()
    {
        float mouseX = lookInput.x * swayAmount;
        float mouseY = lookInput.y * swayAmount;

        Vector3 targetPosition = new Vector3(-mouseX, -mouseY, 0) + initialPosition;
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            Time.deltaTime * smoothAmount
        );
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }
}