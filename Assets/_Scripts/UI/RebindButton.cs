using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RebindButton : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private string actionName;
    [SerializeField] private TextMeshProUGUI actionNameText;
    [SerializeField] private TextMeshProUGUI keyBindingText;
    [SerializeField] private Button rebindButton;
    [SerializeField] private Button resetButton;

    [Header("Waiting Text")]
    [SerializeField] private string waitingForInputText = "Press any key...";

    [Header("Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color waitingColor = new Color(1f, 0.6f, 0f);

    private bool isWaitingForInput = false;

    private void Start()
    {
        if (actionNameText != null)
        {
            actionNameText.text = FormatActionName(actionName);
        }

        UpdateBindingDisplay();

        if (rebindButton != null)
        {
            rebindButton.onClick.AddListener(StartRebinding);
        }

        if (resetButton != null)
        {
            resetButton.onClick.AddListener(ResetBinding);
        }

        if (InputRebindManager.Instance != null)
        {
            InputRebindManager.Instance.OnRebindComplete += OnRebindComplete;
            InputRebindManager.Instance.OnRebindCanceled += OnRebindCanceled;
        }
    }

    private void OnDestroy()
    {
        if (InputRebindManager.Instance != null)
        {
            InputRebindManager.Instance.OnRebindComplete -= OnRebindComplete;
            InputRebindManager.Instance.OnRebindCanceled -= OnRebindCanceled;
        }
    }

    private void StartRebinding()
    {
        if (isWaitingForInput)
            return;

        if (InputRebindManager.Instance == null)
        {
            Debug.LogError("InputRebindManager not found!");
            return;
        }

        isWaitingForInput = true;
        keyBindingText.text = waitingForInputText;
        keyBindingText.color = waitingColor;

        InputRebindManager.Instance.StartRebinding(
            actionName,
            OnRebindCompleted,
            OnRebindCanceled
        );
    }

    private void ResetBinding()
    {
        if (InputRebindManager.Instance == null)
            return;

        InputRebindManager.Instance.ResetBinding(actionName);
        UpdateBindingDisplay();
    }

    private void OnRebindComplete(string reboundActionName, string newBinding)
    {
        if (reboundActionName == actionName)
        {
            UpdateBindingDisplay();
        }
    }

    private void OnRebindCompleted(string newBinding)
    {
        isWaitingForInput = false;
        UpdateBindingDisplay();
    }

    private void OnRebindCanceled()
    {
        isWaitingForInput = false;
        UpdateBindingDisplay();
    }

    private void UpdateBindingDisplay()
    {
        if (InputRebindManager.Instance == null || keyBindingText == null)
            return;

        string bindingDisplay = InputRebindManager.Instance.GetBindingDisplayString(actionName);
        keyBindingText.text = bindingDisplay;
        keyBindingText.color = normalColor;
    }

    private string FormatActionName(string action)
    {
        return System.Text.RegularExpressions.Regex.Replace(action, "(\\B[A-Z])", " $1");
    }

    private void Update()
    {
        if (isWaitingForInput && Input.GetKeyDown(KeyCode.Escape))
        {
            if (InputRebindManager.Instance != null)
            {
                InputRebindManager.Instance.CancelRebind();
            }
        }
    }
}