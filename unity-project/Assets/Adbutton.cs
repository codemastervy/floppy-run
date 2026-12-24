using UnityEngine;
using System.Collections.Generic; // Add this line to include the List<> class

public class Adbutton : MonoBehaviour
{
    public List<string> Urls = new List<string>();

    // This method is called when the button is clicked
    public void OnButtonClick()
    {
        OpenRandomUrl();
    }

    // Method to open a randomly selected URL from the list
    private void OpenRandomUrl()
    {
        // Check if the list of URLs is not empty
        if (Urls.Count > 0)
        {
            // Select a random index within the range of the list
            int randomIndex = UnityEngine.Random.Range(0, Urls.Count);

            // Get the URL at the randomly selected index
            string selectedUrl = Urls[randomIndex];

            // Ensure the URL is not empty before trying to open it
            if (!string.IsNullOrEmpty(selectedUrl))
            {
                // Make sure the URL starts with "http://" or "https://" to open it correctly
                if (!selectedUrl.StartsWith("http://") && !selectedUrl.StartsWith("https://"))
                {
                    selectedUrl = "https://" + selectedUrl;
                }

                // Open the URL using the Application.OpenURL() method from UnityEngine
                Application.OpenURL(selectedUrl);
            }
            else
            {
                Debug.LogWarning("URL is empty. Cannot open.");
            }
        }
        else
        {
            Debug.LogWarning("URL list is empty. Cannot open any URL.");
        }
    }
}
