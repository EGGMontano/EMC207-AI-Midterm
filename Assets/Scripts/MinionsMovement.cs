using UnityEngine;
using UnityEngine.AI;

public class MinionsMovement : MonoBehaviour
{
    public NavMeshAgent MinionsAgent;

    private void Start()
    {
        MinionsAgent = GetComponent<NavMeshAgent>();
    }
}
