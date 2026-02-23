using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject Player; 
    public GameObject youLose;
    public GameObject youWin;

    void Update()
    {
        CheckGameStatus();
    }

    private void CheckGameStatus()
    {
        // Check if player is destroyed
        if (Player == null)
        {
            ShowLoseCanvas();
        }

        // Check if there are no enemies left
        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            ShowWinCanvas();
        }
    }

    private void ShowLoseCanvas()
    {
        youLose.SetActive(true);  // Show You Lose Canvas
        Time.timeScale = 0; // Optionally pause the game
    }

    private void ShowWinCanvas()
    {
        youWin.SetActive(true); // Show You Win Canvas
        Time.timeScale = 0; // Optionally pause the game
    }
}
