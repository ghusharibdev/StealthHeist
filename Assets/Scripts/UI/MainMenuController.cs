using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private TMP_Text difficultyLabel;
    [SerializeField] private Button easyButton;
    [SerializeField] private Button normalButton;
    [SerializeField] private Button hardButton;
    [SerializeField] private Difficulty selectedDifficulty = Difficulty.Normal;

    public Difficulty SelectedDifficulty => selectedDifficulty;

    private static readonly Color SelectedColor = new Color(0.12f, 0.45f, 0.32f, 1f);
    private static readonly Color UnselectedColor = new Color(0.17f, 0.20f, 0.24f, 1f);
    private UnityEngine.UIElements.VisualElement creditsRoot;

    private void Start()
    {
        // Fresh games default to Normal; returning to the menu keeps the player's choice.
        SelectDifficulty(GameManager.Instance != null ? GameManager.Instance.SelectedDifficulty : Difficulty.Normal);
        CreateCreditsPanel();
    }

    private void CreateCreditsPanel()
    {
        var layout = Resources.Load<UnityEngine.UIElements.VisualTreeAsset>("MenuCredits/Credits");
        var settings = Resources.Load<UnityEngine.UIElements.PanelSettings>("MissionResults/ResultsPanel");
        if (layout == null || settings == null) return;

        var host = new GameObject("Menu Credits");
        host.transform.SetParent(transform, false);
        var document = host.AddComponent<UnityEngine.UIElements.UIDocument>();
        document.panelSettings = settings;
        document.sortingOrder = 100;
        layout.CloneTree(document.rootVisualElement);
        creditsRoot = document.rootVisualElement;
        var panel = creditsRoot.Q<UnityEngine.UIElements.VisualElement>("credits-panel");
        creditsRoot.Q<UnityEngine.UIElements.Button>("open-credits").clicked += () =>
            panel.style.display = UnityEngine.UIElements.DisplayStyle.Flex;
        creditsRoot.Q<UnityEngine.UIElements.Button>("close-credits").clicked += () =>
            panel.style.display = UnityEngine.UIElements.DisplayStyle.None;
        // Let the existing Canvas menu receive input outside the credits controls.
        creditsRoot.pickingMode = UnityEngine.UIElements.PickingMode.Ignore;
        creditsRoot.Q("credits-safe-area").pickingMode = UnityEngine.UIElements.PickingMode.Ignore;
    }

    private void Update()
    {
        if (creditsRoot == null || Screen.width <= 0 || Screen.height <= 0) return;
        var area = creditsRoot.Q("credits-safe-area");
        Rect safe = Screen.safeArea;
        area.style.left = UnityEngine.UIElements.Length.Percent(100f * safe.xMin / Screen.width);
        area.style.right = UnityEngine.UIElements.Length.Percent(100f * (Screen.width - safe.xMax) / Screen.width);
        area.style.top = UnityEngine.UIElements.Length.Percent(100f * (Screen.height - safe.yMax) / Screen.height);
        area.style.bottom = UnityEngine.UIElements.Length.Percent(100f * safe.yMin / Screen.height);
    }

    public void SelectEasy() => SelectDifficulty(Difficulty.Easy);
    public void SelectNormal() => SelectDifficulty(Difficulty.Normal);
    public void SelectHard() => SelectDifficulty(Difficulty.Hard);

    public void SelectDifficulty(Difficulty difficulty)
    {
        selectedDifficulty = difficulty;
        GameManager.Instance?.SetDifficulty(difficulty);
        if (difficultyLabel != null)
            difficultyLabel.text = "DIFFICULTY: " + difficulty.ToString().ToUpperInvariant();
        DrawChoice(easyButton, Difficulty.Easy);
        DrawChoice(normalButton, Difficulty.Normal);
        DrawChoice(hardButton, Difficulty.Hard);
    }

    private void DrawChoice(Button button, Difficulty difficulty)
    {
        if (button != null && button.targetGraphic != null)
            button.targetGraphic.color = selectedDifficulty == difficulty ? SelectedColor : UnselectedColor;
    }

    public void StartGame()
    {
        GameManager manager = GameManager.Instance;
        if (manager == null)
            manager = new GameObject("GameManager").AddComponent<GameManager>();
        manager.SetDifficulty(selectedDifficulty);
        manager.LoadLevel("Main");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
