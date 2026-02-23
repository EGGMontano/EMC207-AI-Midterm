using UnityEngine;

public class PlayerMinionHandler : MonoBehaviour
{
    public int MinionCount { get; private set; } = 0; // Number of minions currently controlled by the player
    public void AddMinions(int amount)
    {
        MinionCount += amount;
        //Debug.Log("Minions added. Current count: " + MinionCount);
    }
}