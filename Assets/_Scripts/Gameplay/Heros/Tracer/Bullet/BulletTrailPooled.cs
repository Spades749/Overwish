using UnityEngine;

public class BulletTrailPooled : MonoBehaviour
{
    [Header("Trail Settings")]
    [SerializeField] private float trailDuration = 0.1f;
    [SerializeField] private float trailSpeed = 200f;
    [SerializeField] private AnimationCurve widthCurve = AnimationCurve.Linear(0, 1, 1, 0);
    [SerializeField] private bool usePooling = true;

    private LineRenderer lineRenderer;
    private Vector3 startPosition;
    private Vector3 endPosition;
    private float currentDistance;
    private float totalDistance;
    private float elapsedTime;
    private bool isActive;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        SetupLineRenderer();
    }

    private void SetupLineRenderer()
    {
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.02f;
        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;
        lineRenderer.numCornerVertices = 2;
        lineRenderer.numCapVertices = 2;

        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(new Color(0.3f, 0.6f, 1f), 0.0f),
                new GradientColorKey(new Color(0.5f, 0.8f, 1f), 0.5f),
                new GradientColorKey(new Color(0.7f, 0.9f, 1f), 1.0f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1.0f, 0.0f),
                new GradientAlphaKey(0.5f, 0.5f),
                new GradientAlphaKey(0.0f, 1.0f)
            }
        );
        lineRenderer.colorGradient = gradient;

        lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lineRenderer.receiveShadows = false;
    }

    public void Initialize(Vector3 start, Vector3 end)
    {
        startPosition = start;
        endPosition = end;
        totalDistance = Vector3.Distance(start, end);
        currentDistance = 0f;
        elapsedTime = 0f;
        isActive = true;

        lineRenderer.SetPosition(0, startPosition);
        lineRenderer.SetPosition(1, startPosition);

        Color startColor = lineRenderer.startColor;
        Color endColor = lineRenderer.endColor;
        startColor.a = 1f;
        endColor.a = 1f;
        lineRenderer.startColor = startColor;
        lineRenderer.endColor = endColor;
    }

    private void Update()
    {
        if (!isActive)
            return;

        if (currentDistance < totalDistance)
        {
            currentDistance += trailSpeed * Time.deltaTime;
            float t = Mathf.Clamp01(currentDistance / totalDistance);

            Vector3 currentEnd = Vector3.Lerp(startPosition, endPosition, t);
            lineRenderer.SetPosition(1, currentEnd);

            float widthMultiplier = widthCurve.Evaluate(t);
            lineRenderer.startWidth = 0.05f * widthMultiplier;
            lineRenderer.endWidth = 0.02f * widthMultiplier;
        }
        else
        {
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= trailDuration)
            {
                DeactivateTrail();
            }
            else
            {
                float fadeT = elapsedTime / trailDuration;
                Color startColor = lineRenderer.startColor;
                Color endColor = lineRenderer.endColor;

                startColor.a = 1f - fadeT;
                endColor.a = 1f - fadeT;

                lineRenderer.startColor = startColor;
                lineRenderer.endColor = endColor;
            }
        }
    }

    private void DeactivateTrail()
    {
        isActive = false;

        if (usePooling && BulletTrailPool.Instance != null)
        {
            BulletTrailPool.Instance.ReturnTrail(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDisable()
    {
        isActive = false;
    }
}