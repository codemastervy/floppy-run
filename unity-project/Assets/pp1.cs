using UnityEngine;
using TMPro;

public class pp1 : MonoBehaviour
{
    private bool isPaused = false;
    private bool canUnpause = false;

    public TMP_Text popupText; // Reference to your TMP Text object

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) && isPaused && canUnpause)
        {
            ResumeGame();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isPaused)
        {
            PauseGame();
        }
    }

    private void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; // Pause the game
        
        // Display the pop-up message (assuming you've set up TMP text)
        if (popupText != null)
        {
            popupText.gameObject.SetActive(true);
            popupText.text = "Your pop-up message here";
        }

        // Set canUnpause to true so the player can unpause the game later
        canUnpause = true;
    }

    private void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f; // Resume the game

        // Hide or close the pop-up here (if you displayed one)
        if (popupText != null)
        {
            popupText.gameObject.SetActive(false);
        }

        // Reset canUnpause to false
        canUnpause = false;
    }
}
