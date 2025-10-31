using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class OptionsClickDetector : MonoBehaviour,
    IPointerClickHandler,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerEnterHandler,
    IPointerExitHandler
{
    private void Start()
    {
        Debug.Log($"OptionsClickDetector started on {gameObject.name}");
    }

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Debug.Log("Mouse clicked somewhere (Options detector)");

            RectTransform rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null && Mouse.current != null)
            {
                Vector2 mousePos = Mouse.current.position.ReadValue();
                Vector2 localPoint;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rectTransform,
                    mousePos,
                    null,
                    out localPoint
                );

                if (rectTransform.rect.Contains(localPoint))
                {
                    Debug.Log($"!!! OPTIONS CLICK DETECTED ON {gameObject.name} via Update() !!!");
                    OnDirectClick();
                }
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log($"OnPointerClick on {gameObject.name}");
        OnDirectClick();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log($"OnPointerDown on {gameObject.name}");
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log($"OnPointerUp on {gameObject.name}");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log($"OnPointerEnter on {gameObject.name}");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log($"OnPointerExit on {gameObject.name}");
    }

    private void OnDirectClick()
    {
        Debug.Log("=== EXECUTING OPEN OPTIONS ===");

        InGameMenu menu = FindObjectOfType<InGameMenu>();
        if (menu != null)
        {
            Debug.Log("InGameMenu found!");
            menu.OpenOptions();
        }
        else
        {
            Debug.LogError("InGameMenu NOT FOUND!");
        }
    }
}