using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RecallVisualEffect : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Image overlayImage;
    [SerializeField] private Color recallColor = new Color(0.2f, 0.5f, 1f, 0.8f); // Bleu cyan

    [Header("Animation Settings")]
    [SerializeField] private float fadeInDuration = 0.2f;
    [SerializeField] private float holdDuration = 0.1f;
    [SerializeField] private float fadeOutDuration = 0.2f;

    [Header("Distortion")]
    [SerializeField] private float pulseSpeed = 10f;
    [SerializeField] private float pulseAmount = 0.1f;

    private bool isPlaying = false;
    private float currentPulse = 0f;

    private void Awake()
    {
        if (overlayImage == null)
        {
            overlayImage = GetComponent<Image>();
        }

        if (overlayImage != null)
        {
            Color startColor = recallColor;
            startColor.a = 0f;
            overlayImage.color = startColor;
            overlayImage.enabled = false;
        }
    }

    public void PlayRecallEffect()
    {
        if (!isPlaying)
        {
            StartCoroutine(RecallEffectCoroutine());
        }
    }

    private IEnumerator RecallEffectCoroutine()
    {
        isPlaying = true;
        overlayImage.enabled = true;

        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeInDuration;

            Color color = recallColor;
            color.a = Mathf.Lerp(0f, recallColor.a, t);
            overlayImage.color = color;

            currentPulse += Time.deltaTime * pulseSpeed;
            float pulse = Mathf.Sin(currentPulse) * pulseAmount;
            overlayImage.transform.localScale = Vector3.one * (1f + pulse);

            yield return null;
        }

        elapsed = 0f;
        while (elapsed < holdDuration)
        {
            elapsed += Time.deltaTime;

            currentPulse += Time.deltaTime * pulseSpeed;
            float pulse = Mathf.Sin(currentPulse) * pulseAmount;
            overlayImage.transform.localScale = Vector3.one * (1f + pulse);

            yield return null;
        }

        elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeOutDuration;

            Color color = recallColor;
            color.a = Mathf.Lerp(recallColor.a, 0f, t);
            overlayImage.color = color;

            currentPulse += Time.deltaTime * pulseSpeed;
            float pulse = Mathf.Sin(currentPulse) * pulseAmount;
            overlayImage.transform.localScale = Vector3.one * (1f + pulse);

            yield return null;
        }

        overlayImage.transform.localScale = Vector3.one;
        overlayImage.enabled = false;
        currentPulse = 0f;
        isPlaying = false;
    }
}