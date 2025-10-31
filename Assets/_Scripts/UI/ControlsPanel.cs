using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ControlsPanel : MonoBehaviour
{
    [Header("Rebind Button Prefab")]
    [SerializeField] private GameObject rebindButtonPrefab;

    [Header("Content Container")]
    [SerializeField] private Transform rebindButtonsContainer;

    [Header("Actions to Rebind")]
    [SerializeField] private string[] actionNames = new string[]
    {
        "Move",
        "Look",
        "Jump",
        "Fire",
        "AltFire",
        "Reload",
        "Ability1",
        "Ability2",
        "Ult",
        "Pause"
    };

    [Header("Action Display Names")]
    [SerializeField] private string[] actionDisplayNames = new string[]
    {
        "Move",
        "Look Around",
        "Jump",
        "Primary Fire",
        "Secondary Fire",
        "Reload",
        "Ability 1",
        "Ability 2",
        "Ultimate",
        "Pause Menu"
    };

    private void Start()
    {
        GenerateRebindButtons();
    }

    private void GenerateRebindButtons()
    {
        if (rebindButtonPrefab == null)
        {
            Debug.LogError("RebindButtonPrefab not assigned in ControlsPanel!");
            return;
        }

        if (rebindButtonsContainer == null)
        {
            Debug.LogError("RebindButtonsContainer not assigned in ControlsPanel!");
            return;
        }

        // Nettoyer les boutons existants
        foreach (Transform child in rebindButtonsContainer)
        {
            Destroy(child.gameObject);
        }

        // Generer les nouveaux boutons
        for (int i = 0; i < actionNames.Length; i++)
        {
            GameObject buttonObj = Instantiate(rebindButtonPrefab, rebindButtonsContainer);
            buttonObj.name = "RebindButton_" + actionNames[i];

            RebindButton rebindButton = buttonObj.GetComponent<RebindButton>();

            if (rebindButton != null)
            {
                var actionNameField = rebindButton.GetType().GetField("actionName",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

                if (actionNameField != null)
                {
                    actionNameField.SetValue(rebindButton, actionNames[i]);
                }

                TextMeshProUGUI[] texts = buttonObj.GetComponentsInChildren<TextMeshProUGUI>();
                if (texts.Length > 0 && i < actionDisplayNames.Length)
                {
                    texts[0].text = actionDisplayNames[i];
                }
            }
        }

        Debug.Log($"Generated {actionNames.Length} rebind buttons");
    }

    public void ResetAllBindings()
    {
        if (InputRebindManager.Instance != null)
        {
            InputRebindManager.Instance.ResetAllBindings();
        }
    }
}