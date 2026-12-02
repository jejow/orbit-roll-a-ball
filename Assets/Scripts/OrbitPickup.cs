using UnityEngine;

namespace OrbitRoll
{
    public sealed class OrbitPickup : MonoBehaviour
    {
        [SerializeField] private Transform crystal;
        private Vector3 restPosition;
        private float phase;

        private void Awake()
        {
            restPosition = crystal.localPosition;
            phase = transform.position.x + transform.position.z;
        }

        private void Update()
        {
            crystal.Rotate(0f, 95f * Time.deltaTime, 0f, Space.World);
            crystal.localPosition = restPosition + Vector3.up * (Mathf.Sin(Time.time * 3f + phase) * 0.11f);
        }
    }
}
