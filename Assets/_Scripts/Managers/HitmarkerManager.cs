using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HitmarkerManager : MonoBehaviour
{
    public static HitmarkerManager Instance { get; private set; }

    [Header("Hitmarker Visual")]
    [SerializeField] private Image hitmarkerImage;
    [SerializeField] private float hitmarkerDuration = 0.15f;
    [SerializeField] private Color normalHitColor = Color.white;
    [SerializeField] private Color criticalHitColor = Color.red;
    [SerializeField] private Color headshotColor = Color.yellow;

    [Header("Hitmarker Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip normalHitSound;
    [SerializeField] private AudioClip criticalHitSound;
    [SerializeField] private AudioClip headshotSound;
    [SerializeField] private AudioClip stuckSound;

    [Header("Stuck Notification")]
    [SerializeField] private GameObject stuckNotificationPrefab;
    [SerializeField] private Transform notificationParent;
    [SerializeField] private float stuckNotificationDuration = 1.5f;

    private Coroutine currentHitmarkerCoroutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }

        if (hitmarkerImage != null)
        {
            hitmarkerImage.enabled = false;
        }
    }

    public void ShowHitmarker(HitType hitType = HitType.Normal)
    {
        if (hitmarkerImage == null)
            return;

        if (currentHitmarkerCoroutine != null)
        {
            StopCoroutine(currentHitmarkerCoroutine);
        }

        currentHitmarkerCoroutine = StartCoroutine(HitmarkerCoroutine(hitType));
        PlayHitSound(hitType);
    }

    private IEnumerator HitmarkerCoroutine(HitType hitType)
    {
        hitmarkerImage.enabled = true;

        switch (hitType)
        {
            case HitType.Normal:
                hitmarkerImage.color = normalHitColor;
                break;
            case HitType.Critical:
                hitmarkerImage.color = criticalHitColor;
                break;
            case HitType.Headshot:
                hitmarkerImage.color = headshotColor;
                break;
        }

        yield return new WaitForSeconds(hitmarkerDuration);

        hitmarkerImage.enabled = false;
    }

    private void PlayHitSound(HitType hitType)
    {
        if (audioSource == null)
            return;

        AudioClip clip = null;

        switch (hitType)
        {
            case HitType.Normal:
                clip = normalHitSound;
                break;
            case HitType.Critical:
                clip = criticalHitSound;
                break;
            case HitType.Headshot:
                clip = headshotSound;
                break;
        }

        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void ShowStuckNotification()
    {
        if (stuckSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(stuckSound);
        }

        if (stuckNotificationPrefab != null && notificationParent != null)
        {
            GameObject notification = Instantiate(stuckNotificationPrefab, notificationParent);
            Destroy(notification, stuckNotificationDuration);
        }

        Debug.Log("<color=orange>STUCK!</color>");
    }

    public enum HitType
    {
        Normal,
        Critical,
        Headshot
    }
}