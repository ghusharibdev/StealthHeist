using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Playables;
using UnityEngine.UIElements;

public class MissionCompleteController : MonoBehaviour
{
    [SerializeField] private GameObject nextLevelButton;

    [SerializeField] private PlayableDirector reveal;
    [SerializeField] private GameObject resultsCanvas;

    private UIDocument document;
    private MissionResultsView results;
    private bool navigating;

    private void Start()
    {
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

        if (reveal != null && reveal.playableAsset != null)
        {
            reveal.stopped += OnRevealFinished;
            ShowResults(false);
            reveal.Play();
        }
        else
            ShowResults(true);
    }

    private void Update()
    {
        if (document != null)
            results?.ApplySafeArea(Screen.safeArea, Screen.width, Screen.height);
    }

    private void OnDestroy()
    {
        if (reveal != null)
            reveal.stopped -= OnRevealFinished;
        if (results != null)
        {
            results.Next.clicked -= NextLevel;
            results.Replay.clicked -= Replay;
            results.Menu.clicked -= GoToMenu;
        }
    }

    private void OnRevealFinished(PlayableDirector director) => ShowResults(true);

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
