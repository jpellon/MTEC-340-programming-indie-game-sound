
using UnityEngine;

public class MusicalElement : MonoBehaviour
{
    [Header("Audio Variations")]
    public AudioClip[] audioVariations;

    private AudioSource audioSource;
    private bool isActive = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayRandomSound()
    {
        if (audioVariations == null || audioVariations.Length == 0 || audioSource == null)
            return;

        int randomIndex = Random.Range(0, audioVariations.Length);

        audioSource.clip = audioVariations[randomIndex];
        audioSource.Play();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && GameManager.Instance != null && GameManager.Instance.IsGameStarted)
        {
            GameManager.Instance.SetNearbyElement(this);

            if (!isActive)
            {
                isActive = true;
                PlayRandomSound();
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && GameManager.Instance != null)
        {
            GameManager.Instance.RemoveNearbyElement(this);
        }
    }
public void ApplyEffect(string effectType)
{
    if (GameManager.Instance == null || !GameManager.Instance.IsGameStarted)
        return;

    if (effectType == "Silence")
    {
        audioSource.Stop();

        isActive = false;

        // Remove all previously applied audio filters
        Destroy(GetComponent<AudioLowPassFilter>());
        Destroy(GetComponent<AudioHighPassFilter>());
        Destroy(GetComponent<AudioReverbFilter>());
        Destroy(GetComponent<AudioEchoFilter>());
        Destroy(GetComponent<AudioDistortionFilter>());
        Destroy(GetComponent<AudioChorusFilter>());

        // Reset playback pitch
        audioSource.pitch = 1f;

        Debug.Log("Silence applied. All effects removed from " + gameObject.name);

        return;
    }

    AudioEffectManager.ApplyEffect(gameObject, effectType);

    Debug.Log(effectType + " applied to " + gameObject.name);
}

}




