using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [SerializeField] private int score = 0;

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;

    private int highScore = 0;
    private const string HIGH_SCORE_KEY = "HighScore";


    private void Awake()
    {
        Instance = this;

        LoadHighScore();
        UpdateHighScoreUI();
        UpdateScoreUI();
    }


    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();

        if (score > highScore)
        {
            highScore = score;
            SaveHighScore();
            UpdateHighScoreUI();
        }
    }


    public void ResetScore()
    {
        score = 0;
        UpdateScoreUI();
    }


    private void SaveHighScore()
    {
        PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
        PlayerPrefs.Save();
    }

    private void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
    }


    private void UpdateScoreUI()
    {
        if (scoreText)
            scoreText.text = "Score: " + score;
    }

    private void UpdateHighScoreUI()
    {
        if (highScoreText)
            highScoreText.text = "High Score: " + highScore;
    }


    public int GetScore()
    {
        return score;
    }

    public int GetHighScore()
    {
        return highScore;
    }
}
