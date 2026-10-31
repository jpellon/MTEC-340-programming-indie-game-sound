
using UnityEngine;

public class ObstacleHealth : MonoBehaviour
{
    public int HitsToDestroy = 3;

    public void TakeDamage()
    {
        HitsToDestroy--;

        if (HitsToDestroy <= 0)
        {
            Destroy(gameObject);
        }
    }
}
