using UnityEngine;

public class nununu : MonoBehaviour
{
    public float speed = 1f;
    public float horizontalRange = 5f;
    public float verticalRange = 3f;

    private Vector3 initialPosition;
    private Vector3 targetPosition;
    private bool movingTowardsTarget = true;

    private void Awake()
    {
        initialPosition = transform.position;
        SetRandomTargetPosition();
    }

    private void Update()
    {
        float step = speed * Time.deltaTime;

        if (movingTowardsTarget)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, step);

            if (transform.position == targetPosition)
            {
                movingTowardsTarget = false;
                SetRandomTargetPosition();
            }
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, initialPosition, step);

            if (transform.position == initialPosition)
            {
                movingTowardsTarget = true;
                SetRandomTargetPosition();
            }
        }
    }

    private void SetRandomTargetPosition()
    {
        float x = Random.Range(-horizontalRange, horizontalRange);
        float y = Random.Range(-verticalRange, verticalRange);
        targetPosition = initialPosition + new Vector3(x, y, 0f);
    }
}
