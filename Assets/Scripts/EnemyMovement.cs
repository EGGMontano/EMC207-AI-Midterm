using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform Player;               // Reference to the player's transform
    public GameObject MinionPrefab;        // Reference to the minion prefab
    public int MinionsCount = 0;           // Counts how many minions the enemy has
    public float UpdateSpeed = 0.1f;       // Updates the path based on the target

    private NavMeshAgent agent;            // NavMeshAgent component for pathfinding

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        InvokeRepeating("UpdatePath", 0, UpdateSpeed);
    }

    private void UpdatePath()
    {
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
        // For collecting, we instantiate a new minion at the enemy's position
        if (MinionPrefab != null)
        {
            Vector3 spawnPosition = transform.position + new Vector3(0, 0.5f, 0); // Adjust height if necessary
            GameObject newMinion = Instantiate(MinionPrefab, spawnPosition, Quaternion.identity);
            MinionsCount++; // Increment the enemy's minion count
            //Debug.Log("Collected a minion! Current count: " + MinionsCount);
        }
        else
        {
            //Debug.LogError("MinionPrefab is not assigned.");
        }
    }

    void Hunt()
    {
        // Move towards the player
        agent.SetDestination(Player.position);
        //Debug.Log("Hunting the player...");
    }

    //void OnCollisionEnter(Collision collision)
    //{
    //    if (collision.gameObject.CompareTag("Player"))
    //    {
    //        Debug.Log("Game Over!");
    //    }
    //}

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Destroy the enemy game object
            Destroy(gameObject);
            Debug.Log("Enemy destroyed upon player collision!");
        }
    }
}