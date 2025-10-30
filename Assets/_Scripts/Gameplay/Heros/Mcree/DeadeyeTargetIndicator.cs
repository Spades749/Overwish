using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.ParticleSystem;

public class DeadeyeTargetIndicator : MonoBehaviour
{
    [Header("Indicator Settings")]
    [SerializeField] private GameObject indicatorPrefab;
    [SerializeField] private Canvas worldSpaceCanvas;
    [SerializeField] private Color lockingColor = Color.yellow;
    [SerializeField] private Color lockedColor = Color.red;

    [Header("References")]
    [SerializeField] private CassidyDeadeye deadeye;
    [SerializeField] private Camera mainCamera;

    private System.Collections.Generic.Dictionary<Transform, GameObject> activeIndicators =
        new System.Collections.Generic.Dictionary<Transform, GameObject>();

    private void Start()
    {
        if (deadeye == null)
            deadeye = FindObjectOfType<CassidyDeadeye>();

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (worldSpaceCanvas == null)
        {
            GameObject canvasObj = new GameObject("DeadeyeIndicatorCanvas");
            worldSpaceCanvas = canvasObj.AddComponent<Canvas>();
            worldSpaceCanvas.renderMode = RenderMode.WorldSpace;
            canvasObj.AddComponent<CanvasScaler>();
        }
    }

    private void Update()
    {
        if (deadeye == null || !deadeye.IsChanneling)
        {
            ClearIndicators();
            return;
        }

        UpdateIndicators();
    }

    private void UpdateIndicators()
    {
        var targets = deadeye.GetCurrentTargets();

        System.Collections.Generic.HashSet<Transform> currentTargets =
            new System.Collections.Generic.HashSet<Transform>(targets);

        System.Collections.Generic.List<Transform> toRemove =
            new System.Collections.Generic.List<Transform>();

        foreach (var kvp in activeIndicators)
        {
            if (!currentTargets.Contains(kvp.Key))
            {
                toRemove.Add(kvp.Key);
            }
        }

        foreach (var target in toRemove)
        {
            if (activeIndicators.ContainsKey(target))
            {
                Destroy(activeIndicators[target]);
                activeIndicators.Remove(target);
            }
        }

        foreach (var target in targets)
        {
            if (!activeIndicators.ContainsKey(target))
            {
                CreateIndicator(target);
            }
            else
            {
                UpdateIndicatorPosition(target, activeIndicators[target]);
            }
        }
    }

    private void CreateIndicator(Transform target)
    {
        if (indicatorPrefab == null)
            return;

        GameObject indicator = Instantiate(indicatorPrefab, worldSpaceCanvas.transform);
        activeIndicators[target] = indicator;

        UpdateIndicatorPosition(target, indicator);
    }

    private void UpdateIndicatorPosition(Transform target, GameObject indicator)
    {
        if (target == null || indicator == null)
            return;

        Vector3 screenPos = mainCamera.WorldToScreenPoint(target.position + Vector3.up * 2f);
        indicator.transform.position = screenPos;

        Image indicatorImage = indicator.GetComponent<Image>();
        if (indicatorImage != null)
        {
            indicatorImage.color = lockedColor;
        }
    }

    private void ClearIndicators()
    {
        foreach (var indicator in activeIndicators.Values)
        {
            if (indicator != null)
                Destroy(indicator);
        }
        activeIndicators.Clear();
    }

    private void OnDestroy()
    {
        ClearIndicators();
    }
}