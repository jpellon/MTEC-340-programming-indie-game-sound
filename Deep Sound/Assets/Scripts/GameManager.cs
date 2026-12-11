
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player Inventory")]
    public List<string> collectedEffects = new List<string>();
    private const int maxEffects = 5;
    private MusicalElement nearbyElement;

    [Header("Interaction UI")]
    public GameObject interactionPrompt;

    [Header("Home Screen")]
    public GameObject homeScreen;
    public bool gameStarted = false;
    public bool IsGameStarted => gameStarted;

    [Header("Pause Menu")]
    public GameObject pauseMenuPanel;
    public Slider masterVolumeSlider;

    [Header("Audio Settings")]
    public AudioMixer audioMixer;
    private const string volumeParameter = "MasterVolume";

    private bool isPaused = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        collectedEffects.Clear();

        for (int i = 0; i < maxEffects; i++)
        {
            collectedEffects.Add(null);
        }

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        gameStarted = false;
        isPaused = false;

        Time.timeScale = 0f;
        AudioListener.pause = true;

        if (homeScreen != null)
            homeScreen.SetActive(true);

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Start()
    {
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);

            if (audioMixer != null &&
                audioMixer.GetFloat(volumeParameter, out float currentVolume))
            {
                float sliderValue = Mathf.Pow(10f, currentVolume / 20f);
                masterVolumeSlider.SetValueWithoutNotify(sliderValue);
            }
            else
            {
                masterVolumeSlider.SetValueWithoutNotify(1f);
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Input.GetKey(KeyCode.LeftShift) ||
                Input.GetKey(KeyCode.RightShift))
            {
                RestartGame();
            }
            else
            {
                QuitGame();
            }

            return;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!gameStarted)
            {
                StartGame();
            }
            else
            {
                TogglePause();
            }
        }
    }

    public void StartGame()
    {
        if (gameStarted) return;

        gameStarted = true;

        if (homeScreen != null)
            homeScreen.SetActive(false);

        Time.timeScale = 1f;
        AudioListener.pause = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void TogglePause()
    {
        if (!gameStarted) return;

        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    void PauseGame()
    {
        isPaused = true;

        Time.timeScale = 0f;
        AudioListener.pause = true;

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void ResumeGame()
    {
        isPaused = false;

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        Time.timeScale = 1f;
        AudioListener.pause = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SetMasterVolume(float sliderValue)
    {
        if (audioMixer == null) return;

        float decibels = sliderValue <= 0.0001f
            ? -80f
            : Mathf.Log10(sliderValue) * 20f;

        audioMixer.SetFloat(volumeParameter, decibels);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    void QuitGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public bool AddEffect(string effectType)
    {
        if (!gameStarted || isPaused) return false;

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
        if (!gameStarted || isPaused) return;

        nearbyElement = element;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(true);
    }

    public void RemoveNearbyElement(MusicalElement element)
    {
        if (nearbyElement == element)
        {
            nearbyElement = null;

            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);
        }
    }

    public void UseEffect(int inventoryIndex)
    {
        if (!gameStarted || isPaused ||
            inventoryIndex < 0 || inventoryIndex >= maxEffects)
            return;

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
        collectedEffects[inventoryIndex] = null;

        Debug.Log(effectType + " used from slot " + (inventoryIndex + 1));
    }

    public void UseSilence()
    {
        if (!gameStarted || isPaused) return;

        if (nearbyElement == null)
        {
            Debug.Log("You are not near a musical element.");
            return;
        }

        nearbyElement.ApplyEffect("Silence");
        Debug.Log("Silence applied!");
    }
}
