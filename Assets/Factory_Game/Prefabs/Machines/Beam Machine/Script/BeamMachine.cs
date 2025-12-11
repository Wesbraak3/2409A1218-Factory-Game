using UnityEngine;
/// <summary>
/// Main logic for the beam machine
/// inputs:
/// - Yarnspinner system for dialogue
/// - player inventory to check for machine core
/// 
/// the machine needs an animator with an animation named Startup
/// </summary>


class BeamMachine : MonoBehaviour {
    // Machine States
    private enum States { Idle, MissingLens, Running};
    [SerializeField] private States currentState;

    // Machine parts & animations 
    [SerializeField] private GameObject lens;
    private Animator animator;

    [Space(10)]
    // Inventory to check
    [SerializeField] private Inventory playerInventory;
    public InventoryItemDefinition item01;
    public InventoryItemDefinition item02;


    // Dialog System
    [Tooltip("Dialogue system with yarnhandler script")]
    [SerializeField] private YarnDialogHandler yarnSpinnerSystem;
    private string playYarnNode;

    void Start() {
        animator = GetComponent<Animator>();
        if (currentState == States.MissingLens) lens.SetActive(false);
    }

    public void CheckMachineState() {
        switch (currentState) {
            case States.MissingLens:
                if (playerInventory.HasItem(item01) && playerInventory.HasItem(item02)) {
                    playerInventory.RemoveItem(item01);
                    playerInventory.RemoveItem(item02);
                    playYarnNode = "BeamMachinePlaceLens";
                    StartMachine();
                }
                else playYarnNode = "BeamMachineQuest";
                break;
            case States.Idle:
                playYarnNode = "BeamMachineActive";
                StartMachine();
                break;
            default:
                playYarnNode = "BeamMachineActive";
                break;
        }

        yarnSpinnerSystem.RunYarnDialogNode(playYarnNode);
    }

    private void StartMachine() {
        lens.SetActive(true);
        currentState = States.Running;
        animator.Play("Startup");
    }

    public string GetState() => currentState.ToString();
}