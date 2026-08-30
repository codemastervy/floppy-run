using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class mainmenu1 : MonoBehaviour
{
    public void startFunction()
    {
        SceneManager.LoadScene("mainmenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

