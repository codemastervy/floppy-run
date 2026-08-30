using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class rand: MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player")) 
        {
            // Generate a random number (0 or 1) to choose between the two levels
            int randomLevel = Random.Range(0, 2);

            // Load the randomly selected level
            if (randomLevel == 0)
            {
                SceneManager.LoadScene("level 2 extremes"); // Replace with the actual name of your first level
            }
            else
            {
                SceneManager.LoadScene("level 22"); // Replace with the actual name of your second level
            }
        }
    }
}
