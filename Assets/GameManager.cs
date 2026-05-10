using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject winPanel;

    public int winScore = 5;

    bool gameEnded = false;

    void Start()
    {
        // Hide all UI at start
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);

        Time.timeScale = 1;
    }

    void Update()
    {
        if (gameEnded) return;

        Debug.Log("Fruit = " + FruitCollect.fruitCount);

        if (FruitCollect.fruitCount >= winScore)
        {
            WinGame();
        }
    }

    // PAUSE
    public void PauseGame()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0;
    }

    // RESUME
    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1;
    }

    // GAME OVER
    public void GameOver()
    {
        if (gameEnded) return;

        gameEnded = true;

        gameOverPanel.SetActive(true);
        Time.timeScale = 0;
    }

    // WIN GAME
    public void WinGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        Debug.Log("WIN TRIGGERED");

        winPanel.SetActive(true);
        Time.timeScale = 0;
    }

    // RESTART
    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // EXIT
    public void ExitGame()
    {
        Application.Quit();
    }
}