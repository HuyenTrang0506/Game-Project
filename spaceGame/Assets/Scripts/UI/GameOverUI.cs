using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("UI")]
    public Text scoreText;
    public AudioSource gameOverSound;
    
    void Start()
    {
        int finalScore = PlayerPrefs.GetInt("FinalScore", 0);
        scoreText.text = "Score: " + finalScore.ToString();
        
    }
    
    public void RetryGame()
    {
        SceneManager.LoadScene("Gameplay");
    }
    
    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    
    public void QuitGame()
    {
        Application.Quit();
    }
}