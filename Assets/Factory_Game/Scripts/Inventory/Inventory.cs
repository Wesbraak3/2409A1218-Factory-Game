using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour {
    public int numberOfSlots = 2;
    private List<InventoryItemDefinition> items = new List<InventoryItemDefinition>();

    public delegate void InventoryChanged();
    public event InventoryChanged OnInventoryChanged;
    public Animator uiManager;

    void Start() {
        while (items.Count < numberOfSlots) items.Add(null);
    }

    public InventoryItemDefinition GetItem(int index) => items[index];

    public void AddInventoryItem(InventoryItemDefinition item) {
        RemoveInventoryItem(item);

        for (int i = 0; i < items.Count; i++) {
            if (items[i] == null) {
                items[i] = item;
                OnInventoryChanged?.Invoke();
                break;
            }
        }
    }

    public void RemoveInventoryItem(InventoryItemDefinition item) {
        for (int i = 0; i < items.Count; i++) {
            if (items[i] != null && items[i] == item) {
                items[i] = null;
                OnInventoryChanged?.Invoke();
                break;
            }
        }
    }

    // public bool HasItem(InventoryItemDefinition itemToCheck) {
    //     foreach (var item in items) {
    //         if (itemToCheck == item) return true;
    //     }
    //     return false;
    // }

    public bool HasItem(InventoryItemDefinition itemToCheck) {
        foreach (var item in items) {
            if (item != null && item == itemToCheck) {
                return true;
            }
        }
        return false;
    }

    public void AddItem(InventoryItemDefinition item) => AddInventoryItem(item);
    public void RemoveItem(InventoryItemDefinition item) {
        RemoveInventoryItem(item);

        uiManager.SetBool("ShowInventory", false);
    }
        public int GetItemCount() => items.Count;
}