using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    public void SlowMotion(float duration, float timeScale)
    {
        StartCoroutine(SlowMotionCoroutine(duration, timeScale));
    }

    private System.Collections.IEnumerator SlowMotionCoroutine(float duration, float timeScale)
    {
        Time.timeScale = timeScale;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
    }
}