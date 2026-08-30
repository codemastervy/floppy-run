using UnityEngine;

public class track : MonoBehaviour
{
    public float moveSpeed = 2.0f;
    public float chaseRange = 5.0f;

    private Transform player;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        // Calculate the distance between the enemy and the player.
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // If the player is within range, move towards the player.
        if (distanceToPlayer < chaseRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
        }
    }   
}
