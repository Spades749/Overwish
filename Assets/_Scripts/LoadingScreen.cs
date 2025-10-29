using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    public static LoadingScreen Instance { get; private set; }

    [Header("UI Elements")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Image progressBar;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI loadingText;

    [Header("Animation")]
    [SerializeField] private float fadeSpeed = 2f;
    [SerializeField] private float minDisplayTime = 1.5f;

    private bool isLoading = false;
    private float currentProgress = 0f;
    private float targetProgress = 0f;
    private float displayStartTime;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (isLoading)
        {
            currentProgress = Mathf.Lerp(currentProgress, targetProgress, Time.deltaTime * 5f);
            UpdateUI();
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);
        isLoading = true;
        displayStartTime = Time.time;
        currentProgress = 0f;
        targetProgress = 0f;
        StartCoroutine(FadeIn());
        Debug.Log("LoadingScreen: Shown");
    }

    public void Hide()
    {
        StartCoroutine(HideCoroutine());
    }

    private IEnumerator HideCoroutine()
    {
        float elapsedTime = Time.time - displayStartTime;
        if (elapsedTime < minDisplayTime)
        {
            yield return new WaitForSeconds(minDisplayTime - elapsedTime);
        }

        SetProgress(1f);
        yield return new WaitForSeconds(0.3f);

        yield return StartCoroutine(FadeOut());

        isLoading = false;
        gameObject.SetActive(false);
        Debug.Log("LoadingScreen: Hidden");
    }

    public void SetProgress(float progress)
    {
        targetProgress = Mathf.Clamp01(progress);

        if (loadingText != null)
        {
            if (progress < 0.3f)
                loadingText.text = "Initializing...";
            else if (progress < 0.6f)
                loadingText.text = "Loading assets...";
            else if (progress < 0.9f)
                loadingText.text = "Almost there...";
            else
                loadingText.text = "Ready!";
        }
    }

    private void UpdateUI()
    {
        if (progressBar != null)
            progressBar.fillAmount = currentProgress;

        if (progressText != null)
            progressText.text = $"{Mathf.RoundToInt(currentProgress * 100)}%";
    }

    private IEnumerator FadeIn()
    {
        float elapsed = 0f;
        while (elapsed < 1f / fadeSpeed)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed * fadeSpeed);
            yield return null;
        }
        canvasGroup.alpha = 1f;
    }

    private IEnumerator FadeOut()
    {
        float elapsed = 0f;
        while (elapsed < 1f / fadeSpeed)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed * fadeSpeed);
            yield return null;
        }
        canvasGroup.alpha = 0f;
    }
}