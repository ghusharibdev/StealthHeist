using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private AudioClip uiClick;
    private AudioSource uiAudio;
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
        uiAudio = gameObject.AddComponent<AudioSource>();
        uiAudio.playOnAwake = false;
        SceneManager.sceneLoaded += WireMenuAudio;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= WireMenuAudio;
            Instance = null;
        }
    }

    private void WireMenuAudio(Scene scene, LoadSceneMode mode)
    {
        MobileInput.Reset();
        if (uiClick == null)
            return;

        foreach (var root in scene.GetRootGameObjects())
            foreach (var button in root.GetComponentsInChildren<Button>(true))
                button.onClick.AddListener(PlayUiClick);
    }

    private void PlayUiClick() => uiAudio.PlayOneShot(uiClick, 0.8f);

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
