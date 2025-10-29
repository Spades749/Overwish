using UnityEngine;
using System.Collections.Generic;

public class RecallSystem : MonoBehaviour
{
    [System.Serializable]
    public class TimeSnapshot
    {
        public float timestamp;
        public Vector3 position;
        public Quaternion rotation;
        public int health;
        public int ammo;

        public TimeSnapshot(float time, Vector3 pos, Quaternion rot, int hp, int ammoCount)
        {
            timestamp = time;
            position = pos;
            rotation = rot;
            health = hp;
            ammo = ammoCount;
        }
    }

    [Header("Settings")]
    [SerializeField] private float recordDuration = 3f;
    [SerializeField] private float recordInterval = 0.05f;

    [Header("References")]
    [SerializeField] private TracerController tracerController;
    [SerializeField] private HeroAbilitySystem abilitySystem;
    [SerializeField] private CharacterController characterController;

    private Queue<TimeSnapshot> snapshots = new Queue<TimeSnapshot>();
    private float nextRecordTime = 0f;

    public int SnapshotCount => snapshots.Count;
    public bool HasSnapshots => snapshots.Count > 0;

    private void Awake()
    {
        if (tracerController == null)
            tracerController = GetComponent<TracerController>();

        if (abilitySystem == null)
            abilitySystem = GetComponent<HeroAbilitySystem>();

        if (characterController == null)
            characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        RecordSnapshot();
        CleanOldSnapshots();
    }

    private void RecordSnapshot()
    {
        if (Time.time < nextRecordTime)
            return;

        if (abilitySystem == null || abilitySystem.Weapon == null)
            return;

        TimeSnapshot snapshot = new TimeSnapshot(
            Time.time,
            transform.position,
            transform.rotation,
            abilitySystem.CurrentHealth,
            abilitySystem.Weapon.CurrentAmmo
        );

        snapshots.Enqueue(snapshot);
        nextRecordTime = Time.time + recordInterval;
    }

    private void CleanOldSnapshots()
    {
        float cutoffTime = Time.time - recordDuration;

        while (snapshots.Count > 0 && snapshots.Peek().timestamp < cutoffTime)
        {
            snapshots.Dequeue();
        }
    }

    public TimeSnapshot GetOldestSnapshot()
    {
        if (snapshots.Count == 0)
            return null;

        return snapshots.Peek();
    }

    public void PerformRecall()
    {
        TimeSnapshot snapshot = GetOldestSnapshot();

        if (snapshot == null)
        {
            Debug.LogWarning("No snapshot available for Recall!");
            return;
        }

        // Teleport using CharacterController
        if (characterController != null)
        {
            characterController.enabled = false;
            transform.position = snapshot.position;
            transform.rotation = snapshot.rotation;
            characterController.enabled = true;
        }
        else
        {
            transform.position = snapshot.position;
            transform.rotation = snapshot.rotation;
        }

        // Restore health
        if (abilitySystem != null)
        {
            abilitySystem.SetHealth(snapshot.health);
        }

        // Restore ammo
        if (abilitySystem.Weapon != null)
        {
            abilitySystem.Weapon.SetAmmo(snapshot.ammo);
        }

        Debug.Log($"Recalled to {recordDuration} seconds ago - HP: {snapshot.health}, Ammo: {snapshot.ammo}");

        ClearSnapshots();
    }

    public void ClearSnapshots()
    {
        snapshots.Clear();
    }

    public void SetRecordDuration(float duration)
    {
        recordDuration = duration;
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying || snapshots.Count == 0)
            return;

        Gizmos.color = Color.cyan;

        TimeSnapshot[] snapshotArray = snapshots.ToArray();
        for (int i = 0; i < snapshotArray.Length - 1; i++)
        {
            Gizmos.DrawLine(snapshotArray[i].position, snapshotArray[i + 1].position);
        }

        TimeSnapshot oldest = GetOldestSnapshot();
        if (oldest != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(oldest.position, 0.5f);
        }
    }
}

public static class HeroWeaponExtensions
{
    public static void SetAmmo(this HeroWeapon weapon, int ammo)
    {
        if (weapon != null)
        {
            var field = weapon.GetType().GetField("currentAmmo",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);

            if (field != null)
            {
                field.SetValue(weapon, ammo);

                var ammoChangedEvent = weapon.GetType().GetField("OnAmmoChanged",
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);

                if (ammoChangedEvent != null)
                {
                    var eventDelegate = ammoChangedEvent.GetValue(weapon) as System.Action<int, int>;
                    eventDelegate?.Invoke(ammo, weapon.MaxAmmo);
                }
            }
        }
    }
}