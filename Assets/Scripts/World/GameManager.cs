using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool isGamePaused;
    public bool isMissionOver;
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    public void OnPlayerCaught()
    {
        if (isMissionOver) return;
        isMissionOver = true;
        Invoke(nameof(LoadGameOver), 1.5f);
    }
    public void OnMissionComplete()
    {
        if (isMissionOver) return;
        isMissionOver = true;
        SceneManager.LoadScene("MissionComplete");
    }
    public void LoadMainMenu()
    {
        Time.timeScale = 1f; isGamePaused = false; isMissionOver = false;
        SceneManager.LoadScene("MainMenu");
    }
    public void LoadLevel(string sceneName)
    {
        Time.timeScale = 1f; isMissionOver = false;
        SceneManager.LoadScene(sceneName);
    }
    public void RestartCurrentLevel()
    {
        Time.timeScale = 1f; isMissionOver = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void PauseGame()
    {
        if (isGamePaused) return;
        isGamePaused = true; Time.timeScale = 0f;
        SceneManager.LoadScene("PauseMenu", LoadSceneMode.Additive);
    }
    public void ResumeGame()
    {
        isGamePaused = false; Time.timeScale = 1f;
        SceneManager.UnloadSceneAsync("PauseMenu");
    }
    private void LoadGameOver()
    {
        Time.timeScale = 1f; isGamePaused = false;
        SceneManager.LoadScene("GameOver");
    }
}