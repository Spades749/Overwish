using UnityEngine;
using UnityEngine.UI;

public class Crosshair : MonoBehaviour
{
    [Header("Crosshair Settings")]
    [SerializeField] private Color crosshairColor = Color.white;
    [SerializeField] private float crosshairSize = 20f;
    [SerializeField] private float crosshairThickness = 2f;
    [SerializeField] private float crosshairGap = 5f;

    private Image[] crosshairLines;

    private void Start()
    {
        CreateCrosshair();
    }

    private void CreateCrosshair()
    {
        crosshairLines = new Image[4];

        crosshairLines[0] = CreateLine("Top", 0, crosshairGap + crosshairSize / 2, crosshairThickness, crosshairSize);

        crosshairLines[1] = CreateLine("Bottom", 0, -(crosshairGap + crosshairSize / 2), crosshairThickness, crosshairSize);

        crosshairLines[2] = CreateLine("Left", -(crosshairGap + crosshairSize / 2), 0, crosshairSize, crosshairThickness);

        crosshairLines[3] = CreateLine("Right", crosshairGap + crosshairSize / 2, 0, crosshairSize, crosshairThickness);
    }

    private Image CreateLine(string name, float x, float y, float width, float height)
    {
        GameObject line = new GameObject(name);
        line.transform.SetParent(transform);

        RectTransform rect = line.AddComponent<RectTransform>();
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
        rect.localScale = Vector3.one;

        Image image = line.AddComponent<Image>();
        image.color = crosshairColor;

        return image;
    }

    public void SetColor(Color color)
    {
        crosshairColor = color;
        foreach (Image line in crosshairLines)
        {
            if (line != null)
                line.color = color;
        }
    }

    public void SetSize(float size)
    {
        crosshairSize = size;
        foreach (Image line in crosshairLines)
        {
            if (line != null)
                Destroy(line.gameObject);
        }
        CreateCrosshair();
    }
}