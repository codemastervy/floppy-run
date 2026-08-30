using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class t1 : MonoBehaviour
{
    // This method will be called when the button is clicked.
    public void OnButtonClick()
    {
        // Load the scene with the given scene name ("tts").
        SceneManager.LoadScene("T Level");
    }
}
