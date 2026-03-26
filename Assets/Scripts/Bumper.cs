using UnityEngine;

namespace VegasPinball
{
    [RequireComponent(typeof(Collider))]
    public class Bumper : MonoBehaviour
    {
        public int ScoreValue = 100;
        public float HitForce = 12f;

        private ScoreManager scoreManager;
        private LightingReactionController lightingController;

        public void Setup(ScoreManager score, LightingReactionController lighting)
        {
            scoreManager = score;
            lightingController = lighting;
        }

        private void OnCollisionEnter(Collision collision)
        {
            Rigidbody ball = collision.rigidbody;
            if (ball == null) return;

            Vector3 forceDirection = (ball.position - transform.position).normalized;
            ball.AddForce(forceDirection * HitForce, ForceMode.Impulse);

            scoreManager?.AddScore(ScoreValue);
            lightingController?.PulseAll(0.3f);
        }
    }
}
