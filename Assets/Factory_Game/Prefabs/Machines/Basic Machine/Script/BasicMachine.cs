using UnityEngine;
/// <summary>
/// Main logic for the basic machine
/// inputs:
/// - Yarnspinner system for dialogue
/// - player inventory to check for machine core
/// 
/// the machine needs an animator with an animation named Startup
/// </summary>


class BasicMachine : MonoBehaviour {
    // Machine States
    private enum States { Idle, MissingCore, Running};
    [SerializeField] private States currentState;

    // Machine parts & animations 
    [SerializeField] private GameObject core;
    private Animator animator;

    [Space(10)]
    // Inventory to check
    [SerializeField] private Inventory playerInventory;
    public InventoryItemDefinition item;


    // Dialog System
    [Tooltip("Dialogue system with yarnhandler script")]
    [SerializeField] private YarnDialogHandler yarnSpinnerSystem;
    private string playYarnNode;

    void Start() {
        animator = GetComponent<Animator>();
        if (currentState == States.MissingCore) core.SetActive(false);
    }

    public void CheckMachineState() {
        switch (currentState) {
            case States.MissingCore:
                if (playerInventory.HasItem(item)) {
                    playerInventory.RemoveItem(item);
                    playYarnNode = "BasicMachinePlaceCore";
                    StartMachine();
                }
                else playYarnNode = "BasicMachineQuest";
                break;
            case States.Idle:
                playYarnNode = "BasicMachineActive";
                StartMachine();
                break;
            default:
                playYarnNode = "BasicMachineActive";
                break;
        }

        yarnSpinnerSystem.RunYarnDialogNode(playYarnNode);
    }

    private void StartMachine() {
        core.SetActive(true);
        currentState = States.Running;
        animator.Play("Startup");
    }

    public string GetState() => currentState.ToString();
}