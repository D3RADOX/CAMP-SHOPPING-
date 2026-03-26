using UnityEngine;

namespace VegasPinball
{
    public class HitParticleEmitter : MonoBehaviour
    {
        public Color Tint = Color.cyan;

        private ParticleSystem particles;

        private void Awake()
        {
            particles = gameObject.AddComponent<ParticleSystem>();

            var main = particles.main;
            main.startLifetime = 0.25f;
            main.startSpeed = 6f;
            main.startSize = 0.18f;
            main.startColor = Tint;
            main.maxParticles = 40;

            var emission = particles.emission;
            emission.rateOverTime = 0;

            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.15f;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.rigidbody != null)
                particles.Emit(14);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<BallController>() != null)
                particles.Emit(16);
        }
    }
}
