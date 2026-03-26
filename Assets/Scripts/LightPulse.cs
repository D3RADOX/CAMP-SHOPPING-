using UnityEngine;

namespace VegasPinball
{
    [RequireComponent(typeof(Light))]
    public class LightPulse : MonoBehaviour
    {
        public float BaseIntensity = 3f;
        public float PulseIntensity = 6f;
        public float PulseSpeed = 2f;

        private Light controlledLight;

        private void Awake()
        {
            controlledLight = GetComponent<Light>();
        }

        private void Update()
        {
            float waveform = (Mathf.Sin(Time.time * PulseSpeed) + 1f) * 0.5f;
            controlledLight.intensity = Mathf.Lerp(BaseIntensity, PulseIntensity, waveform);
        }
    }
}
