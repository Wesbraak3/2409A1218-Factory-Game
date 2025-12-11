using UnityEngine;
using UnityEngine.Events;

public class EventTrigger : MonoBehaviour {
    public bool DoOnce = false;
    private bool DidOnce = false;

    public UnityEvent onTriggerEnterEvent;
    public UnityEvent onTriggerStayEvent;
    public UnityEvent onTriggerExitEvent;

    void OnTriggerEnter(Collider other) {
        if (!enabled || DoOnce && DidOnce) return;

        onTriggerEnterEvent?.Invoke();
        DidOnce = true;
    }
    void OnTriggerStay(Collider other) {
        if (!enabled || DoOnce && DidOnce) return;

        onTriggerStayEvent?.Invoke();
        DidOnce = true;
    }
    void OnTriggerExit(Collider other) {
        if (!enabled || DoOnce && DidOnce) return;
        onTriggerExitEvent?.Invoke();
        DidOnce = true;
    }
}
