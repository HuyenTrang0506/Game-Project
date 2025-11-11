using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("Score Display")]
    [SerializeField] Image[] digitImages;     
    [SerializeField] Sprite[] numberSprites;  

    int score = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (SceneManager.GetActiveScene().name == "Gameplay")
        {
            score = 0;
        }
        UpdateScoreUI();
    }

    public void AddScore(int value)
    {
        score += value;
        UpdateScoreUI();
    }

    public void DeductScore(int value)
    {
        score = Mathf.Max(0, score - value);
        UpdateScoreUI();
    }

    public int GetScore() => score;

    public void SaveFinalScore()
    {
        PlayerPrefs.SetInt("FinalScore", score);
        PlayerPrefs.SetInt("LastScore", score);
        
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            Debug.Log("🎉 NEW HIGH SCORE: " + score);
        }
        
        PlayerPrefs.Save();
    }

    void UpdateScoreUI()
    {
        if (digitImages == null || numberSprites == null) return;
        
        string s = score.ToString().PadLeft(digitImages.Length, '0');
        for (int i = 0; i < digitImages.Length; i++)
        {
            int d = (i < s.Length) ? s[i] - '0' : 0;
            digitImages[i].sprite = numberSprites[d];
        }
    }
}