using UnityEngine;

[CreateAssetMenu(
    fileName = "Inventory Item",
    menuName = "PyroX/Inventory/Item"
)]
public class InventoryItem : ScriptableObject
{
    [SerializeField] private string itemId;
    [SerializeField] private string itemName;
    [SerializeField] private Sprite icon;
    [SerializeField] private int maxStack = 1;

    public string ItemId => itemId;
    public string ItemName => itemName;
    public Sprite Icon => icon;
    public int MaxStack => maxStack;
}