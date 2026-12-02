using UnityEngine;

namespace OrbitRoll
{
    [RequireComponent(typeof(Camera))]
    public sealed class ArenaCamera : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private Vector3 offset = new Vector3(0f, 18f, -13f);
        [SerializeField, Range(0f, 1f)] private float followAmount = 0.13f;

        private Camera view;
        private Vector3 velocity;

        private void Awake()
        {
            view = GetComponent<Camera>();
            transform.SetPositionAndRotation(TargetPosition(), Quaternion.LookRotation(-offset));
        }

        private void LateUpdate()
        {
            view.orthographicSize = Mathf.Max(10f, 14.3f / view.aspect);
            transform.position = Vector3.SmoothDamp(transform.position, TargetPosition(), ref velocity, 0.18f);
        }

        private Vector3 TargetPosition()
        {
            Vector3 onGround = new Vector3(player.position.x, 0f, player.position.z);
            return offset + onGround * followAmount;
        }
    }
}
