using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class InGameMenu : MonoBehaviour
{
    private static float lastToggleTime = 0f;
    private static float toggleCooldown = 0.3f; // 300ms

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (Time.time - lastToggleTime > toggleCooldown)
            {
                ToggleInGameMenu();
                lastToggleTime = Time.time;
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
            SceneManager.instance.CallSceneLoad("InGameMenu", UnityEngine.SceneManagement.LoadSceneMode.Additive);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
        }
    }

    public void CloseInGameMenu()
    {
        if (IsInGameMenuOpen() && SceneManager.instance != null)
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            SceneManager.instance.CallSceneUnload("InGameMenu");
        }
    }

    public void LeaveGame()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++)
        {
            UnityEngine.SceneManagement.Scene scene = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
            if (scene.name != "MainMenu")
            {
                UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(scene);
            }
        }

        if (!UnityEngine.SceneManagement.SceneManager.GetSceneByName("MainMenu").isLoaded)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.SetActiveScene(
                UnityEngine.SceneManagement.SceneManager.GetSceneByName("MainMenu")
            );
        }
    }
}