using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class InGameMenu : MonoBehaviour
{
    private static float lastToggleTime = 0f;
    private static float toggleCooldown = 0.3f;

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (Time.unscaledTime - lastToggleTime > toggleCooldown)
            {
                ToggleInGameMenu();
                lastToggleTime = Time.unscaledTime;
            }
        }
    }

    private void ToggleInGameMenu()
    {
        if (IsInGameMenuOpen())
        {
            CloseInGameMenu();
        }
        else
        {
            OpenInGameMenu();
        }
    }

    private bool IsInGameMenuOpen()
    {
        Scene InGameMenuScene = UnityEngine.SceneManagement.SceneManager.GetSceneByName("InGameMenu");
        return InGameMenuScene.isLoaded;
    }

    public void OpenInGameMenu()
    {
        if (!IsInGameMenuOpen() && SceneManager.instance != null)
        {
            StartCoroutine(LoadInGameMenuCoroutine());
        }
    }

    private IEnumerator LoadInGameMenuCoroutine()
    {
        AsyncOperation loadOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("InGameMenu", LoadSceneMode.Additive);

        yield return loadOperation;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Canvas[] canvases = FindObjectsOfType<Canvas>();
        foreach (Canvas canvas in canvases)
        {
            if (canvas.gameObject.scene.name == "InGameMenu")
            {
                canvas.sortingOrder = 100;
            }
        }
    }

    public void CloseInGameMenu()
    {
        if (IsInGameMenuOpen())
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (SceneManager.instance != null)
            {
                SceneManager.instance.CallSceneUnload("InGameMenu");
            }
        }
    }

    public void OpenOptions()
    {
        Debug.Log("OpenOptions called");

        if (SceneManager.instance != null)
        {
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("_Scenes/UI/OptionsScene", LoadSceneMode.Additive);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Debug.Log("OptionsScene loading started");
        }
    }

    public void LeaveGame()
    {
        Debug.Log("=== LEAVE GAME CALLED ===");

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Cursor and TimeScale reset");

        try
        {
            Debug.Log("Attempting to load scene: Scenes/Menu/MainMenu");
            UnityEngine.SceneManagement.SceneManager.LoadScene("_Scenes/Menu/MainMenu");
            Debug.Log("LoadScene called successfully");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error loading scene: " + e.Message);
        }
    }
}