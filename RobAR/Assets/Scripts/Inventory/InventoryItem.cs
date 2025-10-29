using UnityEngine;

[System.Serializable]
public class InventoryItem
{
    public string itemName;
    public Sprite icon;
    public int quantity;

    public InventoryItem(string name, Sprite icon, int qty = 1)
    {
        this.itemName = name;
        this.icon = icon;
        this.quantity = qty;
    }
}
