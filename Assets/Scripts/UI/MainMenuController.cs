using UnityEngine;
using UnityEngine.UI;
using TMPro;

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

    private void Start()
    {
        // Fresh games default to Normal; returning to the menu keeps the player's choice.
        SelectDifficulty(GameManager.Instance != null ? GameManager.Instance.SelectedDifficulty : Difficulty.Normal);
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
