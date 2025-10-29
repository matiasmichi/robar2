using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Inventory Items")]
    public List<InventoryItem> items = new List<InventoryItem>();

    public delegate void OnInventoryChanged();
    public event OnInventoryChanged onInventoryChangedCallback;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddItem(InventoryItem newItem)
    {
        // Check if already exists
        InventoryItem existing = items.Find(i => i.itemName == newItem.itemName);
        if (existing != null)
        {
            existing.quantity += newItem.quantity;
        }
        else
        {
            items.Add(newItem);
        }

        onInventoryChangedCallback?.Invoke();
    }

    public void RemoveItem(string itemName)
    {
        InventoryItem existing = items.Find(i => i.itemName == itemName);
        if (existing != null)
        {
            existing.quantity--;
            if (existing.quantity <= 0)
                items.Remove(existing);
        }

        onInventoryChangedCallback?.Invoke();
    }
}
