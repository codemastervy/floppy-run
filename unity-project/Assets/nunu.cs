using UnityEngine;
using TMPro;

public class nunu : MonoBehaviour
{
    public float curveRadius = 2f;
    public float rotationSpeed = 60f;

    private TextMeshProUGUI textMeshPro;
    private Vector3 initialPosition;

    private void Awake()
    {
        textMeshPro = GetComponent<TextMeshProUGUI>();
        initialPosition = transform.position;
    }

    private void Update()
    {
        // Calculate the rotation angle based on time and rotationSpeed
        float angle = Time.time * rotationSpeed;

        // Calculate the position of the text on the curve
        float x = Mathf.Sin(angle * Mathf.Deg2Rad) * curveRadius;
        float y = 0f;
        float z = Mathf.Cos(angle * Mathf.Deg2Rad) * curveRadius;

        // Set the position of the text
        transform.position = initialPosition + new Vector3(x, y, z);

        // Update the rotation to make the text swivel
        transform.rotation = Quaternion.Euler(0f, -angle, 0f);
    }
}
