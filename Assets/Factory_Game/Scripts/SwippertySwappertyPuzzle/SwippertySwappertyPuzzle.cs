using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// this is the puzzle master for the SwippertySwappertyPuzzle
///     the button puzzle where when you pres the button the onces next to it also swaps around the connectec buttons states
/// 
/// The way it works is by having the puzzle parts defined in an list where it checks witch button is pressed and changes the state of the connecting onces (index + & - 1)
/// after this step it checks if you solved the puzzle for the states all true, all false, or notsolved
/// you can connect the end of the list with the start to create a loop by changing the bool areButtonsLooping
/// </summary>

namespace ButtonPuzzle {
    public class SwippertySwappertyPuzzle : MonoBehaviour {
        public YarnDialogHandler yarnDialogHandler;

        private enum PuzzleTypes { Single, Right, Left, Both };
        [SerializeField] private PuzzleTypes selectedPuzzleType;
        private enum SolveStates { SolvedAllGreen, SolvedAllRed, NotSolved };
        [SerializeField] private SolveStates puzzleSolution;

        [SerializeField] private List<SwippertySwappertyPuzzlePart> puzzleParts = new List<SwippertySwappertyPuzzlePart>();
        private List<string> puzzlePartsStates = new List<string>();
        [SerializeField] private bool areButtonsLooping = false;

        [Space(10)]
        [Tooltip("Set this the the desired outcome the player needs top find. All on/ off")]
        public UnityEvent onSolve;

        private void Start() {
            foreach (var part in puzzleParts) puzzlePartsStates.Add(part.GetState());
            CheckStates();
        }

        public void ChangeState(SwippertySwappertyPuzzlePart part) {
            int index = puzzleParts.IndexOf(part);

            if (selectedPuzzleType == PuzzleTypes.Left
                || selectedPuzzleType == PuzzleTypes.Both) {
                if (index == 0) {
                    if (areButtonsLooping) ChangeState(puzzleParts[puzzleParts.Count - 1]);
                } 
                else ChangeState(index - 1);
            }

            ChangeState(index); 
            
            if (selectedPuzzleType == PuzzleTypes.Right
                || selectedPuzzleType == PuzzleTypes.Both) {
                if (index == puzzleParts.Count - 1) {
                    if (areButtonsLooping) ChangeState(0);
                }
                else ChangeState(index + 1);
            }

            CheckStates();
        }

        private void ChangeState(int index) {
            puzzleParts[index].ChangeState();
            puzzlePartsStates[index] = puzzleParts[index].GetState();
        }

        private void CheckStates() {
            SolveStates currentSolution = SolveStates.NotSolved;

            if (puzzlePartsStates.All(parts => parts == "Green")) currentSolution = SolveStates.SolvedAllGreen;
            else if (puzzlePartsStates.All(parts => parts == "red")) currentSolution = SolveStates.SolvedAllRed;
            
            Debug.Log(currentSolution);
            
            //Check if the puzzle is solved
            if (puzzleSolution == currentSolution) {
                foreach (var part in puzzleParts) part.RemoveInteraction();
                onSolve?.Invoke();
            }
        }

        public void TurnPowerOnForParts() {
            foreach (var part in puzzleParts) part.TurnPowerOn();
        }

        public void PlayYarnNode(string yarnNodeName) => yarnDialogHandler.RunYarnDialogNode(yarnNodeName);
    }
}