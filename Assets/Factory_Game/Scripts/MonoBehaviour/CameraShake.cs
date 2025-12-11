using System.Collections;
using UnityEngine;

namespace CameraActions {
    public class CameraShake : MonoBehaviour {
        public IEnumerator StartCameraShake(float duration, float magnitude) {
            Vector3 originalPosition = transform.localPosition;
            float timeElapsed = 0f;

            while (timeElapsed < duration) {
                float x = Random.Range(-1f, 1f) * magnitude;
                float y = Random.Range(-1f, 1f) * magnitude;

                transform.localPosition = new Vector3(x, y, originalPosition.z);

                timeElapsed += Time.deltaTime;

                yield return null;
            }

            transform.localPosition = originalPosition;
        }
    }
}