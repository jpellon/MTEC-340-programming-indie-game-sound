
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;

    public static GameManager Instance
    {
        get { return instance; }
    }

    [Header("Pantallas")]
    public GameObject HomeScreen;
    public GameObject GameOverText;

    [Header("Juego")]
    public GameObject Player;
    public GameObject ObstacleSpawner;
    public GameObject PowerSpawner;

    public bool isGameOver;
    public bool isGameStarted;

    [Header("Puntaje")]
    public int score = 0;
    public TMP_Text ScoreText;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        HomeScreen.SetActive(true);
        GameOverText.SetActive(false);

        Player.SetActive(false);
        ObstacleSpawner.SetActive(false);
        PowerSpawner.SetActive(false);

        isGameStarted = false;
        isGameOver = false;
    }

    public void StartGame()
    {
        HomeScreen.SetActive(false);

        Player.SetActive(true);
        ObstacleSpawner.SetActive(true);
        PowerSpawner.SetActive(true);

        isGameStarted = true;
    }

    public void GameOver()
    {
        GameOverText.SetActive(true);
        isGameOver = true;
    }

    public void AddScore()
    {
        if (isGameOver || !isGameStarted)
        {
            return;
        }

        score++;
        ScoreText.text = "Score: " + score;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && isGameOver)
        {
            RestartGame();
        }
    }

    void RestartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
