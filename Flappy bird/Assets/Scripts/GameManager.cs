using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject GameOverText;

    public bool isGameOver;
     private static GameManager instance;
     public static GameManager Instance {get {return instance;}}

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }  
        else
        { 
            Destroy(gameObject);
        }

    }
    public void GameOver()
    {
        GameOverText.SetActive(true);
        isGameOver = true;

    }

   
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.R) && isGameOver)
        {
            RestartGame();
        }
    }
    

    void RestartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
