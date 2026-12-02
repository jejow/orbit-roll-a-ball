using UnityEngine;
using UnityEngine.InputSystem;

namespace OrbitRoll
{
    [RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
    public sealed class RollPlayer : MonoBehaviour
    {
        [SerializeField] private ArenaRound round;
        [SerializeField, Min(0.1f)] private float acceleration = 19f;
        [SerializeField, Min(0.1f)] private float maximumSpeed = 6.6f;
        [SerializeField, Min(0.1f)] private float braking = 13f;

        private Rigidbody body;
        private Vector2 movement;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void OnMove(InputValue value)
        {
            movement = Vector2.ClampMagnitude(value.Get<Vector2>(), 1f);
        }

        public void OnRestart(InputValue value)
        {
            if (value.isPressed)
                round.Restart();
        }

        private void FixedUpdate()
        {
            if (!round.AllowsMovement)
                return;

            Vector3 velocity = body.linearVelocity;
            Vector3 planar = Vector3.ClampMagnitude(new Vector3(velocity.x, 0f, velocity.z), maximumSpeed);
            bool moving = movement.sqrMagnitude > 0.01f;
            if (!moving)
                planar = Vector3.MoveTowards(planar, Vector3.zero, braking * Time.fixedDeltaTime);

            body.linearVelocity = new Vector3(planar.x, velocity.y, planar.z);
            if (!moving)
                return;

            round.Begin();
            body.AddForce(new Vector3(movement.x, 0f, movement.y) * acceleration,
                ForceMode.Acceleration);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Pickup") && other.TryGetComponent(out OrbitPickup pickup))
                round.Collect(pickup);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.collider.TryGetComponent<OrbitPursuer>(out _))
                round.Caught();
        }

        public void Stop()
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
    }
}
