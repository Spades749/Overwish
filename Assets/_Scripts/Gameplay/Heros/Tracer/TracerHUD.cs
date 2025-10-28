using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TracerHUD : MonoBehaviour
{
    [Header("Character Portrait")]
    [SerializeField] private Image characterPortrait;
    [SerializeField] private Sprite tracerPortrait;

    [Header("Health HUD")]
    [SerializeField] private HealthBarHUD healthBar;

    [Header("Weapon HUD")]
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private Image reloadBar;

    [Header("Abilities HUD")]
    [SerializeField] private TextMeshProUGUI blinkChargesText;
    [SerializeField] private Image blinkCooldownBar;
    [SerializeField] private Image recallCooldownBar;
    [SerializeField] private Image ultimateCooldownBar;
    [SerializeField] private TextMeshProUGUI ultimateChargeText;

    [Header("References")]
    [SerializeField] private TracerPulsePistols weapon;
    [SerializeField] private TracerBlink blink;
    [SerializeField] private TracerRecall recall;
    [SerializeField] private TracerPulseBomb pulseBomb;

    private void Start()
    {
        if (weapon == null)
            weapon = FindObjectOfType<TracerPulsePistols>();

        if (blink == null)
            blink = FindObjectOfType<TracerBlink>();

        if (recall == null)
            recall = FindObjectOfType<TracerRecall>();

        if (pulseBomb == null)
            pulseBomb = FindObjectOfType<TracerPulseBomb>();

        if (healthBar == null)
            healthBar = FindObjectOfType<HealthBarHUD>();

        SetupCharacterPortrait();
    }

    private void SetupCharacterPortrait()
    {
        if (characterPortrait != null && tracerPortrait != null)
        {
            characterPortrait.sprite = tracerPortrait;
        }
    }

    private void Update()
    {
        UpdateWeaponHUD();
        UpdateAbilitiesHUD();
    }

    private void UpdateWeaponHUD()
    {
        if (weapon == null)
            return;

        if (ammoText != null)
        {
            ammoText.text = $"{weapon.CurrentAmmo}";
        }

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
    }

    private void UpdateAbilitiesHUD()
    {
        UpdateBlinkHUD();
        UpdateRecallHUD();
        UpdateUltimateHUD();
    }

    private void UpdateBlinkHUD()
    {
        if (blink == null)
            return;

        if (blinkChargesText != null)
        {
            blinkChargesText.text = $"{blink.CurrentCharges}";
            blinkChargesText.color = blink.CanUse() ? Color.white : Color.gray;
        }

        if (blinkCooldownBar != null)
        {
            blinkCooldownBar.fillAmount = blink.ChargeProgress;
        }
    }

    private void UpdateRecallHUD()
    {
        if (recall == null)
            return;

        if (recallCooldownBar != null)
        {
            recallCooldownBar.fillAmount = recall.CooldownProgress;
            recallCooldownBar.color = recall.CanUse() ? Color.cyan : Color.gray;
        }
    }

    private void UpdateUltimateHUD()
    {
        if (pulseBomb == null)
            return;

        if (ultimateChargeText != null)
        {
            int chargePercent = Mathf.RoundToInt(pulseBomb.ChargeProgress * 100f);
            ultimateChargeText.text = $"{chargePercent}%";
            ultimateChargeText.color = pulseBomb.CanUse() ? Color.yellow : Color.white;
        }

        if (ultimateCooldownBar != null)
        {
            ultimateCooldownBar.fillAmount = pulseBomb.ChargeProgress;
            ultimateCooldownBar.color = pulseBomb.CanUse() ? Color.yellow : Color.cyan;
        }
    }
}