
using UnityEngine;

public class EffectBubble : MonoBehaviour
{
    public string effectType = "LowPass";

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bool collected = GameManager.Instance.AddEffect(effectType);

            if (collected)
            {
                Destroy(gameObject);
            }
        }
    }
}
