using UnityEngine;

public class HeroSelector : MonoBehaviour
{
    [Header("Heroes")]
    [SerializeField] private GameObject tracerPrefab;
    [SerializeField] private GameObject cassidyPrefab;

    [Header("Spawn")]
    [SerializeField] private Transform spawnPoint;

    private GameObject currentHero;

    public enum HeroType
    {
        Tracer,
        Cassidy
    }

    private void Start()
    {
        SpawnHero(HeroType.Tracer);
    }

    public void SpawnHero(HeroType heroType)
    {
        if (currentHero != null)
        {
            Destroy(currentHero);
        }

        GameObject heroPrefab = heroType == HeroType.Tracer ? tracerPrefab : cassidyPrefab;

        if (heroPrefab == null)
        {
            Debug.LogError($"Hero prefab for {heroType} not assigned!");
            return;
        }

        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : Vector3.zero;
        Quaternion spawnRot = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;

        currentHero = Instantiate(heroPrefab, spawnPos, spawnRot);

        Debug.Log($"Spawned {heroType}!");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            SpawnHero(HeroType.Tracer);
        }

        if (Input.GetKeyDown(KeyCode.F2))
        {
            SpawnHero(HeroType.Cassidy);
        }
    }
}