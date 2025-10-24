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

    private void Awake()
    {
        InitializeGameSettings();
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
    }

    public void LoadMainMenu()
    {
        if (SceneManager.instance == null)
        {
            return;
        }

        if (SceneManager.instance.IsSceneLoaded(mainMenuSceneName))
        {
            return;
        }

        SceneManager.instance.CallSceneLoad(mainMenuSceneName, LoadSceneMode.Additive);
    }

    public void UnloadMainMenu()
    {
        if (SceneManager.instance == null)
        {
            return;
        }

        if (!SceneManager.instance.IsSceneLoaded(mainMenuSceneName))
        {
            return;
        }

        SceneManager.instance.CallSceneUnload(mainMenuSceneName);
    }
}