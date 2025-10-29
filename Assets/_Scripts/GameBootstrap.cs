using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameBootstrap : MonoBehaviour
{
    [Header("Scene Configuration")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private bool autoLoadMainMenu = true;

    [Header("Game Settings")]
    [SerializeField] private int targetFrameRate = 60;
    [SerializeField] private bool vSyncEnabled = true;

    [Header("Prefabs")]
    [SerializeField] private GameObject gameManagerPrefab;
    [SerializeField] private GameObject loadingScreenPrefab;

    private bool isInitialized = false;

    private void Awake()
    {
        InitializeGameSettings();
        InitializeLoadingScreen();
        InitializeManagers();
    }

    private void Start()
    {
        if (autoLoadMainMenu)
        {
            StartCoroutine(LoadMainMenuWithLoading());
        }
    }

    private void InitializeGameSettings()
    {
        Application.targetFrameRate = targetFrameRate;
        QualitySettings.vSyncCount = vSyncEnabled ? 1 : 0;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Debug.Log("GameBootstrap: Settings initialized");
    }

    private void InitializeLoadingScreen()
    {
        if (LoadingScreen.Instance == null && loadingScreenPrefab != null)
        {
            Instantiate(loadingScreenPrefab);
            Debug.Log("GameBootstrap: LoadingScreen instantiated");
        }
    }

    private void InitializeManagers()
    {
        if (PlayerPreferences.Instance == null)
        {
            Debug.LogError("GameBootstrap: PlayerPreferences failed!");
        }
        else
        {
            Debug.Log("GameBootstrap: PlayerPreferences OK");
        }

        if (gameManagerPrefab != null && GameManager.Instance == null)
        {
            Instantiate(gameManagerPrefab);
            Debug.Log("GameBootstrap: GameManager instantiated");
        }

        if (SceneManager.instance == null)
        {
            Debug.LogError("GameBootstrap: SceneManager not found!");
        }
        else
        {
            Debug.Log("GameBootstrap: SceneManager OK");
        }

        isInitialized = true;
    }

    private IEnumerator LoadMainMenuWithLoading()
    {
        if (!isInitialized)
        {
            yield return new WaitUntil(() => isInitialized);
        }

        if (SceneManager.instance == null)
        {
            Debug.LogError("Cannot load MainMenu: SceneManager is null");
            yield break;
        }

        if (SceneManager.instance.IsSceneLoaded(mainMenuSceneName))
        {
            Debug.LogWarning($"MainMenu already loaded");
            yield break;
        }

        // Show loading
        if (LoadingScreen.Instance != null)
        {
            LoadingScreen.Instance.Show();
        }

        // Simulate init
        yield return StartCoroutine(SimulateLoading(0f, 0.2f, 0.5f));

        // Load scene
        Debug.Log($"Loading MainMenu: {mainMenuSceneName}");
        var loadOp = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(mainMenuSceneName, LoadSceneMode.Additive);

        if (loadOp != null)
        {
            while (!loadOp.isDone)
            {
                float progress = Mathf.Lerp(0.2f, 1f, loadOp.progress / 0.9f);
                if (LoadingScreen.Instance != null)
                {
                    LoadingScreen.Instance.SetProgress(progress);
                }
                yield return null;
            }
        }

        yield return new WaitForSeconds(0.2f);

        // Hide loading
        if (LoadingScreen.Instance != null)
        {
            LoadingScreen.Instance.Hide();
        }

        Debug.Log("MainMenu loaded!");
    }

    private IEnumerator SimulateLoading(float start, float end, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Lerp(start, end, elapsed / duration);

            if (LoadingScreen.Instance != null)
            {
                LoadingScreen.Instance.SetProgress(progress);
            }

            yield return null;
        }
    }

    public void LoadMainMenu()
    {
        StartCoroutine(LoadMainMenuWithLoading());
    }

    public void UnloadMainMenu()
    {
        if (SceneManager.instance == null || !SceneManager.instance.IsSceneLoaded(mainMenuSceneName))
            return;

        Debug.Log($"Unloading MainMenu");
        SceneManager.instance.CallSceneUnload(mainMenuSceneName);
    }
}