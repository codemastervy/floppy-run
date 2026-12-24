using UnityEngine;

public class UrlButton : MonoBehaviour
{
    public string Url;

    // This method is called when the button is clicked
    public void OnButtonClick()
    {
        OpenUrl();
    }

    // Method to open the specified URL
    private void OpenUrl()
    {
        // Ensure the URL is not empty before trying to open it
        if (!string.IsNullOrEmpty(Url))
        {
            // Make sure the URL starts with "http://" or "https://" to open it correctly
            if (!Url.StartsWith("http://") && !Url.StartsWith("https://"))
            {
                Url = "https://" + Url;
            }

            // Open the URL using the Application.OpenURL() method from UnityEngine
            Application.OpenURL(Url);
        }
        else
        {
            Debug.LogWarning("URL is empty. Cannot open.");
        }
    }
}
