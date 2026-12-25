using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MissionCompleteController : MonoBehaviour
{
    [SerializeField] private GameObject nextLevelButton;

    [SerializeField] private Animator standingPlayer;
    [SerializeField] private GameObject resultsCanvas;

    private UIDocument document;
    private MissionResultsView results;
    private bool navigating;

    private void Start()
    {
        // A quiet standing pose replaces the old walking/camera Timeline.
        if (standingPlayer != null)
        {
            standingPlayer.applyRootMotion = false;
            standingPlayer.Play("Base Layer.Idle", 0, 0f);
            standingPlayer.Update(0f);
        }
        var layout = Resources.Load<VisualTreeAsset>("MissionResults/Results");
        var panel = Resources.Load<PanelSettings>("MissionResults/ResultsPanel");
        if (layout != null && panel != null)
        {
            var screen = new GameObject("Mission Results (UI Toolkit)");
            screen.transform.SetParent(transform, false);
            screen.SetActive(false);
            document = screen.AddComponent<UIDocument>();
            document.panelSettings = panel;
            document.visualTreeAsset = layout;
            screen.SetActive(true);
            results = new MissionResultsView(document.rootVisualElement,
                GameManager.Instance != null ? GameManager.Instance.LastRunSummary : null);
            results.Next.clicked += NextLevel;
            results.Replay.clicked += Replay;
            results.Menu.clicked += GoToMenu;
            if (resultsCanvas != null)
                resultsCanvas.SetActive(false);
        }
        else
        {
            Debug.LogError("Mission results assets are missing. Showing the previous menu.", this);
            if (nextLevelButton != null)
                nextLevelButton.SetActive(GameManager.Instance != null && GameManager.Instance.CurrentLevel == "Main");
        }

        ShowResults(true);
        PlayCompletionVoice();
    }

    private void PlayCompletionVoice()
    {
        var voice = Resources.Load<AudioClip>("Audio/mission_completed");
        if (voice == null)
            return;
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.priority = 24;
        source.volume = 0.65f;
        source.clip = voice;
        source.Play();
    }

    private void Update()
    {
        if (document != null)
            results?.ApplySafeArea(Screen.safeArea, Screen.width, Screen.height);
    }

    private void OnDestroy()
    {
        if (results != null)
        {
            results.Next.clicked -= NextLevel;
            results.Replay.clicked -= Replay;
            results.Menu.clicked -= GoToMenu;
        }
    }

    private void ShowResults(bool visible)
    {
        if (document != null)
            document.rootVisualElement.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        else if (resultsCanvas != null)
            resultsCanvas.SetActive(visible);
    }

    public void NextLevel()
    {
        if (navigating || GameManager.Instance == null || GameManager.Instance.LastRunSummary?.Level != "Main")
            return;
        navigating = true;
        GameManager.Instance.PlayUiClick();
        GameManager.Instance.LoadLevel("Level2");
    }

    public void Replay()
    {
        if (navigating) return;
        navigating = true;
        GameManager.Instance?.PlayUiClick();
        if (GameManager.Instance != null)
            GameManager.Instance.RestartCurrentLevel();
        else
            SceneManager.LoadScene("Main");
    }

    public void GoToMenu()
    {
        if (navigating) return;
        navigating = true;
        GameManager.Instance?.PlayUiClick();
        if (GameManager.Instance != null)
            GameManager.Instance.LoadMainMenu();
        else
            SceneManager.LoadScene("MainMenu");
    }
}
