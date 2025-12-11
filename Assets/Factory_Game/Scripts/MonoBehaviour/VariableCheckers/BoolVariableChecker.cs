using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BoolVariableChecker : MonoBehaviour {
    public enum Operators { EQUAL, NOT_EQUAL };

    [SerializeField] private BoolVariable VariableToCheck;

    [Serializable] 
    class Comparison {
        [SerializeField] private Operators SelectedOperator;
        [SerializeField] private bool CompareWith;

        [Space(5)]
        [SerializeField] private UnityEvent Match;

        public bool CompareVariable(BoolVariable VariableToCheck) {
            bool Value = VariableToCheck.GetValue();
            bool Matches = false;

            switch (SelectedOperator) {
                case Operators.EQUAL: 
                    Matches = Value == CompareWith; 
                    break;
                case Operators.NOT_EQUAL: 
                    Matches = Value != CompareWith; 
                    break;
            }

            if (Matches) Match?.Invoke();

            return Matches;
        }
    }

    [SerializeField] private List<Comparison> ComparisonList;
    [Space(10)]
    
    [SerializeField] private UnityEvent NoMatch;

    public void CheckVariable() {
        if (VariableToCheck is null) Debug.LogWarning("No variable set!");
        
        else {
            foreach (Comparison comparison in ComparisonList) {
                if (comparison.CompareVariable(VariableToCheck)) return;
            }
        }

        NoMatch?.Invoke();
    }
}