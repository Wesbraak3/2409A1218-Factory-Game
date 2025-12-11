using UnityEngine;
/// <summary>
/// Main logic for the beam machine
/// inputs:
/// - Yarnspinner system for dialogue
/// - player inventory to check for machine core
/// 
/// the machine needs an animator with an animation named Startup
/// </summary>


class BigMachine : MonoBehaviour {
    // Machine States
    private enum States { Idle, Running };
    [SerializeField] private States currentState;

    // Machine parts & animations 
    private Animator animator;
    [SerializeField] private GameObject beamOfLight;

    private void Start() {
        animator = this.GetComponent<Animator>();
    }

    public void PowerUp() {
        currentState = States.Running;
        animator.Play("Startup");
    }

    public void PowerDown() {
        currentState = States.Running;
        animator.Play("Shutdown");
    }

    public void IsRunning() => beamOfLight.SetActive(true);

    public string GetState() => currentState.ToString();
}