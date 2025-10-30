using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class HitmarkerManager : MonoBehaviour
{
    public static HitmarkerManager Instance { get; private set; }

    [Header("Hitmarker Settings")]
    [SerializeField] private float hitmarkerDuration = 0.15f;
    [SerializeField] private float hitmarkerSize = 40f;
    [SerializeField] private float hitmarkerThickness = 3f;
    [SerializeField] private float hitmarkerLength = 12f;

    [Header("Colors")]
    [SerializeField] private Color normalHitColor = new Color(1f, 1f, 1f, 0.8f);
    [SerializeField] private Color headshotColor = new Color(1f, 0.2f, 0.2f, 1f);
    [SerializeField] private Color stuckColor = new Color(1f, 0.5f, 0f, 1f);

    [Header("Audio")]
    [SerializeField] private AudioClip normalHitSound;
    [SerializeField] private AudioClip headshotSound;
    [SerializeField] private AudioClip stuckSound;

    [Header("Stuck Notification")]
    [SerializeField] private float stuckNotificationDuration = 1f;
    [SerializeField] private float stuckNotificationFadeTime = 0.3f;

    private Canvas canvas;
    private GameObject hitmarkerContainer;
    private Image[] hitmarkerLines = new Image[4];
    private AudioSource audioSource;
    private Coroutine currentHitmarkerCoroutine;

    private TextMeshProUGUI stuckNotificationText;
    private Coroutine stuckNotificationCoroutine;

    public enum HitType
    {
        Normal,
        Headshot,
        Stuck
    }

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

        SetupHitmarker();
        SetupStuckNotification();
        SetupAudio();
    }

    private void SetupHitmarker()
    {
        canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            gameObject.AddComponent<GraphicRaycaster>();
        }

        hitmarkerContainer = new GameObject("HitmarkerContainer");
        hitmarkerContainer.transform.SetParent(transform, false);

        RectTransform containerRect = hitmarkerContainer.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0.5f, 0.5f);
        containerRect.anchorMax = new Vector2(0.5f, 0.5f);
        containerRect.pivot = new Vector2(0.5f, 0.5f);
        containerRect.anchoredPosition = Vector2.zero;
        containerRect.sizeDelta = new Vector2(hitmarkerSize, hitmarkerSize);

        for (int i = 0; i < 4; i++)
        {
            GameObject line = new GameObject($"HitmarkerLine_{i}");
            line.transform.SetParent(hitmarkerContainer.transform, false);

            Image img = line.AddComponent<Image>();
            img.color = normalHitColor;

            RectTransform lineRect = img.GetComponent<RectTransform>();
            lineRect.pivot = new Vector2(0.5f, 0.5f);
            lineRect.anchorMin = new Vector2(0.5f, 0.5f);
            lineRect.anchorMax = new Vector2(0.5f, 0.5f);

            switch (i)
            {
                case 0:
                    lineRect.sizeDelta = new Vector2(hitmarkerThickness, hitmarkerLength);
                    lineRect.anchoredPosition = new Vector2(hitmarkerSize / 4, hitmarkerSize / 4);
                    lineRect.rotation = Quaternion.Euler(0, 0, 45);
                    break;
                case 1:
                    lineRect.sizeDelta = new Vector2(hitmarkerThickness, hitmarkerLength);
                    lineRect.anchoredPosition = new Vector2(-hitmarkerSize / 4, hitmarkerSize / 4);
                    lineRect.rotation = Quaternion.Euler(0, 0, -45);
                    break;
                case 2:
                    lineRect.sizeDelta = new Vector2(hitmarkerThickness, hitmarkerLength);
                    lineRect.anchoredPosition = new Vector2(-hitmarkerSize / 4, -hitmarkerSize / 4);
                    lineRect.rotation = Quaternion.Euler(0, 0, 45);
                    break;
                case 3:
                    lineRect.sizeDelta = new Vector2(hitmarkerThickness, hitmarkerLength);
                    lineRect.anchoredPosition = new Vector2(hitmarkerSize / 4, -hitmarkerSize / 4);
                    lineRect.rotation = Quaternion.Euler(0, 0, -45);
                    break;
            }

            hitmarkerLines[i] = img;
        }

        hitmarkerContainer.SetActive(false);
    }

    private void SetupStuckNotification()
    {
        GameObject notificationObj = new GameObject("StuckNotification");
        notificationObj.transform.SetParent(transform, false);

        RectTransform notifRect = notificationObj.AddComponent<RectTransform>();
        notifRect.anchorMin = new Vector2(0.5f, 0.5f);
        notifRect.anchorMax = new Vector2(0.5f, 0.5f);
        notifRect.pivot = new Vector2(0.5f, 0.5f);
        notifRect.anchoredPosition = new Vector2(0, 100f);
        notifRect.sizeDelta = new Vector2(400, 80);

        stuckNotificationText = notificationObj.AddComponent<TextMeshProUGUI>();
        stuckNotificationText.text = "STUCK!";
        stuckNotificationText.fontSize = 48;
        stuckNotificationText.fontStyle = FontStyles.Bold;
        stuckNotificationText.alignment = TextAlignmentOptions.Center;
        stuckNotificationText.color = stuckColor;

        CanvasGroup canvasGroup = notificationObj.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;

        notificationObj.SetActive(false);
    }

    private void SetupAudio()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 0.5f;
    }

    public void ShowHitmarker(HitType hitType = HitType.Normal)
    {
        if (currentHitmarkerCoroutine != null)
        {
            StopCoroutine(currentHitmarkerCoroutine);
        }

        currentHitmarkerCoroutine = StartCoroutine(HitmarkerCoroutine(hitType));
        PlayHitSound(hitType);
    }

    public void ShowStuckNotification()
    {
        if (stuckNotificationCoroutine != null)
        {
            StopCoroutine(stuckNotificationCoroutine);
        }

        stuckNotificationCoroutine = StartCoroutine(StuckNotificationCoroutine());

        if (stuckSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(stuckSound);
        }
    }

    private IEnumerator HitmarkerCoroutine(HitType hitType)
    {
        Color color = hitType == HitType.Headshot ? headshotColor : normalHitColor;

        foreach (Image line in hitmarkerLines)
        {
            line.color = color;
        }

        hitmarkerContainer.SetActive(true);
        yield return new WaitForSeconds(hitmarkerDuration);
        hitmarkerContainer.SetActive(false);
    }

    private IEnumerator StuckNotificationCoroutine()
    {
        GameObject notificationObj = stuckNotificationText.gameObject;
        CanvasGroup canvasGroup = notificationObj.GetComponent<CanvasGroup>();

        notificationObj.SetActive(true);

        float elapsed = 0f;
        while (elapsed < stuckNotificationFadeTime)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / stuckNotificationFadeTime);
            yield return null;
        }
        canvasGroup.alpha = 1f;

        yield return new WaitForSeconds(stuckNotificationDuration - stuckNotificationFadeTime * 2f);

        elapsed = 0f;
        while (elapsed < stuckNotificationFadeTime)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / stuckNotificationFadeTime);
            yield return null;
        }
        canvasGroup.alpha = 0f;

        notificationObj.SetActive(false);
    }

    private void PlayHitSound(HitType hitType)
    {
        AudioClip clip = hitType == HitType.Headshot ? headshotSound : normalHitSound;

        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}