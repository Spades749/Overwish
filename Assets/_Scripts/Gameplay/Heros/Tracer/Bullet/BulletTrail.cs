using UnityEngine;

public class BulletTrail : MonoBehaviour
{
    [Header("Trail Settings")]
    [SerializeField] private float trailDuration = 0.08f;
    [SerializeField] private float trailSpeed = 400f;
    [SerializeField] private AnimationCurve widthCurve = AnimationCurve.Linear(0, 1, 1, 0.2f);

    private LineRenderer lineRenderer;
    private Vector3 startPosition;
    private Vector3 endPosition;
    private float currentDistance;
    private float totalDistance;
    private float elapsedTime;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            Debug.LogError("LineRenderer not found on BulletTrail!");
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        SetupLineRenderer();
    }

    private void SetupLineRenderer()
    {
        // Dimensions améliorées
        lineRenderer.startWidth = 0.04f;
        lineRenderer.endWidth = 0.015f;
        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;
        lineRenderer.numCornerVertices = 4;
        lineRenderer.numCapVertices = 4;

        // Material avec ton shader custom ou Sprites/Default
        if (lineRenderer.material == null || lineRenderer.material.name.Contains("Default"))
        {
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        }

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(new Color(0.4f, 0.8f, 1f), 0.0f),
                new GradientColorKey(new Color(0.6f, 0.95f, 1f), 0.3f),
                new GradientColorKey(new Color(0.8f, 1f, 1f), 0.7f),
                new GradientColorKey(new Color(1f, 1f, 1f), 1.0f)
            },

            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1.0f, 0.0f),
                new GradientAlphaKey(0.8f, 0.5f),
                new GradientAlphaKey(0.0f, 1.0f)
            }
        );
        lineRenderer.colorGradient = gradient;

        lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lineRenderer.receiveShadows = false;

        // Ajouter de l'émission si disponible
        if (lineRenderer.material.HasProperty("_EmissionColor"))
        {
            lineRenderer.material.EnableKeyword("_EMISSION");
            lineRenderer.material.SetColor("_EmissionColor", new Color(0.5f, 0.8f, 1f) * 1.5f);
        }
    }

    public void Initialize(Vector3 start, Vector3 end)
    {
        startPosition = start;
        endPosition = end;
        totalDistance = Vector3.Distance(start, end);
        currentDistance = 0f;
        elapsedTime = 0f;

        lineRenderer.SetPosition(0, startPosition);
        lineRenderer.SetPosition(1, startPosition);
    }

    private void Update()
    {
        if (currentDistance < totalDistance)
        {
            // Animation de déplacement rapide
            currentDistance += trailSpeed * Time.deltaTime;
            float t = Mathf.Clamp01(currentDistance / totalDistance);

            Vector3 currentEnd = Vector3.Lerp(startPosition, endPosition, t);
            lineRenderer.SetPosition(1, currentEnd);

            // Réduction progressive de la largeur
            float widthMultiplier = widthCurve.Evaluate(t);
            lineRenderer.startWidth = 0.04f * widthMultiplier;
            lineRenderer.endWidth = 0.015f * widthMultiplier;
        }
        else
        {
            // Fade out
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= trailDuration)
            {
                Destroy(gameObject);
            }
            else
            {
                float fadeT = elapsedTime / trailDuration;

                // Fade de toutes les couleurs du gradient
                Gradient currentGradient = lineRenderer.colorGradient;
                GradientAlphaKey[] alphaKeys = currentGradient.alphaKeys;

                for (int i = 0; i < alphaKeys.Length; i++)
                {
                    alphaKeys[i].alpha *= (1f - fadeT);
                }

                currentGradient.SetKeys(currentGradient.colorKeys, alphaKeys);
                lineRenderer.colorGradient = currentGradient;
            }
        }
    }
}