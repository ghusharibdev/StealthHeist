using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool isGamePaused;
    public bool isMissionOver;
    public string CurrentLevel { get; private set; } = "Main";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void OnPlayerCaught()
    {
        if (isMissionOver)
            return;

        ResumeGame();
        isMissionOver = true;
        Invoke(nameof(LoadGameOver), 1.5f);
    }

    public void OnMissionComplete()
    {
        if (isMissionOver)
            return;

        LoadScene("MissionComplete", missionOver: true);
    }

    public void LoadMainMenu()
    {
        LoadScene("MainMenu");
    }

    public void LoadLevel(string sceneName)
    {
        CurrentLevel = sceneName;
        LoadScene(sceneName);
    }

    public void RestartCurrentLevel()
    {
        LoadLevel(CurrentLevel);
    }

    public void PauseGame()
    {
        if (!isMissionOver)
            FindAnyObjectByType<PauseMenuController>()?.Pause();
    }

    public void ResumeGame()
    {
        if (isGamePaused)
            FindAnyObjectByType<PauseMenuController>()?.Resume();
    }

    private void LoadGameOver()
    {
        LoadScene("GameOver", missionOver: true);
    }

    private void LoadScene(string sceneName, bool missionOver = false)
    {
        CancelInvoke(nameof(LoadGameOver));
        Time.timeScale = 1f;
        isGamePaused = false;
        isMissionOver = missionOver;
        SceneManager.LoadScene(sceneName);
    }
}
