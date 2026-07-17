using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private InventorySlotUI[] slots;

    private void Update()
    {
        if (inventoryManager == null)
            return;

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].SetSelected(i == inventoryManager.SelectedSlot);
        }
    }
}