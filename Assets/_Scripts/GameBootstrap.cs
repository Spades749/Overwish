using UnityEngine;
using UnityEngine.SceneManagement;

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

    private void Awake()
    {
        InitializeGameSettings();
        InitializeManagers();
        ValidateSceneManager();
    }

    private void Start()
    {
        if (autoLoadMainMenu)
        {
            LoadMainMenu();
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

    private void InitializeManagers()
    {
        if (PlayerPreferences.Instance == null)
        {
            Debug.LogError("GameBootstrap: PlayerPreferences failed to initialize!");
        }
        else
        {
            Debug.Log("GameBootstrap: PlayerPreferences initialized");
        }

        if (gameManagerPrefab != null && GameManager.Instance == null)
        {
            Instantiate(gameManagerPrefab);
            Debug.Log("GameBootstrap: GameManager instantiated");
        }
        else if (GameManager.Instance != null)
        {
            Debug.Log("GameBootstrap: GameManager already exists");
        }
    }

    private void ValidateSceneManager()
    {
        if (SceneManager.instance == null)
        {
            Debug.LogError("GameBootstrap: SceneManager instance not found! Make sure SceneManager is in Bootstrap scene.");
        }
        else
        {
            Debug.Log("GameBootstrap: SceneManager found");
        }
    }

    public void LoadMainMenu()
    {
        if (SceneManager.instance == null)
        {
            Debug.LogError("Cannot load MainMenu: SceneManager instance is null");
            return;
        }

        if (SceneManager.instance.IsSceneLoaded(mainMenuSceneName))
        {
            Debug.LogWarning($"MainMenu ({mainMenuSceneName}) is already loaded");
            return;
        }

        Debug.Log($"Loading MainMenu: {mainMenuSceneName}");
        SceneManager.instance.CallSceneLoad(mainMenuSceneName, LoadSceneMode.Additive);
    }

    public void UnloadMainMenu()
    {
        if (SceneManager.instance == null)
        {
            Debug.LogError("Cannot unload MainMenu: SceneManager instance is null");
            return;
        }

        if (!SceneManager.instance.IsSceneLoaded(mainMenuSceneName))
        {
            Debug.LogWarning($"MainMenu ({mainMenuSceneName}) is not loaded");
            return;
        }

        Debug.Log($"Unloading MainMenu: {mainMenuSceneName}");
        SceneManager.instance.CallSceneUnload(mainMenuSceneName);
    }
}