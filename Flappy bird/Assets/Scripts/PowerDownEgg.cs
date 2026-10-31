
using UnityEngine;

public class PowerDownEgg : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();

            if (player != null)
            {
                player.ActivarPowerDown();
            }

            Destroy(gameObject);
        }
    }
}
