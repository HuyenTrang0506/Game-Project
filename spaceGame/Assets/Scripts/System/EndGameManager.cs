using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; 

public class EndGameManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] TextMeshProUGUI scoreText;     
    [SerializeField] TextMeshProUGUI highScoreText; 

    void Start()
    {
        int finalScore = PlayerPrefs.GetInt("FinalScore", 0);
        int highScore   = PlayerPrefs.GetInt("HighScore", 0);

        scoreText.text     = "FINAL SCORE\n" + finalScore.ToString("00000");
        highScoreText.text = "HIGH SCORE\n"   + highScore.ToString("00000");
    }

    public void Retry()     => SceneManager.LoadScene("Gameplay");
    public void MainMenu()  => SceneManager.LoadScene("MainMenu");
    public void Quit()      => Application.Quit();
}