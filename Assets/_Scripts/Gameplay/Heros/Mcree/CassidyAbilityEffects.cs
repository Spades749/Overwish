using UnityEngine;

public class CassidyAbilityEffects : MonoBehaviour
{
    [Header("Combat Roll")]
    [SerializeField] private ParticleSystem rollDustEffect;
    [SerializeField] private float rollEffectDuration = 0.5f;

    [Header("Magnetic Grenade")]
    [SerializeField] private LineRenderer magneticLineRenderer;
    [SerializeField] private Color magneticLineColor = Color.magenta;

    [Header("Deadeye")]
    [SerializeField] private Light deadeyeLight;
    [SerializeField] private Color deadeyeLightColor = new Color(1f, 0.2f, 0f);
    [SerializeField] private AudioSource deadeyeAmbience;

    private CassidyCombatRoll combatRoll;
    private CassidyDeadeye deadeye;

    private void Start()
    {
        combatRoll = GetComponent<CassidyCombatRoll>();
        deadeye = GetComponent<CassidyDeadeye>();

        if (combatRoll != null)
        {
            combatRoll.OnAbilityUsed += OnCombatRollUsed;
        }

        if (deadeyeLight != null)
        {
            deadeyeLight.enabled = false;
            deadeyeLight.color = deadeyeLightColor;
            deadeyeLight.intensity = 2f;
        }
    }

    private void Update()
    {
        if (deadeye != null && deadeyeLight != null)
        {
            deadeyeLight.enabled = deadeye.IsChanneling;
        }

        if (deadeye != null && deadeyeAmbience != null)
        {
            if (deadeye.IsChanneling && !deadeyeAmbience.isPlaying)
            {
                deadeyeAmbience.Play();
            }
            else if (!deadeye.IsChanneling && deadeyeAmbience.isPlaying)
            {
                deadeyeAmbience.Stop();
            }
        }
    }

    private void OnCombatRollUsed(HeroAbility ability)
    {
        if (rollDustEffect != null)
        {
            rollDustEffect.Play();
        }
    }

    private void OnDestroy()
    {
        if (combatRoll != null)
        {
            combatRoll.OnAbilityUsed -= OnCombatRollUsed;
        }
    }
}