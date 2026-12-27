using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private AudioClip uiClick;
    private AudioSource uiAudio;
    private GameplayFeedback feedback;
    private Coroutine captureSequence;
    public bool isGamePaused;
    public bool isMissionOver;
    public string CurrentLevel { get; private set; } = "Main";

    // Survives scene changes: kept on Retry, Replay and Next Level. Direct level starts use Normal.
    public Difficulty SelectedDifficulty { get; private set; } = Difficulty.Normal;
    // Live totals for the attempt in progress (HUD reads Score from here).
    public AttemptRecord CurrentAttempt { get; private set; }
    // Snapshot of the last extracted run, for the MissionComplete results screen.
    public RunSummary LastRunSummary { get; private set; }

    private bool appInBackground;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;

    public static bool IsGameplayLevel(string sceneName) => sceneName == "Main" || sceneName == "Level2";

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
        if (!TryGetComponent<GameplayMusic>(out _))
            gameObject.AddComponent<GameplayMusic>();
        if (!TryGetComponent(out feedback))
            feedback = gameObject.AddComponent<GameplayFeedback>();
        SceneManager.sceneLoaded += WireMenuAudio;
        SceneManager.sceneLoaded += BeginAttemptOnLevelLoad;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= WireMenuAudio;
            SceneManager.sceneLoaded -= BeginAttemptOnLevelLoad;
            Instance = null;
        }
    }

    // Pressing Play on Main or Level2 directly skips MainMenu, so create the manager and start an attempt here.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureForDirectLevelStart()
    {
        string level = SceneManager.GetActiveScene().name;
        if (Instance != null || !IsGameplayLevel(level))
            return;

        new GameObject("GameManager").AddComponent<GameManager>().StartAttempt(level);
    }

    private void Update()
    {
        // Active time excludes pause (timeScale 0), Android background, and the capture or extraction sequence.
        if (CurrentAttempt != null && !isMissionOver && !isGamePaused && !appInBackground && Time.timeScale > 0f)
            CurrentAttempt.AddActiveTime(Time.deltaTime);
    }

    private void OnApplicationPause(bool paused) => appInBackground = paused;

    // ---------- Difficulty and attempt state ----------

    public void SetDifficulty(Difficulty difficulty) => SelectedDifficulty = difficulty;

    // For menu buttons wired in the Inspector: 0 = Easy, 1 = Normal, 2 = Hard.
    public void SetDifficultyIndex(int index) =>
        SelectedDifficulty = (Difficulty)Mathf.Clamp(index, (int)Difficulty.Easy, (int)Difficulty.Hard);

    private void BeginAttemptOnLevelLoad(Scene scene, LoadSceneMode mode)
    {
        // Additive scenes (the future shared pause screen) belong to the current attempt.
        if (mode == LoadSceneMode.Single && IsGameplayLevel(scene.name))
            StartAttempt(scene.name);
    }

    private void StartAttempt(string level)
    {
        CurrentLevel = level;
        CurrentAttempt = new AttemptRecord(level, SelectedDifficulty);
        appInBackground = false;
        feedback?.ResetForAttempt();

        // ObjectiveManager.Awake has already run when sceneLoaded fires, so its Instance is this level's.
        var objectives = ObjectiveManager.Instance;
        if (objectives != null)
            objectives.OnCollected.AddListener(RecordObjective);
    }

    private void RecordObjective(string id)
    {
        if (CurrentAttempt != null && CurrentAttempt.RecordObjective(id))
            feedback?.PlayObjective();
    }

    public void ReportGuardSight() => feedback?.ReportGuardSight();

    // Called by optional loot cases. Returns false if the case already paid this attempt.
    public bool RecordLoot(string id, int value, bool premium) =>
        CurrentAttempt != null && !isMissionOver && CurrentAttempt.RecordLoot(id, value, premium);

    // Called by the vault terminal when the sensor bypass succeeds.
    public void RecordBypass() => CurrentAttempt?.RecordBypass();

    // Called by DetectionManager whenever suspicion changes.
    public void RecordSuspicion(float suspicion)
    {
        if (!isMissionOver)
            CurrentAttempt?.RecordSuspicion(suspicion);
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

    public void PlayUiClick()
    {
        if (uiAudio != null && uiClick != null)
            uiAudio.PlayOneShot(uiClick, 0.8f);
    }

    public void OnPlayerCaught() => RequestCapture();

    public static bool RequestCapture(GuardFSM captor = null)
    {
        string level = SceneManager.GetActiveScene().name;
        if (!IsGameplayLevel(level))
            return false;

        // Match the menu flow when testing a gameplay scene directly in the editor.
        if (Instance == null)
            new GameObject("GameManager").AddComponent<GameManager>().StartAttempt(level);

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
        feedback?.PlayCaught();
        MobileInput.Reset();

        var player = FindAnyObjectByType<PlayerHealth>();
        float captureDuration = 1.75f;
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
            {
                animation.Surrender(captor != null ? captor.transform : null);
                captureDuration = animation.CaptureDuration;
            }
        }

        DetectionManager.Instance?.LockCapture();
        UIManager.Instance?.ShowMessage("Caught · Surrendering");
        captureSequence = StartCoroutine(FinishCapture(captureDuration));
    }

    private IEnumerator FinishCapture(float duration)
    {
        yield return new WaitForSecondsRealtime(duration);
        captureSequence = null;
        LoadScene("GameOver", missionOver: true);
    }

    public void OnMissionComplete()
    {
        if (isMissionOver)
            return;

        // Award extraction and freeze the results before the scene change.
        if (CurrentAttempt != null)
        {
            CurrentAttempt.RecordExtraction();
            LastRunSummary = CurrentAttempt.Snapshot();
        }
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
