using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class deathscript1 : MonoBehaviour
{
    public GameObject startpoint;
    public GameObject Player;
    private static int deathCount = 0; // Static variable to store the death count
    public static int LivesLeft { get { return Mathf.Max(0, 5 - deathCount); } }

    public List<AudioClip> audioMessages; // List of audio messages to play

    private void Awake()
    {
        // deathCount is static so it keeps counting as the player respawns
        // within one attempt at a level. It also used to survive *loading a new
        // level*, so once it reached five the game sent the player to the death
        // scene on every hazard from then on, in every level, and could not be
        // finished without quitting the app.
        //
        // Every hazard in a level runs Awake when that level loads and before
        // any collision can happen, so zeroing here gives each attempt a fresh
        // five lives - including when the same level is restarted after dying.
        deathCount = 0;
    }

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
