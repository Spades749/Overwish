using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class LoadingScreenManager : MonoBehaviour
{
    private static LoadingScreenManager instance;
    public static LoadingScreenManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("LoadingScreenManager");
                instance = go.AddComponent<LoadingScreenManager>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

    [Header("UI References")]
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private Slider progressBar;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI loadingTipText;

    [Header("Loading Tips")]
    [SerializeField]
    private string[] loadingTips = new string[]
    {
        "Astuce : Utilisez le cover pour vous proteger des tirs ennemis",
        "Astuce : Rechargez votre arme pendant les moments calmes",
        "Astuce : Visez la tete pour infliger plus de degats",
        "Astuce : Explorez la map pour trouver des munitions",
        "Astuce : Changez d'arme selon la situation"
    };

    [Header("Settings")]
    [SerializeField] private float minimumLoadingTime = 1f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            if (loadingScreen != null)
                loadingScreen.SetActive(false);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    public void LoadSceneWithProgress(string sceneName, LoadSceneMode mode = LoadSceneMode.Single)
    {
        StartCoroutine(LoadSceneAsync(sceneName, mode));
    }

    public void LoadScenesWithProgress(string[] sceneNames, LoadSceneMode[] modes)
    {
        StartCoroutine(LoadMultipleScenesAsync(sceneNames, modes));
    }

    private IEnumerator LoadSceneAsync(string sceneName, LoadSceneMode mode)
    {
        ShowLoadingScreen();

        float startTime = Time.realtimeSinceStartup;

        AsyncOperation operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName, mode);
        operation.allowSceneActivation = false;

        DisplayRandomTip();

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            UpdateProgress(progress);

            if (operation.progress >= 0.9f)
            {
                float elapsedTime = Time.realtimeSinceStartup - startTime;
                if (elapsedTime >= minimumLoadingTime)
                {
                    operation.allowSceneActivation = true;
                }
            }

            yield return null;
        }

        HideLoadingScreen();
    }

    private IEnumerator LoadMultipleScenesAsync(string[] sceneNames, LoadSceneMode[] modes)
    {
        if (sceneNames.Length != modes.Length)
        {
            Debug.LogError("Scene names and modes arrays must have the same length!");
            yield break;
        }

        ShowLoadingScreen();
        DisplayRandomTip();

        float startTime = Time.realtimeSinceStartup;
        float totalProgress = 0f;

        for (int i = 0; i < sceneNames.Length; i++)
        {
            AsyncOperation operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneNames[i], modes[i]);
            operation.allowSceneActivation = false;

            while (!operation.isDone)
            {
                float sceneProgress = Mathf.Clamp01(operation.progress / 0.9f);
                totalProgress = (i + sceneProgress) / sceneNames.Length;
                UpdateProgress(totalProgress);

                if (operation.progress >= 0.9f)
                {
                    float elapsedTime = Time.realtimeSinceStartup - startTime;
                    if (elapsedTime >= minimumLoadingTime)
                    {
                        operation.allowSceneActivation = true;
                    }
                }

                yield return null;
            }
        }

        HideLoadingScreen();
    }

    private void ShowLoadingScreen()
    {
        if (loadingScreen != null)
        {
            loadingScreen.SetActive(true);
            UpdateProgress(0f);
        }
    }

    private void HideLoadingScreen()
    {
        if (loadingScreen != null)
        {
            UpdateProgress(1f);
            loadingScreen.SetActive(false);
        }
    }

    private void UpdateProgress(float progress)
    {
        if (progressBar != null)
            progressBar.value = progress;

        if (progressText != null)
            progressText.text = Mathf.RoundToInt(progress * 100) + "%";
    }

    private void DisplayRandomTip()
    {
        if (loadingTipText != null && loadingTips.Length > 0)
        {
            int randomIndex = Random.Range(0, loadingTips.Length);
            loadingTipText.text = loadingTips[randomIndex];
        }
    }
}