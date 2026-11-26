using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private AudioClip uiClick;
    private AudioSource uiAudio;
    private Coroutine captureSequence;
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

    public void OnPlayerCaught() => RequestCapture();

    public static bool RequestCapture(GuardFSM captor = null)
    {
        string level = SceneManager.GetActiveScene().name;
        if (level != "Main" && level != "Level2")
            return false;

        // Match the menu flow when testing a gameplay scene directly in the editor.
        if (Instance == null)
        {
            var manager = new GameObject("GameManager").AddComponent<GameManager>();
            manager.CurrentLevel = level;
        }

        Instance.BeginCapture(captor);
        return true;
    }

    private void BeginCapture(GuardFSM captor)
    {
        if (isMissionOver)
            return;

        ResumeGame();
        Time.timeScale = 1f;
        isMissionOver = true;
        MobileInput.Reset();

        var player = FindAnyObjectByType<PlayerHealth>();
        foreach (var guard in FindObjectsByType<GuardFSM>())
            guard.HaltForCapture(guard == captor && player != null ? player.transform : null);
        if (player != null)
        {
            player.OnCaught();
            if (player.TryGetComponent<PlayerController>(out var movement))
                movement.enabled = false;
            if (player.TryGetComponent<PlayerInteraction>(out var interaction))
                interaction.enabled = false;
            if (player.TryGetComponent<PlayerAnimation>(out var animation))
                animation.Surrender(captor != null ? captor.transform : null);
        }

        DetectionManager.Instance?.LockCapture();
        UIManager.Instance?.ShowMessage("Caught · Surrendering");
        captureSequence = StartCoroutine(FinishCapture());
    }

    private IEnumerator FinishCapture()
    {
        yield return new WaitForSecondsRealtime(1.75f);
        captureSequence = null;
        LoadScene("GameOver", missionOver: true);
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

    private void LoadScene(string sceneName, bool missionOver = false)
    {
        if (captureSequence != null)
        {
            StopCoroutine(captureSequence);
            captureSequence = null;
        }
        Time.timeScale = 1f;
        isGamePaused = false;
        isMissionOver = missionOver;
        SceneManager.LoadScene(sceneName);
    }
}
