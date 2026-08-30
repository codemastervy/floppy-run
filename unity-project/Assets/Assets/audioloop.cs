using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class audioloop : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioClip musicStart;
    
    // start is called before first frame update
    void Start()
    {
        musicSource.PlayOneShot(musicStart);
        musicSource.PlayScheduled(AudioSettings.dspTime + musicStart.length);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
