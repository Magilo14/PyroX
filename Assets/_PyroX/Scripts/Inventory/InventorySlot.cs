[System.Serializable]
public class InventorySlot
{
    public InventoryItem Item;
    public int Amount;

    public bool IsEmpty => Item == null;
}