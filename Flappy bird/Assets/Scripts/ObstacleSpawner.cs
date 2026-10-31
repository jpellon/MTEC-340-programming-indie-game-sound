
using UnityEngine;
using System.Collections;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    public float[] spawnHeights;
    public Transform spawnPoint;

    public float minSpawnTime = 1f;
    public float maxSpawnTime = 2.5f;

    private int lastIndex = -1;

    void OnEnable()
    {
        StartCoroutine(SpawnObstacles());
    }

    IEnumerator SpawnObstacles()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(waitTime);

            int index;

            do
            {
                index = Random.Range(0, obstaclePrefabs.Length);
            }
            while (index == lastIndex);

            lastIndex = index;

            Vector2 spawnPosition = new Vector2(
                spawnPoint.position.x,
                spawnHeights[index]
            );

            Instantiate(
                obstaclePrefabs[index],
                spawnPosition,
                Quaternion.identity
            );
        }
    }
}
