using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject player; // Reference to the player GameObject
    public GameObject youLoseCanvas; // Reference to the You Lose Canvas
    public GameObject youWinCanvas; // Reference to the You Win Canvas

    void Update()
    {
        // Check if there are no enemies left
        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            ShowWinCanvas();
        }
        else
        {
            ShowLoseCanvas();
        }
    }

    private void ShowLoseCanvas()
    {
        Debug.Log("You Lose");
    }

    private void ShowWinCanvas()
    {
        Debug.Log("You Win");
    }
}