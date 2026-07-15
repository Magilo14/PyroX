using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text amountText;
    [SerializeField] private Image selectionHighlight;

    public void SetSelected(bool selected)
    {
        selectionHighlight.enabled = selected;
    }

    public void SetSlot(InventorySlot slot)
    {
        if (slot == null || slot.IsEmpty)
        {
            icon.enabled = false;
            amountText.text = string.Empty;
            return;
        }

        icon.enabled = true;
        icon.sprite = slot.Item.Icon;

        amountText.text = slot.Amount > 1
            ? slot.Amount.ToString()
            : string.Empty;
    }
}