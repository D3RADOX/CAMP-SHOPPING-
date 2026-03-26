using UnityEngine;

namespace VegasPinball
{
    public class BallController : MonoBehaviour
    {
        public Vector3 ResetPosition { get; set; }
        public float TableOutBoundsY { get; set; } = -3f;

        private Rigidbody rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            if (transform.position.y < TableOutBoundsY || Input.GetKeyDown(KeyCode.R))
            {
                ResetBall();
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                LaunchImpulse();
            }
        }

        public void ResetBall()
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.position = ResetPosition;
        }

        private void LaunchImpulse()
        {
            rb.AddForce(new Vector3(-2f, 0f, 20f), ForceMode.Impulse);
        }
    }
}
