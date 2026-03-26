using UnityEngine;

namespace VegasPinball
{
    public class DrainZone : MonoBehaviour
    {
        public int ScorePenalty;

        private ScoreManager scoreManager;
        private LightingReactionController lightingController;

        public void Setup(ScoreManager score, LightingReactionController lighting)
        {
            scoreManager = score;
            lightingController = lighting;
        }

        private void OnTriggerEnter(Collider other)
        {
            BallController ball = other.GetComponent<BallController>();
            if (ball == null) return;

            if (ScorePenalty > 0)
                scoreManager?.AddScore(-ScorePenalty);

            lightingController?.PulseAll(0.5f);
            ball.ResetBall();
        }
    }
}
