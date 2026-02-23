using UnityEngine;

public class Minions : MonoBehaviour
{
    private MeshRenderer meshRenderer;

    void Start()
    {
        // Get the MeshRenderer component for color changes
        meshRenderer = GetComponent<MeshRenderer>();
    }

    void OnCollisionEnter(Collision collision)
    {
        // Check if the collider belongs to the Player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Change the minion color to green
            meshRenderer.material.color = Color.green;
        }
        // Check if the collider belongs to the Enemy
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            // Change the minion color to red
            meshRenderer.material.color = Color.red;
        }
    }
}