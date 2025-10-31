using UnityEngine;
using System.Collections;

public class OptionsSceneLoader : MonoBehaviour
{
    private const string OPTIONS_SCENE_NAME = "OptionsScene";
    private bool isOptionsOpen = false;

    public void LoadOptionsScene()
    {
        if (isOptionsOpen)
            return;

        StartCoroutine(LoadOptionsSceneCoroutine());
    }

    public void UnloadOptionsScene()
    {
        if (!isOptionsOpen)
            return;

        StartCoroutine(UnloadOptionsSceneCoroutine());
    }

    private IEnumerator LoadOptionsSceneCoroutine()
    {
        AsyncOperation asyncLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(OPTIONS_SCENE_NAME, UnityEngine.SceneManagement.LoadSceneMode.Additive);

        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        isOptionsOpen = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;

        UnityEngine.SceneManagement.Scene optionsScene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(OPTIONS_SCENE_NAME);
        if (optionsScene.IsValid())
        {
            UnityEngine.SceneManagement.SceneManager.SetActiveScene(optionsScene);
        }
    }

    private IEnumerator UnloadOptionsSceneCoroutine()
    {
        AsyncOperation asyncUnload = UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(OPTIONS_SCENE_NAME);

        while (!asyncUnload.isDone)
        {
            yield return null;
        }

        isOptionsOpen = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Time.timeScale = 1f;
    }

    public void ToggleOptions()
    {
        if (isOptionsOpen)
        {
            UnloadOptionsScene();
        }
        else
        {
            LoadOptionsScene();
        }
    }
}