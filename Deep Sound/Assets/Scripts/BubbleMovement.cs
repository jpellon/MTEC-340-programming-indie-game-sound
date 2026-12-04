
using UnityEngine;

public class BubbleMovement : MonoBehaviour
{
    [Header("Movement")]
    public float sinkSpeed = 0.5f;

    [Header("Destruction")]
    public float destroyHeight = -2f;

    void Update()
    {
        // Move the bubble downwards
        transform.position += Vector3.down * sinkSpeed * Time.deltaTime;

        // Destroy the bubble when it reaches the limit
        if (transform.position.y <= destroyHeight)
        {
            Destroy(gameObject);
        }
    }
}
