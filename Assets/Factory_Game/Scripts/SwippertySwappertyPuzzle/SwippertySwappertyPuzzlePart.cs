using UnityEngine;

namespace ButtonPuzzle {
    public class SwippertySwappertyPuzzlePart : MonoBehaviour {

        [SerializeField] private bool hasPower = true;
        
        private enum States { Green, Red };
        [SerializeField] private States state;

        private SwippertySwappertyPuzzle puzzleMaster;

        [SerializeField] private GameObject bulb;
        private Material material;
        private Light lightSource;

        private void Awake() {
            SetUp();
        }

        private void OnEnable() {
            SetUp();
        }

        private void SetUp() {
            lightSource = bulb.GetComponent<Light>();
            material = bulb.GetComponent<Renderer>().material;
            Transform parentTransform = transform.parent;
            puzzleMaster = parentTransform.GetComponent<SwippertySwappertyPuzzle>();

            if (!hasPower) {
                TurnPowerOff();
                return;
            }

            switch (state) { 
                case States.Green:
                    TurnOn();
                    break;
                case States.Red:
                    TurnOff();
                    break;
            }
        }

        public void OnButtonPressed() {
            if (hasPower) puzzleMaster.ChangeState(this);
            else {
                puzzleMaster.PlayYarnNode("noPowerSuplied");
            }
        }

        public void ChangeState() {
            Debug.Log("Flipped state");

            switch (state) {
                case States.Green:
                    TurnOff();
                    break;
                case States.Red:
                    TurnOn();
                    break;
            }
        }

        public void TurnPowerOff() {
            ControlColorAndLight(Color.grey);
            hasPower = false;
        }

        public void TurnPowerOn() {
            switch (state) {
                case States.Green:
                    TurnOn();
                    break;
                case States.Red:
                    TurnOff();
                    break;
            }

            hasPower = true;
        }

        private void TurnOff() {
            //dialog
            state = States.Red;
            ControlColorAndLight(Color.red);
        }

        private void TurnOn() {
            //dialog
            state = States.Green;
            ControlColorAndLight(Color.green);
        }

        private void ControlColorAndLight(Color color) {
            material.SetColor("_EmissionColor", color);
            lightSource.color = color;
        }

        public string GetState() => state.ToString();
        public void RemoveInteraction() => Destroy(gameObject.GetComponent<Interaction>());
    }
}