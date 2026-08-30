using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class deathscript1 : MonoBehaviour
{
    public GameObject startpoint;
    public GameObject Player;
    private static int deathCount = 0; // Static variable to store the death count

    public List<AudioClip> audioMessages; // List of audio messages to play

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Player.transform.position = startpoint.transform.position;
            deathCount++;

            if (deathCount >= 5)
            {
                SceneManager.LoadScene("death"); // Replace "death" with the actual name of the scene you want to load
            }
            else
            {
                PlayAudioMessage();
            }
        }
    }

    private void PlayAudioMessage()
    {
        // Check if there are audio messages in the list
        if (audioMessages.Count > 0)
        {
            int randomIndex = Random.Range(0, audioMessages.Count); // Get a random index from the list
            AudioClip audioClip = audioMessages[randomIndex]; // Get the audio clip at the random index

            // Play the audio clip
            AudioSource.PlayClipAtPoint(audioClip, transform.position);
        }
    }
}
