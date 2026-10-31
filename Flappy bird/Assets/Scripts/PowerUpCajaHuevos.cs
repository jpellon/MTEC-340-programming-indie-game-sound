
using UnityEngine;

public class PowerUpCajaHuevos : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Caja de huevos recogida.");

            Player player = collision.GetComponent<Player>();

            if (player == null)
                player = collision.GetComponentInParent<Player>();

            if (player != null)
            {
                player.ActivarInvencibilidad();
                Destroy(gameObject);
            }
            else
            {
                Debug.LogWarning(
                    "No se encontró el script Player en el objeto ni en sus padres."
                );
            }
        }
    }
}
