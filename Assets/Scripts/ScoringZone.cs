using UnityEngine;

namespace VegasPinball
{
    [RequireComponent(typeof(Collider))]
    public class ScoringZone : MonoBehaviour
    {
        public int ScoreValue = 250;

        private ScoreManager scoreManager;
        private LightingReactionController lightingController;

        public void Setup(ScoreManager score, LightingReactionController lighting)
        {
            scoreManager = score;
            lightingController = lighting;

            Collider col = GetComponent<Collider>();
            col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Pinball") && other.GetComponent<BallController>() == null)
                return;

            scoreManager?.AddScore(ScoreValue);
            lightingController?.PulseAll(0.2f);
        }
    }
}
