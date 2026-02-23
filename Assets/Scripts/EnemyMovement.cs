using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform Player;       // Reference to the player's transform
    public Transform Minions;      // Reference to the minions' parent or another appropriate object
    public int MinionsCount = 0;   // Counts how many minions the enemy has
    public float UpdateSpeed = 0.1f; // Updates the path based on the target

    private NavMeshAgent agent;    // NavMeshAgent component for pathfinding

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        InvokeRepeating("UpdatePath", 0, UpdateSpeed);
    }

    private void UpdatePath()
    {
        // Get the player's minion count (Assuming the player has a method or property to get this)
        int playerMinionsCount = Player.GetComponent<PlayerMinionHandler>().MinionCount;

        if (MinionsCount > playerMinionsCount) // Check if enemies have more minions than the player
        {
            Hunt();
        }
        else
        {
            Collect();
        }
    }

    void Collect()
    {
        // Find the nearest minion (Assuming Minions is a parent object with child minions)
        if (Minions.childCount > 0)
        {
            Transform closestMinion = GetClosestMinion();
            agent.SetDestination(closestMinion.position);
            Debug.Log("Collecting more minions...");

            // Logic to collect minions
            // For example, destroy the minion or disable it from being collected
            Destroy(closestMinion.gameObject);
            MinionsCount++; // Increment the enemy's minion count
        }
    }

    void Hunt()
    {
        // Move towards the player
        agent.SetDestination(Player.position);
        Debug.Log("Hunting the player...");
    }

    Transform GetClosestMinion()
    {
        Transform closest = null;
        float closestDistance = Mathf.Infinity;

        // Iterate through the child objects to find the closest minion
        foreach (Transform minion in Minions)
        {
            float distance = Vector3.Distance(transform.position, minion.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = minion;
            }
        }

        return closest;
    }
}
