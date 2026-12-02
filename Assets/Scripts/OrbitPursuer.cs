using UnityEngine;
using UnityEngine.AI;

namespace OrbitRoll
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class OrbitPursuer : MonoBehaviour
    {
        [SerializeField] private Transform target;
        private NavMeshAgent agent;
        private bool chasing;
        private float repathAt;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        private void Start()
        {
            // The scene's NavMeshSurface registers its baked data during OnEnable.
            agent.enabled = true;
        }

        private void Update()
        {
            if (!chasing || Time.time < repathAt || !agent.isOnNavMesh)
                return;

            if (NavMesh.SamplePosition(target.position, out NavMeshHit hit, 1.5f, agent.areaMask))
                agent.SetDestination(hit.position);

            repathAt = Time.time + 0.12f;
        }

        public void StartChasing()
        {
            chasing = true;
        }

        public void StopChasing()
        {
            chasing = false;
            if (agent.isOnNavMesh)
                agent.isStopped = true;
        }
    }
}
