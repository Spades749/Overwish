using UnityEngine;

public class TracerBullet : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 150f;
    public float lifetime = 0.5f;

    [Header("Visual")]
    public TrailRenderer trail;
    public Light bulletLight;

    private Vector3 direction;
    private float spawnTime;
    private bool hasHit = false;
    private Vector3 targetPoint;
    private float maxDistance;

    private void Awake()
    {
        if (trail == null)
            trail = GetComponent<TrailRenderer>();

        spawnTime = Time.time;
    }

    public void Initialize(Vector3 startPos, Vector3 endPos)
    {
        transform.position = startPos;
        targetPoint = endPos;
        maxDistance = Vector3.Distance(startPos, endPos);
        direction = (endPos - startPos).normalized;
        transform.forward = direction;

        // Ajuste le lifetime en fonction de la distance
        lifetime = maxDistance / speed;
    }

    private void Update()
    {
        if (hasHit || Time.time - spawnTime > lifetime)
        {
            Destroy(gameObject);
            return;
        }

        // Déplace la balle
        float moveDistance = speed * Time.deltaTime;
        transform.position += direction * moveDistance;

        // Vérifie si on a atteint la cible
        if (Vector3.Distance(transform.position, targetPoint) < 0.1f)
        {
            hasHit = true;
            Destroy(gameObject, 0.1f); // Laisse le temps au trail de finir
        }
    }
}