using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreens : MonoBehaviour
{
    public static EndScreens Instance;

    [SerializeField] GameObject winPanel;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] PlayerHealth playerHealth;

    public bool IsShowing { get; private set; }

    void Awake()
    {
        Instance = this;
        winPanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    public void ShowWin()
    {
        if (IsShowing) return;
        IsShowing = true;
        winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowGameOver()
    {
        if (IsShowing) return;
        IsShowing = true;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void OnGameOverContinue()
    {
        gameOverPanel.SetActive(false);
        IsShowing = false;
        Time.timeScale = 1f;
        playerHealth.ContinueAfterGameOver();
    }

    public void OnContinue()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelect");
    }

    public void OnRestart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnQuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}