using UnityEngine;

public class WeaponFOVController : MonoBehaviour
{
    [SerializeField] private Camera weaponCamera;
    [SerializeField] private float baseFOV = 60f;
    [SerializeField] private float sprintFOVIncrease = 10f;

    private TracerController tracerController;

    private void Start()
    {
        tracerController = GetComponentInParent<TracerController>();
    }

    private void Update()
    {
        if (weaponCamera == null) return;

        float targetFOV = baseFOV;
        //if (tracerController.IsSprinting) targetFOV += sprintFOVIncrease;

        weaponCamera.fieldOfView = Mathf.Lerp(
            weaponCamera.fieldOfView,
            targetFOV,
            Time.deltaTime * 10f
        );
    }
}