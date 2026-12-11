
using UnityEngine;

public class EffectBubble : MonoBehaviour
{
    public string effectType = "LowPass";

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && GameManager.Instance != null && GameManager.Instance.IsGameStarted)
        {
            bool collected = GameManager.Instance.AddEffect(effectType);

            if (collected)
            {
                Destroy(gameObject);
            }
        }
    }
}
