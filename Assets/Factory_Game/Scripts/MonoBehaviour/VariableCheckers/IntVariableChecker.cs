using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class IntVariableChecker : MonoBehaviour {
    public enum Operators { EQUAL, NOT_EQUAL, LESS_THAN, GREATER_THAN, LESS_THAN_EQUAL, GREATER_THAN_EQUAL };

    [SerializeField] private IntVariable VariableToCheck;
    [SerializeField] private bool CheckVarOnChange = true;
    [SerializeField] private bool CheckVarOnEnable = true;

    [Serializable] 
    class Comparison {
        [SerializeField] private Operators SelectedOperator;
        [SerializeField] private int CompareWith;

        [Space(5)]
        [SerializeField] private UnityEvent Match;

        public bool CompareVariable(IntVariable VariableToCheck) {
            int Value = VariableToCheck.GetValue();
            bool Match = false;

            switch (SelectedOperator) {
                case Operators.EQUAL: 
                    Match = Value == CompareWith; 
                    break;
                case Operators.NOT_EQUAL: 
                    Match = Value != CompareWith; 
                    break;
                case Operators.LESS_THAN: 
                    Match = Value < CompareWith; 
                    break;
                case Operators.GREATER_THAN: 
                    Match = Value > CompareWith; 
                    break;
                case Operators.LESS_THAN_EQUAL: 
                    Match = Value <= CompareWith; 
                    break;
                case Operators.GREATER_THAN_EQUAL: 
                    Match = Value >= CompareWith; 
                    break;
            }

            if (Match) this.Match?.Invoke();

            return Match;
        }
    }

    [SerializeField] private List<Comparison> ComparisonList;
    [Space(10)]
    
    [SerializeField] private UnityEvent NoMatch;

    // Compare variable
    public void CheckVariable(IntVariable VariableToCheck) {
        if (VariableToCheck is null) Debug.LogWarning("No variable set!");
        
        else {
            foreach (Comparison comparison in ComparisonList) {
                if (comparison.CompareVariable(VariableToCheck)) return;
            }
        }

        NoMatch?.Invoke();
    }

    // subscribe on enable if box checked
    private void OnEnable() {
        if (CheckVarOnChange) VariableToCheck.OnChange += CheckVariable;
        if (CheckVarOnEnable) CheckVariable(VariableToCheck);
    }

    // unsubscribe on disable
    private void OnDisable() {
        VariableToCheck.OnChange -= CheckVariable;
    }
}