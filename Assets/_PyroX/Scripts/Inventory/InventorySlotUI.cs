using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private RectTransform contentTransform;
    [SerializeField] private Image background;

    [SerializeField] private Color normalColor = new Color32(226, 226, 142, 255);
    [SerializeField] private Color selectedColor = Color.white;

    [SerializeField] private float selectedOffsetY = 8f;
    [SerializeField] private float animationSpeed = 12f;

    private Vector2 targetPosition;
    private Vector2 normalPosition;

    public void SetSelected(bool selected)
    {
        background.color = selected? selectedColor : normalColor;

        targetPosition = selected? normalPosition + Vector2.up * selectedOffsetY : normalPosition;
    }

    private void Awake()
    {
        normalPosition = contentTransform.anchoredPosition;
        targetPosition = normalPosition;
    }

    private void Update()
    {
        contentTransform.anchoredPosition = Vector2.Lerp(
            contentTransform.anchoredPosition,
            targetPosition,
            animationSpeed * Time.deltaTime
        );
    }
}