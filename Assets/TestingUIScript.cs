using UnityEngine;

public class TestingUIScript : MonoBehaviour {
    public InventoryView inventoryView;
    public Inventory inventory;
    public InventoryItemDefinition item;

    // Start is called before the first frame update
    void Start() {

    }

    // Update is called once per frame
    void Update() {
        if (Input.GetKeyDown(KeyCode.K)) {
            Debug.Log(inventory.HasItem(item));
        }
        if (Input.GetKeyDown(KeyCode.L)) {
            inventory.RemoveItem(item);
        }
        if (Input.GetKeyDown(KeyCode.N)) {
            inventoryView.AddEmptyInventoryItemSlot();
            inventoryView.UpdateInventoryView();
        }

        if (Input.GetKeyDown(KeyCode.M)) {
            inventoryView.RemoveEmptyInventoryItemSlot();
            inventoryView.UpdateInventoryView();
        }
    }
}
