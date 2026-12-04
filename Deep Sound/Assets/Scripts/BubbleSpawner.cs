
using UnityEngine;
using System.Collections;

public class BubbleSpawner : MonoBehaviour
{
    [Header("Bubble Prefab")]
    public GameObject bubblePrefab;

    [Header("Spawn Area")]
    public float minX = -10f;
    public float maxX = 10f;
    public float minZ = -10f;
    public float maxZ = 10f;
    public float surfaceHeight = 5f;

    [Header("Spawn Interval")]
    public float minSpawnTime = 5f;
    public float maxSpawnTime = 10f;

    void Start()
    {
        StartCoroutine(SpawnBubbles());
    }

    IEnumerator SpawnBubbles()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnTime, maxSpawnTime);

            yield return new WaitForSeconds(waitTime);

            SpawnBubble();
        }
    }

    
void SpawnBubble()
{
    Vector3 spawnPosition = new Vector3(
        Random.Range(minX, maxX),
        surfaceHeight,
        Random.Range(minZ, maxZ)
    );

    GameObject newBubble = Instantiate(
        bubblePrefab,
        spawnPosition,
        Quaternion.identity
    );
string[] availableEffects =
{
    "LowPass",
    "HighPass",
    "Reverb",
    "Echo",
    "Distortion",
    "Chorus",
    "Pitch",
};

    int randomIndex = Random.Range(0, availableEffects.Length);

    EffectBubble effectBubble = newBubble.GetComponent<EffectBubble>();

    effectBubble.effectType = availableEffects[randomIndex];

    Debug.Log("New bubble generated: " + effectBubble.effectType);
}

}
