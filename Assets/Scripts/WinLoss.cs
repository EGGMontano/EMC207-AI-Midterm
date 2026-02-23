using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WinLoss : MonoBehaviour
{
    public GameObject player; // Reference to the player GameObject

    void Update()
    {
        // Check if there are no enemies left
        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            ShowWinCanvas();
        }
    }

    private void ShowWinCanvas()
    {
        Debug.Log("You Win");
    }
}