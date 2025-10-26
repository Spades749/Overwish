using UnityEngine;
using System.Collections;

public class UITransitions : MonoBehaviour
{
    [Header("Fade Settings")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeDuration = 0.3f;

    [Header("Scale Settings")]
    [SerializeField] private float scaleInDuration = 0.2f;
    [SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Coroutine currentFadeCoroutine;
    private Coroutine currentScaleCoroutine;

    private void Awake()
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();
    }

    #region Fade

    public void FadeIn(System.Action onComplete = null)
    {
        if (currentFadeCoroutine != null)
            StopCoroutine(currentFadeCoroutine);

        currentFadeCoroutine = StartCoroutine(FadeCoroutine(0f, 1f, fadeDuration, onComplete));
    }

    public void FadeOut(System.Action onComplete = null)
    {
        if (currentFadeCoroutine != null)
            StopCoroutine(currentFadeCoroutine);

        currentFadeCoroutine = StartCoroutine(FadeCoroutine(1f, 0f, fadeDuration, onComplete));
    }

    private IEnumerator FadeCoroutine(float startAlpha, float endAlpha, float duration, System.Action onComplete)
    {
        if (canvasGroup == null)
        {
            Debug.LogWarning("CanvasGroup is null!");
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, t);
            yield return null;
        }

        canvasGroup.alpha = endAlpha;
        onComplete?.Invoke();
    }

    #endregion

    #region Scale

    public void ScaleIn(System.Action onComplete = null)
    {
        if (currentScaleCoroutine != null)
            StopCoroutine(currentScaleCoroutine);

        currentScaleCoroutine = StartCoroutine(ScaleCoroutine(Vector3.zero, Vector3.one, scaleInDuration, onComplete));
    }

    public void ScaleOut(System.Action onComplete = null)
    {
        if (currentScaleCoroutine != null)
            StopCoroutine(currentScaleCoroutine);

        currentScaleCoroutine = StartCoroutine(ScaleCoroutine(Vector3.one, Vector3.zero, scaleInDuration, onComplete));
    }

    private IEnumerator ScaleCoroutine(Vector3 startScale, Vector3 endScale, float duration, System.Action onComplete)
    {
        float elapsed = 0f;
        Transform t = transform;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            float curveValue = scaleCurve.Evaluate(progress);
            t.localScale = Vector3.Lerp(startScale, endScale, curveValue);
            yield return null;
        }

        t.localScale = endScale;
        onComplete?.Invoke();
    }

    #endregion

    #region Utility

    public void SetAlpha(float alpha)
    {
        if (canvasGroup != null)
            canvasGroup.alpha = alpha;
    }

    public void SetInteractable(bool interactable)
    {
        if (canvasGroup != null)
            canvasGroup.interactable = interactable;
    }

    public void SetBlocksRaycasts(bool blocks)
    {
        if (canvasGroup != null)
            canvasGroup.blocksRaycasts = blocks;
    }

    #endregion
}