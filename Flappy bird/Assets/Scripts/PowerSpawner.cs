
using UnityEngine;
using System.Collections;

public class PowerSpawner : MonoBehaviour
{
    [Header("Prefabs de Power-Ups")]
    public GameObject PowerDownEggPrefab;
    public GameObject PowerUpEggPrefab;
    public GameObject PowerUpCajaHuevosPrefab;

    [Header("Posición vertical")]
    public float MinY = -3f;
    public float MaxY = 3f;

    [Header("Tiempo de aparición")]
    public float MinTiempo = 5f;
    public float MaxTiempo = 8f;

   void OnEnable()
{
    StartCoroutine(GenerarPowers());
}
    IEnumerator GenerarPowers()
    {
        while (true)
        {
            float tiempo = Random.Range(MinTiempo, MaxTiempo);
            yield return new WaitForSeconds(tiempo);

            if (GameManager.Instance == null ||
                GameManager.Instance.isGameOver)
            {
                continue;
            }

            float posicionY = Random.Range(MinY, MaxY);

            Vector3 posicion = new Vector3(
                transform.position.x,
                posicionY,
                0f
            );

            // Elegir aleatoriamente uno de los tres power-ups
            int elegido = Random.Range(0, 3);

            GameObject prefabElegido = null;

            if (elegido == 0)
                prefabElegido = PowerDownEggPrefab;
            else if (elegido == 1)
                prefabElegido = PowerUpEggPrefab;
            else
                prefabElegido = PowerUpCajaHuevosPrefab;

            if (prefabElegido != null)
            {
                Instantiate(
                    prefabElegido,
                    posicion,
                    Quaternion.identity
                );
            }
        }
    }
}
