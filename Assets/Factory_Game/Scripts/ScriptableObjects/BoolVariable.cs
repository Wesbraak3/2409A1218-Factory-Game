using System;
using UnityEngine;

[CreateAssetMenu]
public class BoolVariable : ScriptableObject {
    public event Action<BoolVariable> OnChange;

    [SerializeField]
    private bool StoredValue = false;

    // Flip the bool on input
    public void FlipValue() {
        StoredValue = !StoredValue;
    }

    // change value to given input
    public void ChangeValueTo(bool Value) {
        SetNewValue(Value);
    }

    // returns value to caller
    public bool GetValue() {
        return StoredValue;
    }

    // set new value and notify listeners
    private void SetNewValue(bool NewValue) {
        // check if value changed
        if (StoredValue == NewValue) return;

        StoredValue = NewValue;
        OnChange?.Invoke(this);
    }

// remember var when entering play mode and returning the value on exit
#if UNITY_EDITOR
    [SerializeField][HideInInspector] private bool CashedValue;

    void OnEnable() {
        UnityEditor.EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        UnityEditor.EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private void OnDisable() {
        UnityEditor.EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
    }

    private void OnPlayModeStateChanged(UnityEditor.PlayModeStateChange state) {
        switch (state) {
            case UnityEditor.PlayModeStateChange.ExitingEditMode: CashedValue = StoredValue; break;
            case UnityEditor.PlayModeStateChange.EnteredEditMode: StoredValue = CashedValue; break;
        }
    }

    private void OnValidate() {
        if (Application.isPlaying) OnChange?.Invoke(this);
    }
#endif
}

