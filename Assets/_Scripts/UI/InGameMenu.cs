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
            SceneManager.instance.CallSceneLoad("InGameMenu", LoadSceneMode.Additive);
        }
    }

    public void CloseInGameMenu()
    {
        if (IsInGameMenuOpen() && SceneManager.instance != null)
        {
            SceneManager.instance.CallSceneUnload("InGameMenu");
        }
    }
}