using UnityEngine;

public class bai : MonoBehaviour
{
    public Transform startBoundary; // The starting boundary
    public Transform endBoundary;   // The ending boundary
    public float speed = 5f;        // The speed at which the object moves
    public PlayerController player; // Reference to the player controller

    private bool movingToEnd = false; // Whether the object is currently moving towards the end boundary
    private bool touchedByPlayer = false; // Whether the object has been touched by the player

    void Start()
    {
        // Disable the script initially
        enabled = false;
    }

    void Update()
    {
        // If the object has been touched by the player, enable the script and start moving
        if (touchedByPlayer)
        {
            // If the object is on top of the starting boundary, start moving towards the end boundary
            if (!movingToEnd && transform.position.x > startBoundary.position.x && transform.position.x < startBoundary.position.x + startBoundary.localScale.x
                && transform.position.y > startBoundary.position.y && transform.position.y < startBoundary.position.y + startBoundary.localScale.y)
            {
                movingToEnd = true;
            }

            // Calculate the direction that the object should move in
            Vector3 direction = movingToEnd ? endBoundary.position - transform.position : startBoundary.position - transform.position;

            // If the object has reached the end boundary, switch direction
            if (movingToEnd && direction.magnitude <= 0.1f)
            {
                movingToEnd = false;
                direction = startBoundary.position - transform.position;
            }
            else if (!movingToEnd && direction.magnitude <= 0.1f)
            {
                movingToEnd = true;
                direction = endBoundary.position - transform.position;
            }

            // Normalize the direction and move the object
            if (movingToEnd)
            {
                transform.position += direction.normalized * speed * Time.deltaTime;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // If the object collides with the player, set touchedByPlayer to true and enable the script
        if (collision.gameObject.CompareTag("Player"))
        {
            touchedByPlayer = true;
            enabled = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        // If the object stops colliding with the player, set touchedByPlayer to false and disable the script
        if (collision.gameObject.CompareTag("Player"))
        {
            touchedByPlayer = false;
            enabled = false;
        }
    }
}
