using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class HealthBarHUD : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int healthPerSquare = 25;
    [SerializeField] private Color fullHealthColor = Color.white;
    [SerializeField] private Color damagedColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    [SerializeField] private Color emptyColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);

    [Header("Health Squares")]
    [SerializeField] private Transform squaresContainer;
    [SerializeField] private GameObject healthSquarePrefab;
    [SerializeField] private float squareSpacing = 5f;

    private List<Image> healthSquares = new List<Image>();
    private int maxHealth = 175;
    private int currentHealth = 175;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            maxHealth = GameManager.Instance.MaxHealth;
            currentHealth = GameManager.Instance.CurrentHealth;
            GameManager.Instance.OnHealthChanged += UpdateHealthDisplay;
        }

        CreateHealthSquares();
        UpdateHealthDisplay(currentHealth, maxHealth);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnHealthChanged -= UpdateHealthDisplay;
        }
    }

    private void CreateHealthSquares()
    {
        if (squaresContainer == null || healthSquarePrefab == null)
        {
            Debug.LogError("HealthBarHUD: Missing references!");
            return;
        }

        ClearHealthSquares();

        int squareCount = Mathf.CeilToInt((float)maxHealth / healthPerSquare);

        for (int i = 0; i < squareCount; i++)
        {
            GameObject squareObj = Instantiate(healthSquarePrefab, squaresContainer);
            Image squareImage = squareObj.GetComponent<Image>();

            if (squareImage != null)
            {
                healthSquares.Add(squareImage);
            }
        }

        Debug.Log($"HealthBarHUD: Created {squareCount} health squares (175 HP = 7 squares)");
    }

    private void ClearHealthSquares()
    {
        foreach (Image square in healthSquares)
        {
            if (square != null)
            {
                Destroy(square.gameObject);
            }
        }

        healthSquares.Clear();
    }

    private void UpdateHealthDisplay(int health, int max)
    {
        currentHealth = health;
        maxHealth = max;

        if (healthSquares.Count == 0)
            return;

        int fullSquares = health / healthPerSquare;
        int partialHealth = health % healthPerSquare;
        bool hasPartialSquare = partialHealth > 0;

        for (int i = 0; i < healthSquares.Count; i++)
        {
            if (i < fullSquares)
            {
                healthSquares[i].color = fullHealthColor;
                healthSquares[i].fillAmount = 1f;
            }
            else if (i == fullSquares && hasPartialSquare)
            {
                healthSquares[i].color = damagedColor;
                healthSquares[i].fillAmount = (float)partialHealth / healthPerSquare;
            }
            else
            {
                healthSquares[i].color = emptyColor;
                healthSquares[i].fillAmount = 1f;
            }
        }
    }
}