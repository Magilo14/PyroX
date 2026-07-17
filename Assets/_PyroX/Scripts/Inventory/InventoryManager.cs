using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private int slotCount = 8;

    private InventorySlot[] slots;

    public InventorySlot[] Slots => slots;

    private int selectedSlot = 0;

    public int SelectedSlot => selectedSlot;

    private void Awake()
    {
        slots = new InventorySlot[slotCount];

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = new InventorySlot();
        }
    }

    public void SelectSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length)
            return;

        selectedSlot = slotIndex;
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            SelectSlot(0);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            SelectSlot(1);

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            SelectSlot(2);

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            SelectSlot(3);

        if (Keyboard.current.digit5Key.wasPressedThisFrame)
            SelectSlot(4);

        if (Keyboard.current.digit6Key.wasPressedThisFrame)
            SelectSlot(5);

        if (Keyboard.current.digit7Key.wasPressedThisFrame)
            SelectSlot(6);

        if (Keyboard.current.digit8Key.wasPressedThisFrame)
            SelectSlot(7);

        if (Mouse.current != null)
        {
            float scroll = Mouse.current.scroll.ReadValue().y;

            if (scroll > 0)
            {
                SelectSlot((selectedSlot - 1 + slotCount) % slotCount);
            }
            else if (scroll < 0)
            {
                SelectSlot((selectedSlot + 1) % slotCount);
            }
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