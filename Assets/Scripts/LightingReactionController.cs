using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VegasPinball
{
    public class LightingReactionController : MonoBehaviour
    {
        private readonly List<Light> reactiveLights = new List<Light>();

        public void RegisterReactiveLight(Light lightSource)
        {
            if (lightSource != null && !reactiveLights.Contains(lightSource))
                reactiveLights.Add(lightSource);
        }

        public void PulseAll(float duration)
        {
            StartCoroutine(PulseRoutine(duration));
        }

        private IEnumerator PulseRoutine(float duration)
        {
            float elapsed = 0f;
            var baseIntensities = new float[reactiveLights.Count];

            for (int i = 0; i < reactiveLights.Count; i++)
                baseIntensities[i] = reactiveLights[i].intensity;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float flash = 1f + Mathf.Sin(elapsed * 28f) * 0.5f;

                for (int i = 0; i < reactiveLights.Count; i++)
                {
                    if (reactiveLights[i] != null)
                        reactiveLights[i].intensity = baseIntensities[i] * (1.2f + flash);
                }

                yield return null;
            }

            for (int i = 0; i < reactiveLights.Count; i++)
            {
                if (reactiveLights[i] != null)
                    reactiveLights[i].intensity = baseIntensities[i];
            }
        }
    }
}
