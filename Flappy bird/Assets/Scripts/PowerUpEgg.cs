
using UnityEngine;

public class PowerUpEgg : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();

            if (player != null)
            {
                player.AddEggAmmo(3);
            }

            Destroy(gameObject);
        }
    }
}
