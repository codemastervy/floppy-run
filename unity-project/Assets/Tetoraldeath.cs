using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tetoraldeath : MonoBehaviour
{
    public GameObject startpoint;
    public GameObject Player;

    public List<AudioClip> audioMessages; // List of audio messages to play

    private bool hasPlayedAudio = false; // Variable to track if an audio message has been played

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Player.transform.position = startpoint.transform.position;

            // Play an audio message only if it hasn't been played yet
            if (!hasPlayedAudio)
            {
                PlayAudioMessage();
                hasPlayedAudio = true;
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
