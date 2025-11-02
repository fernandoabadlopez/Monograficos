using UnityEngine;
using UnityEngine.AI;

public class AgentMover : MonoBehaviour
{
    public Transform target;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // Forzar que el agente esté en la NavMesh
        NavMeshHit hit;
        if (NavMesh.SamplePosition(transform.position, out hit, 5.0f, NavMesh.AllAreas))
        {
            agent.Warp(hit.position); // Teletransporta el agente a la NavMesh
        }
    }

    void Update()
    {
        if (target != null)
        {
            NavMeshHit hit;
            // Solo establecer destino si el objetivo está en la NavMesh
            if (NavMesh.SamplePosition(target.position, out hit, 5.0f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
        }
    }
}
