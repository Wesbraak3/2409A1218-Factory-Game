using ButtonPuzzle;
using CameraActions;
using System.Collections.Generic;
using UnityEngine;

namespace LostGameManager {
    public class GameManager : MonoBehaviour {
        private enum GameState { ACT1, ACT2, ACT3, CLEARED, CUSTOM };
        [SerializeField] private GameState state;
        [Space(10)]
        //player
        [SerializeField] private GameObject player;
        [SerializeField] private CameraShake cameraShakeScript;
        [SerializeField] private Animator uiManager;

        [Space(10)]
        //Act 1
        [SerializeField] private SwippertySwappertyPuzzle slidingDoorPuzzle;
        [SerializeField] private Animator slidingDoorAnimation;
        [Space(10)]
        //Act 2
        [SerializeField] private BeamMachine beamMachine;
        [SerializeField] private List<GameObject> relayStations = new List<GameObject>();
        [SerializeField] private List<int> relayStationsTimers = new List<int>();

        [Space(10)]
        //Act 3
        [SerializeField] private GameObject fallingRocks_01;
        [SerializeField] private Animator blockagingRock;

        [SerializeField] private BigMachine bigMachine;
        [SerializeField] private Animator resqueShip;


        private void Start() {
            //StartCoroutine(cameraShakeScript.StartCameraShake(10f, 0.1f));
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            switch (state) {
                case GameState.ACT1:
                    break;
                case GameState.ACT2:
                    break;
                case GameState.ACT3:
                    break;
                case GameState.CLEARED:
                    break;
                case GameState.CUSTOM:
                    break;
            }
        }

        private void Update() {
            if (Input.GetMouseButtonDown(0)) {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
            }

            if (Input.GetKeyDown(KeyCode.Escape)) {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
        }
        

        /// <summary>: ACT 1
        /// 
        /// </summary>
        public void TurnSlidingDoorPowerOn() => slidingDoorPuzzle.TurnPowerOnForParts();

        /// <summary>: ACT 2
        /// 
        /// </summary>

        public void PowerUpFinalState() {
            Invoke("playAnimationFromRelay01", relayStationsTimers[0]);
            Invoke("playAnimationFromRelay02", relayStationsTimers[1]);
            Invoke("playAnimationFromRelay03", relayStationsTimers[2]);
            Invoke("CloseSlidingDoor", relayStationsTimers[2]);
            Invoke("playAnimationFromRelay04", relayStationsTimers[3]);
            Invoke("PowerUpBigMachine", relayStationsTimers[3]);
        }

        private void playAnimationFromRelay01() => relayStations[0].GetComponent<Animator>().Play("TurnOn");
        private void playAnimationFromRelay02() => relayStations[1].GetComponent<Animator>().Play("TurnOn");
        private void playAnimationFromRelay03() => relayStations[2].GetComponent<Animator>().Play("TurnOn");
        private void playAnimationFromRelay04() => relayStations[3].GetComponent<Animator>().Play("TurnOn");

        private void CloseSlidingDoor() => slidingDoorAnimation.Play("Close");

        /// <summary>: ACT 3
        /// 
        /// </summary>
        
        private void PowerUpBigMachine() {
            StartQuake(10f, 0.1f);
            bigMachine.PowerUp();

            blockagingRock.Play("RockFalling");
            fallingRocks_01.SetActive(true);
        }

        private void StartQuake(float duration, float magnitute ) => StartCoroutine(cameraShakeScript.StartCameraShake(duration, magnitute));
    
        public void Ending() {
            resqueShip.Play("ShipMovingCloser");
            slidingDoorAnimation.Play("Open");
            Invoke("FadeToBlack", 10);
        }

        private void FadeToBlack() => uiManager.Play("FadeToBlack");
    }
}