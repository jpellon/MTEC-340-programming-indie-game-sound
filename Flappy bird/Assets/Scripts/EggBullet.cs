
using UnityEngine;

public class EggBullet : MonoBehaviour
{
    public float Speed = 12f;

    void Update()
    {
    
     transform.Translate(Vector2.right * Speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Gordo"))
        {
            ObstacleHealth health =
                collision.GetComponent<ObstacleHealth>();

            if (health != null)
            {
                health.TakeDamage();
            }

            Destroy(gameObject);
        }
    
    }
}
