using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;


    [Header("Roots")]
    public GameObject mainMenuRoot;   
    public GameObject gameplayRoot;   
    public GameObject gameOverRoot;  

    [Header("Optional UI")]
    public TMP_Text finalScoreText;  

    [Header("Optional UI")]
    public TMP_Text highScoreText; 

    private bool isGameOver = false;

    private void Awake()
    {
        Instance = this;
    

        SetMainMenu();
        Time.timeScale = 1f;
    }


    void SetMainMenu()
    {
        if (mainMenuRoot) mainMenuRoot.SetActive(true);
        if (gameplayRoot) gameplayRoot.SetActive(false);
        if (gameOverRoot) gameOverRoot.SetActive(false);
        isGameOver = false;
    }

    void SetPlaying()
    {
        if (mainMenuRoot) mainMenuRoot.SetActive(false);
        if (gameplayRoot) gameplayRoot.SetActive(true);
        if (gameOverRoot) gameOverRoot.SetActive(false);
        isGameOver = false;
        Time.timeScale = 1f;


        if (ScoreManager.Instance) ScoreManager.Instance.ResetScore();
    }

    void SetGameOver()
    {
        if (gameplayRoot) gameplayRoot.SetActive(false);
        if (gameOverRoot) gameOverRoot.SetActive(true);
        if (finalScoreText && ScoreManager.Instance)
            finalScoreText.text = ScoreManager.Instance.GetScore().ToString();
        if (highScoreText && ScoreManager.Instance)
            highScoreText.text = ScoreManager.Instance.GetHighScore().ToString();

        isGameOver = true;
        Time.timeScale = 0f;


    }


    public void StartGame()
    {
        SetPlaying();
    }

    public void RestartGame()
    {

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GameOver()
    {
        if (isGameOver) return;
        SetGameOver();
    }
}
