using UnityEngine;
using UnityEngine.Events;
using Yarn.Unity;

public class Interaction: MonoBehaviour, IInteractable {
    public string _promt;
    public string InteractionPrompt => _promt;

    [Space(10)]
    public UnityEvent onInteractionEvent;

    public bool addToInventory = false;
    public Inventory inventory;
    public InventoryItemDefinition item;
    public Animator uiManager;

    private void Start() {
        if (addToInventory) {
            if (inventory == null) {
                Debug.Log("please fill in inventory");
            }
            if (item == null) {
                Debug.Log("please fill in item");
            }
        }
    }

    public bool Interact(Interactor interactor) {
        if (addToInventory) {
            inventory.AddItem(item);
            uiManager.SetBool("ShowInventory", true);
        }

        onInteractionEvent?.Invoke();
        return true;
    }
}