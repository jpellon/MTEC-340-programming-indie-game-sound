
using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [Header("Effect Names")]
    public TextMeshProUGUI[] effectTexts;

    void UpdateInventory()
    {
        for (int i = 0; i < effectTexts.Length; i++)
        {
            string effect = GameManager.Instance.collectedEffects[i];

            if (effect == null)
            {
                effectTexts[i].text = "Empty";
            }
            else
            {
                effectTexts[i].text = effect;
            }
        }
    }

    void Start()
    {
        UpdateInventory();
    }

    void Update()
    {
        UpdateInventory();
    }
}
