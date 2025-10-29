using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [Header("References (assign in inspector)")]
    public GameObject itemSlotPrefab;   // prefab that has child "Icon" (Image) and "Label" (TextMeshProUGUI)
    public Transform contentParent;     // the ScrollView Content transform where slots are instantiated
    public Sprite smokeGrenadeSprite;   // optional, used if you call AddSmokeGrenade()

    // Internal lists to keep track of items and their UI instances
    private List<GameObject> slotInstances = new List<GameObject>();
    private List<string> itemNames = new List<string>();
    private List<Sprite> itemIcons = new List<Sprite>();

    // Names that will be recognized as "smoke grenades" (case-insensitive)
    // You can add alternate labels here, e.g. "Granada de humo"
    public string[] smokeNames = new string[] { "Smoke Grenade", "smoke grenade", "Granada de humo", "granada de humo" };

    private void Awake()
    {
        if (itemSlotPrefab == null || contentParent == null)
            Debug.LogWarning("InventoryUI: itemSlotPrefab or contentParent not assigned in inspector.");
    }

    /// <summary>
    /// Adds an item to the inventory UI (instantiates a slot in the content parent).
    /// </summary>
    public void AddItem(Sprite icon, string label)
    {
        if (itemSlotPrefab == null || contentParent == null)
        {
            Debug.LogWarning("InventoryUI.AddItem failed: prefab or contentParent missing.");
            return;
        }

        GameObject slot = Instantiate(itemSlotPrefab, contentParent);
        slot.name = "Slot_" + label;

        // Try to find child components
        Image iconImg = slot.transform.Find("Icon")?.GetComponent<Image>();
        TextMeshProUGUI textLabel = slot.transform.Find("Label")?.GetComponent<TextMeshProUGUI>();

        if (iconImg != null)
        {
            iconImg.sprite = icon;
            iconImg.enabled = (icon != null);
        }
        else
        {
            Debug.LogWarning("InventoryUI: Slot prefab missing child 'Icon' with Image component.");
        }

        if (textLabel != null)
        {
            textLabel.text = label;
        }
        else
        {
            Debug.LogWarning("InventoryUI: Slot prefab missing child 'Label' with TextMeshProUGUI.");
        }

        slotInstances.Add(slot);
        itemNames.Add(label ?? "");
        itemIcons.Add(icon);

        Debug.Log($"InventoryUI: Added '{label}'. Total items: {slotInstances.Count}");
    }

    /// <summary>
    /// Convenience: add a smoke grenade using the configured smokeGrenadeSprite and a default label.
    /// </summary>
    public void AddSmokeGrenade()
    {
        AddItem(smokeGrenadeSprite, "Granada de Humo");
    }

    /// <summary>
    /// Tries to use (remove) one smoke grenade from the inventory.
    /// Returns true if one was found and removed.
    /// </summary>
    public bool UseSmokeGrenade()
    {
        // Find the first item whose name matches smokeNames, or whose sprite matches smokeGrenadeSprite
        for (int i = 0; i < itemNames.Count; i++)
        {
            string name = itemNames[i] ?? "";
            Sprite icon = itemIcons[i];

            // Check name match (case-insensitive)
            foreach (var s in smokeNames)
            {
                if (!string.IsNullOrEmpty(s) && name.ToLower().Contains(s.ToLower()))
                {
                    RemoveAtIndex(i);
                    Debug.Log("InventoryUI: Used a smoke grenade (by name).");
                    return true;
                }
            }

            // Check sprite match (if a reference sprite is assigned)
            if (smokeGrenadeSprite != null && icon == smokeGrenadeSprite)
            {
                RemoveAtIndex(i);
                Debug.Log("InventoryUI: Used a smoke grenade (by sprite).");
                return true;
            }
        }

        Debug.Log("InventoryUI: No smoke grenades found to use.");
        return false;
    }

    /// <summary>
    /// Removes the slot and data at the given index.
    /// </summary>
    private void RemoveAtIndex(int index)
    {
        if (index < 0 || index >= slotInstances.Count) return;

        // Destroy UI
        if (slotInstances[index] != null)
            Destroy(slotInstances[index]);

        // Remove from lists
        slotInstances.RemoveAt(index);
        itemNames.RemoveAt(index);
        itemIcons.RemoveAt(index);
    }

    /// <summary>
    /// Returns how many items currently match the smoke-grenade criteria.
    /// </summary>
    public int GetSmokeGrenadeCount()
    {
        int count = 0;
        for (int i = 0; i < itemNames.Count; i++)
        {
            string name = itemNames[i] ?? "";
            foreach (var s in smokeNames)
                if (!string.IsNullOrEmpty(s) && name.ToLower().Contains(s.ToLower()))
                    count++;
            if (smokeGrenadeSprite != null && itemIcons[i] == smokeGrenadeSprite)
                count++;
        }
        return count;
    }

    /// <summary>
    /// Optional: clears the whole inventory UI.
    /// </summary>
    public void ClearAll()
    {
        foreach (var go in slotInstances)
            if (go != null) Destroy(go);

        slotInstances.Clear();
        itemNames.Clear();
        itemIcons.Clear();
    }
}
