using System;
using UnityEngine;

[CreateAssetMenu]
public class IntVariable : ScriptableObject {
    public event Action<IntVariable> OnChange;

    [SerializeField] private int StoredValue = 0;
    
    // change value by given input
    public void ChangeValueBy(int Value) { 
        SetNewValue(StoredValue + Value);
    }

    // change value to given input
    public void ChangeValueTo(int Value) { 
        SetNewValue(Value);
    }

    public int GetValue() { // returns value to caller
        return StoredValue;
    }

    // set new value and notify listeners
    private void SetNewValue(int NewValue) { 
        // check if value changed
        if (StoredValue == NewValue) return; 

        StoredValue = NewValue;
        OnChange?.Invoke(this);
    }

// remember var when entering play mode and returning the value on exit
#if UNITY_EDITOR 
    [SerializeField][HideInInspector] private int CashedValue;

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
