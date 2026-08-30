using UnityEngine;

public class ResetPlayer2 : MonoBehaviour
{
    [SerializeField] private GameObject startObject;
    private Vector3 startPosition;
    private Quaternion startRotation;

    void Start()
    {
        if (startObject != null)
        {
            // Store the initial position and rotation of the player
            startPosition = startObject.transform.position;
            startRotation = startObject.transform.rotation;
        }
    }

    void Update()
    {
        // Check if the 'R' key is pressed on Windows or 'Command+R' on Mac
        if ((Input.GetKeyDown(KeyCode.R) && (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.LeftCommand))))
        {
            // Call the reset function
            ResetPlayerToStartPoint();
        }
    }

    void ResetPlayerToStartPoint()
    {
        if (startObject != null)
        {
            // Reset the player's position and rotation to the initial values
            transform.position = startPosition;
            transform.rotation = startRotation;
        }
    }
}


