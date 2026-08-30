using UnityEngine;

public class PipeScreenSaver : MonoBehaviour
{
    public float rotationSpeed = 30f;
    public float curveIntensity = 0.2f;
    public float movementSpeed = 2f;

    private float angle = 0f;
    private Vector3 initialPosition;

    private void Awake()
    {
        initialPosition = transform.position;
    }

    private void Update()
    {
        angle += rotationSpeed * Time.deltaTime;
        float x = Mathf.Cos(angle) * curveIntensity;
        float y = Mathf.Sin(angle) * curveIntensity;
        float z = Mathf.PingPong(Time.time * movementSpeed, 2f) - 1f;
        Vector3 newPosition = initialPosition + new Vector3(x, y, z);
        transform.position = newPosition;
    }
}
