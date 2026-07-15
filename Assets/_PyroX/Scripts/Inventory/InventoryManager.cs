using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private int slotCount = 8;

    private InventorySlot[] slots;

    public InventorySlot[] Slots => slots;

    private void Awake()
    {
        slots = new InventorySlot[slotCount];

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = new InventorySlot();
        }
    }

    public bool AddItem(InventoryItem item, int amount = 1)
    {
        if (item == null)
            return false;

        // Primeiro tenta adicionar a uma stack existente
        for (int i = 0; i < slots.Length; i++)
        {
            InventorySlot slot = slots[i];

            if (slot.Item == item &&
                slot.Amount < item.MaxStack)
            {
                int space = item.MaxStack - slot.Amount;
                int toAdd = Mathf.Min(space, amount);

                slot.Amount += toAdd;
                amount -= toAdd;

                if (amount <= 0)
                    return true;
            }
        }

        // Depois procura um slot vazio
        for (int i = 0; i < slots.Length; i++)
        {
            InventorySlot slot = slots[i];

            if (slot.IsEmpty)
            {
                slot.Item = item;
                slot.Amount = Mathf.Min(amount, item.MaxStack);

                return true;
            }
        }

        return false;
    }

    public void RemoveItem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length)
            return;

        slots[slotIndex].Item = null;
        slots[slotIndex].Amount = 0;
    }

    public InventorySlot GetSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length)
            return null;

        return slots[slotIndex];
    }
}