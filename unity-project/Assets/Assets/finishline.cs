using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class finishline : MonoBehaviour
{
    //start is cslled before first frame update
    void Start()
    {

    }

    //update is called onace per frame 
    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player")) 
        {
            SceneManager. LoadScene ("level 2 extremes"); 
        }
    }

}  