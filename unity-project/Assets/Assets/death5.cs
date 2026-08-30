using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class death5 : MonoBehaviour
{
    public GameObject startpoint;
    public GameObject player;
    public float deathDelay = 2f;
    public float touchDelay = 0.5f;
    private bool isTouching = false;
    private float touchTimer = 0f;
    private float deathTimer = 0f;

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Obstacle"))
        {
            isTouching = true;
            touchTimer = 0f;
        }
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Obstacle"))
        {
            touchTimer += Time.deltaTime;
            if (touchTimer >= touchDelay && !isTouching)
            {
                isTouching = true;
                deathTimer = 0f;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Obstacle"))
        {
            isTouching = false;
            touchTimer = 0f;
            deathTimer = 0f;
        }
    }

    private void Update()
    {
        if (isTouching)
        {
            deathTimer += Time.deltaTime;
            if (deathTimer >= deathDelay)
            {
                player.transform.position = startpoint.transform.position;
                isTouching = false;
                touchTimer = 0f;
                deathTimer = 0f;
            }
        }
    }
}
