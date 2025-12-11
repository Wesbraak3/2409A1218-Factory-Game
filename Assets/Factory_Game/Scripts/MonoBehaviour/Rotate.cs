using System.Collections;
using UnityEngine;

public class Rotator : MonoBehaviour {
    [SerializeField] private Vector3 RotationAxis = Vector3.up;

    public float RotateDegrees = 90f;
    public float RotationSpeed = 1f;

    public bool IsRotating = false;
    private float CurrentRotation;

    public GameObject objectToRotate;

    public void RotateObject() {
        if (!IsRotating) {

        }

        objectToRotate.transform.Rotate(RotationAxis, RotationSpeed * Time.deltaTime);

        
    }
}