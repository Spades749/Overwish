using System.Collections.Generic;
using UnityEngine;

public class BulletTrailPool : MonoBehaviour
{
    [Header("Pool Settings")]
    [SerializeField] private GameObject bulletTrailPrefab;
    [SerializeField] private int poolSize = 20;
    [SerializeField] private bool expandPool = true;

    private Queue<GameObject> pool = new Queue<GameObject>();
    private HashSet<GameObject> activeTrails = new HashSet<GameObject>();

    private static BulletTrailPool instance;
    public static BulletTrailPool Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<BulletTrailPool>();
                if (instance == null)
                {
                    GameObject poolObject = new GameObject("BulletTrailPool");
                    instance = poolObject.AddComponent<BulletTrailPool>();
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        InitializePool();
    }

    private void InitializePool()
    {
        if (bulletTrailPrefab == null)
        {
            Debug.LogError("BulletTrailPool: bulletTrailPrefab is not assigned!");
            return;
        }

        for (int i = 0; i < poolSize; i++)
        {
            CreateNewTrailObject();
        }
    }

    private GameObject CreateNewTrailObject()
    {
        GameObject trail = Instantiate(bulletTrailPrefab, transform);
        trail.SetActive(false);
        pool.Enqueue(trail);
        return trail;
    }

    public GameObject GetTrail()
    {
        GameObject trail;

        if (pool.Count > 0)
        {
            trail = pool.Dequeue();
        }
        else if (expandPool)
        {
            trail = CreateNewTrailObject();
            pool.Dequeue();
        }
        else
        {
            Debug.LogWarning("BulletTrailPool: Pool exhausted and expandPool is false!");
            return null;
        }

        trail.SetActive(true);
        activeTrails.Add(trail);
        return trail;
    }

    public void ReturnTrail(GameObject trail)
    {
        if (trail == null)
            return;

        if (activeTrails.Contains(trail))
        {
            activeTrails.Remove(trail);
            trail.SetActive(false);
            pool.Enqueue(trail);
        }
    }

    public void SetPrefab(GameObject prefab)
    {
        bulletTrailPrefab = prefab;
        if (pool.Count == 0)
        {
            InitializePool();
        }
    }
}