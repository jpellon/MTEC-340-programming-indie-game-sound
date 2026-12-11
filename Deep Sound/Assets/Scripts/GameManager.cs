
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player Inventory")]
    public List<string> collectedEffects = new List<string>();

    private const int maxEffects = 5;

    private MusicalElement nearbyElement;
    
    [Header("Interaction UI")]
public GameObject interactionPrompt;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // Create five empty inventory slots
        for (int i = 0; i < maxEffects; i++)
        {
            collectedEffects.Add(null);
        }

        interactionPrompt.SetActive(false);
    }

    
public bool AddEffect(string effectType)
{
    for (int i = 0; i < maxEffects; i++)
    {
        if (collectedEffects[i] == null)
        {
            collectedEffects[i] = effectType;

            Debug.Log("Inventory slot " + (i + 1) + ": " + effectType);

            return true;
        }
    }

    Debug.Log("Inventory is full!");
    return false;
}

   public void SetNearbyElement(MusicalElement element)
{
    nearbyElement = element;

    interactionPrompt.SetActive(true);
}
    public void RemoveNearbyElement(MusicalElement element)
{
    if (nearbyElement == element)
    {
        nearbyElement = null;

        interactionPrompt.SetActive(false);
    }
}

    public void UseEffect(int inventoryIndex)
    {
        if (inventoryIndex < 0 || inventoryIndex >= maxEffects)
        {
            return;
        }

        if (collectedEffects[inventoryIndex] == null)
        {
            Debug.Log("This inventory slot is empty.");
            return;
        }

        if (nearbyElement == null)
        {
            Debug.Log("You are not near a musical element.");
            return;
        }

        string effectType = collectedEffects[inventoryIndex];

        nearbyElement.ApplyEffect(effectType);

        // Empty the used slot without moving other effects
        collectedEffects[inventoryIndex] = null;

        Debug.Log(effectType + " used from slot " + (inventoryIndex + 1));

        
    }
    public void UseSilence()
{
    if (nearbyElement == null)
    {
        Debug.Log("You are not near a musical element.");
        return;
    }

    nearbyElement.ApplyEffect("Silence");

    Debug.Log("Silence applied!");
}
void Update()
{
    if (Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.Escape))
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
}
