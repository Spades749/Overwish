using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DamageEffect : MonoBehaviour
{
    [SerializeField] private Volume postProcessVolume;
    private ChromaticAberration chromaticAberration;

    private void Start()
    {
        postProcessVolume.profile.TryGet(out chromaticAberration);
    }

    public void FlashDamage()
    {
        StartCoroutine(FlashCoroutine());
    }

    private System.Collections.IEnumerator FlashCoroutine()
    {
        if (chromaticAberration != null)
        {
            chromaticAberration.intensity.value = 1f;

            float elapsed = 0f;
            while (elapsed < 0.3f)
            {
                chromaticAberration.intensity.value = Mathf.Lerp(1f, 0f, elapsed / 0.3f);
                elapsed += Time.deltaTime;
                yield return null;
            }

            chromaticAberration.intensity.value = 0f;
        }
    }
}