using UnityEngine;

namespace VegasPinball
{
    public class FlipperController : MonoBehaviour
    {
        public bool IsLeftFlipper = true;
        public KeyCode Key = KeyCode.LeftArrow;
        public float RestAngle = -25f;
        public float ActiveAngle = 35f;
        public float RotationSpeed = 650f;

        private float currentAngle;

        private void Start()
        {
            currentAngle = RestAngle;
            ApplyAngle();
        }

        private void Update()
        {
            bool isPressed = Input.GetKey(Key);
            float target = isPressed ? ActiveAngle : RestAngle;
            currentAngle = Mathf.MoveTowards(currentAngle, target, RotationSpeed * Time.deltaTime);
            ApplyAngle();
        }

        private void ApplyAngle()
        {
            transform.localRotation = Quaternion.Euler(0f, currentAngle, 0f);
        }
    }
}
