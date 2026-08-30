using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class audos : MonoBehaviour
{
    public List<AudioClip> audioClips;
    private int currentIndex = 0;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Check if the current audio clip has finished playing
        if (!audioSource.isPlaying)
        {
            PlayNextClip();
        }
    }

    void PlayNextClip()
    {
        if (currentIndex < audioClips.Count)
        {
            audioSource.PlayOneShot(audioClips[currentIndex]);
            currentIndex++;
        }
    }
}
