using UnityEngine;
using UnityEngine.AI;

public class Minion : MonoBehaviour
{
    private MeshRenderer meshRenderer;
    private NavMeshAgent navMeshAgent;
    private Transform target; // The target to follow

    private float wanderRadius = 50f; // Radius for wandering

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        Wander(); // Start wandering
    }

    void Update()
    {
        // If the target exists, follow the target
        if (target != null)
        {
            navMeshAgent.SetDestination(target.position);
        }
        else
        {
            // Check if the minion has reached its destination
            if (navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
            {
                Wander(); // Wander to a new point
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //Debug.Log("Player hit minion!");
            meshRenderer.material.color = Color.green;
            target = collision.transform; // Set the target to follow
            navMeshAgent.SetDestination(target.position); // Start following
        }
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            //Debug.Log("Enemy hit minion!");
            meshRenderer.material.color = Color.red;
            target = collision.transform; // Set the target to follow
            navMeshAgent.SetDestination(target.position); // Start following
        }
    }

    private void Wander()
    {
        // Generate a random point within the specified radius
        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
        randomDirection += transform.position; // Offset by the minion's current position

        NavMeshHit hit;
        // Check if the random point is on the NavMesh
        if (NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, NavMesh.AllAreas))
        {
            navMeshAgent.SetDestination(hit.position); // Move to the random point
        }
    }
}