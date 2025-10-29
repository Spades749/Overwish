using TMPro;
using UnityEngine;

public class AnimatedCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI counterText;
    [SerializeField] private float animationDuration = 0.5f;

    private int currentValue = 0;
    private Coroutine countCoroutine;

    public void SetValue(int newValue)
    {
        if (countCoroutine != null)
            StopCoroutine(countCoroutine);

        countCoroutine = StartCoroutine(CountTo(newValue));
    }

    private System.Collections.IEnumerator CountTo(int targetValue)
    {
        int startValue = currentValue;
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animationDuration;

            currentValue = (int)Mathf.Lerp(startValue, targetValue, t);
            counterText.text = currentValue.ToString();

            yield return null;
        }

        currentValue = targetValue;
        counterText.text = currentValue.ToString();
    }
}