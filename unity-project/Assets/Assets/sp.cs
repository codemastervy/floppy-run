using UnityEngine;

public class sp : MonoBehaviour
{
    public Sprite backdropSprite; // The sprite to use as the backdrop

    void Start()
    {
        // Create a new GameObject and add a Sprite Renderer component to it
        GameObject backdropObject = new GameObject("Backdrop");
        SpriteRenderer spriteRenderer = backdropObject.AddComponent<SpriteRenderer>();

        // Set the sprite to use as the backdrop
        spriteRenderer.sprite = backdropSprite;

        // Set the position and scale of the backdrop GameObject
        backdropObject.transform.position = new Vector3(0f, 0f, 1f);
        backdropObject.transform.localScale = new Vector3(2f, 2f, 1f);
    }
}
