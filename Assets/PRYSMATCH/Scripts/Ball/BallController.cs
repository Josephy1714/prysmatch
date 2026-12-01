using UnityEngine;

namespace Prysmatch.Ball
{
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public sealed class BallController : MonoBehaviour
    {
        [SerializeField] private float maxKickImpulse = 19f;
        [SerializeField] private float liftFactor = 0.18f;
        [SerializeField] private float spinFactor = 0.08f;

        private Rigidbody body;
        private Transform possessionAnchor;
        public Rigidbody Body => body;
        public bool IsPossessed => possessionAnchor != null;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.mass = 0.43f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        private void FixedUpdate()
        {
            if (possessionAnchor != null)
            {
                body.MovePosition(possessionAnchor.position);
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
        }

        public bool Acquire(Transform anchor)
        {
            if (anchor == null || IsPossessed) return false;
            possessionAnchor = anchor;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;
            return true;
        }

        public void Release()
        {
            if (!IsPossessed) return;
            possessionAnchor = null;
            body.isKinematic = false;
        }

        public void Kick(Vector3 direction, float power, float lift = 0f, Vector3 spin = default)
        {
            if (direction.sqrMagnitude < 0.001f) return;
            Release();
            float strength = Mathf.Clamp01(power) * maxKickImpulse;
            Vector3 impulse = direction.normalized * strength;
            impulse.y += Mathf.Clamp01(lift) * maxKickImpulse * liftFactor;
            body.AddForce(impulse, ForceMode.Impulse);
            if (spin.sqrMagnitude > 0f) body.AddTorque(spin * spinFactor, ForceMode.Impulse);
        }

        public void ResetBall(Vector3 position)
        {
            Release();
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.position = position;
        }
    }
}
