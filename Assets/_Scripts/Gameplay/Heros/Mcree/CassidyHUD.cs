using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CassidyHUD : MonoBehaviour
{
    [Header("Character Portrait")]
    [SerializeField] private Image characterPortrait;
    [SerializeField] private Sprite cassidyPortrait;

    [Header("Health HUD")]
    [SerializeField] private HealthBarHUD healthBar;

    [Header("Weapon HUD")]
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private Image reloadBar;
    [SerializeField] private GameObject[] bulletIndicators;
    [SerializeField] private Color bulletActiveColor = Color.white;
    [SerializeField] private Color bulletEmptyColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);

    [Header("Abilities HUD")]
    [SerializeField] private Image combatRollCooldownBar;
    [SerializeField] private TextMeshProUGUI combatRollCooldownText;
    [SerializeField] private Image grenadeCooldownBar;
    [SerializeField] private TextMeshProUGUI grenadeCooldownText;
    [SerializeField] private Image deadeyeCooldownBar;
    [SerializeField] private TextMeshProUGUI deadeyeChargeText;

    [Header("Deadeye UI")]
    [SerializeField] private GameObject deadeyeOverlay;
    [SerializeField] private TextMeshProUGUI deadeyeTimerText;
    [SerializeField] private TextMeshProUGUI deadeyeTargetsText;

    [Header("References")]
    [SerializeField] private CassidyPeacekeeper weapon;
    [SerializeField] private CassidyCombatRoll combatRoll;
    [SerializeField] private CassidyMagneticGrenade magneticGrenade;
    [SerializeField] private CassidyDeadeye deadeye;

    private void Start()
    {
        if (weapon == null)
            weapon = FindObjectOfType<CassidyPeacekeeper>();

        if (combatRoll == null)
            combatRoll = FindObjectOfType<CassidyCombatRoll>();

        if (magneticGrenade == null)
            magneticGrenade = FindObjectOfType<CassidyMagneticGrenade>();

        if (deadeye == null)
            deadeye = FindObjectOfType<CassidyDeadeye>();

        if (healthBar == null)
            healthBar = FindObjectOfType<HealthBarHUD>();

        SetupCharacterPortrait();
        SetupBulletIndicators();

        if (deadeyeOverlay != null)
            deadeyeOverlay.SetActive(false);
    }

    private void SetupCharacterPortrait()
    {
        if (characterPortrait != null && cassidyPortrait != null)
        {
            characterPortrait.sprite = cassidyPortrait;
        }
    }

    private void SetupBulletIndicators()
    {
        if (bulletIndicators == null || bulletIndicators.Length != 6)
        {
            Debug.LogWarning("CassidyHUD: 6 bullet indicators required!");
        }
    }

    private void Update()
    {
        UpdateWeaponHUD();
        UpdateAbilitiesHUD();
        UpdateDeadeyeHUD();
    }

    private void UpdateWeaponHUD()
    {
        if (weapon == null)
            return;

        // Texte munitions
        if (ammoText != null)
        {
            ammoText.text = $"{weapon.CurrentAmmo}";

            if (weapon.IsFanning)
            {
                ammoText.color = Color.yellow;
            }
            else if (weapon.IsReloading)
            {
                ammoText.color = Color.gray;
            }
            else
            {
                ammoText.color = Color.white;
            }
        }

        // Barre de rechargement
        if (reloadBar != null)
        {
            if (weapon.IsReloading)
            {
                reloadBar.gameObject.SetActive(true);
                reloadBar.fillAmount = weapon.ReloadProgress;
            }
            else
            {
                reloadBar.gameObject.SetActive(false);
            }
        }

        // Indicateurs de balles (style revolver)
        UpdateBulletIndicators();
    }

    private void UpdateBulletIndicators()
    {
        if (bulletIndicators == null || weapon == null)
            return;

        for (int i = 0; i < bulletIndicators.Length; i++)
        {
            if (bulletIndicators[i] == null)
                continue;

            Image bulletImage = bulletIndicators[i].GetComponent<Image>();
            if (bulletImage != null)
            {
                bulletImage.color = i < weapon.CurrentAmmo ? bulletActiveColor : bulletEmptyColor;
            }
        }
    }

    private void UpdateAbilitiesHUD()
    {
        UpdateCombatRollHUD();
        UpdateGrenadeHUD();
        UpdateDeadeyeChargeHUD();
    }

    private void UpdateCombatRollHUD()
    {
        if (combatRoll == null)
            return;

        if (combatRollCooldownBar != null)
        {
            combatRollCooldownBar.fillAmount = combatRoll.CooldownProgress;
            combatRollCooldownBar.color = combatRoll.CanUse() ? Color.cyan : Color.gray;
        }

        if (combatRollCooldownText != null)
        {
            if (combatRoll.IsOnCooldown)
            {
                combatRollCooldownText.text = Mathf.Ceil(combatRoll.CooldownRemaining).ToString();
                combatRollCooldownText.gameObject.SetActive(true);
            }
            else
            {
                combatRollCooldownText.gameObject.SetActive(false);
            }
        }
    }

    private void UpdateGrenadeHUD()
    {
        if (magneticGrenade == null)
            return;

        if (grenadeCooldownBar != null)
        {
            grenadeCooldownBar.fillAmount = magneticGrenade.CooldownProgress;
            grenadeCooldownBar.color = magneticGrenade.CanUse() ? Color.magenta : Color.gray;
        }

        if (grenadeCooldownText != null)
        {
            if (magneticGrenade.IsOnCooldown)
            {
                grenadeCooldownText.text = Mathf.Ceil(magneticGrenade.CooldownRemaining).ToString();
                grenadeCooldownText.gameObject.SetActive(true);
            }
            else
            {
                grenadeCooldownText.gameObject.SetActive(false);
            }
        }
    }

    private void UpdateDeadeyeChargeHUD()
    {
        if (deadeye == null)
            return;

        if (deadeyeChargeText != null)
        {
            int chargePercent = Mathf.RoundToInt(deadeye.ChargeProgress * 100f);
            deadeyeChargeText.text = $"{chargePercent}%";
            deadeyeChargeText.color = deadeye.IsCharged ? Color.red : Color.white;
        }

        if (deadeyeCooldownBar != null)
        {
            deadeyeCooldownBar.fillAmount = deadeye.ChargeProgress;
            deadeyeCooldownBar.color = deadeye.IsCharged ? Color.red : new Color(1f, 0.5f, 0f);
        }
    }

    private void UpdateDeadeyeHUD()
    {
        if (deadeye == null)
            return;

        if (deadeyeOverlay != null)
        {
            deadeyeOverlay.SetActive(deadeye.IsChanneling);
        }

        if (deadeye.IsChanneling)
        {
            if (deadeyeTimerText != null)
            {
                float timeRemaining = 6f - deadeye.channelTimer;
                deadeyeTimerText.text = $"{timeRemaining:F1}s";
            }

            if (deadeyeTargetsText != null)
            {
                int targetCount = deadeye.GetCurrentTargets().Count;
                deadeyeTargetsText.text = $"{targetCount} Target{(targetCount != 1 ? "s" : "")} Locked";
            }
        }
    }
}