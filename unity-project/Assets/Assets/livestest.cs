using UnityEngine;
using UnityEngine.UI;

public class livestest : MonoBehaviour
{
    public int startingLives = 3;
    public Text livesText;
    
    private int currentLives;

    private void Start()
    {
        currentLives = startingLives;
        UpdateLivesText();
    }

    public void LoseLife()
    {
        currentLives--;
        UpdateLivesText();

        if (currentLives <= 0)
        {
            // Game Over logic goes here
            Debug.Log("Game Over");
        }
    }

    private void UpdateLivesText()
    {
        livesText.text = "Lives: " + currentLives.ToString();
    }
}

