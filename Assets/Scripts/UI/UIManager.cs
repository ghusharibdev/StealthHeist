using UnityEngine;
using UnityEngine.UIElements;
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    private UIDocument uiDocument;
    private VisualElement root;
    private VisualElement detectionBarFill;
    private Label objectiveText;
    private Button pauseButton;
    private void Awake()
    {
        Instance = this;
        uiDocument = GetComponent<UIDocument>();
    }
    private void Start()
    {
        if (uiDocument == null) return;
        root = uiDocument.rootVisualElement;
        detectionBarFill = root.Q<VisualElement>("DetectionBar-Fill");
        objectiveText = root.Q<Label>("ObjectiveText");
        pauseButton = root.Q<Button>("PauseButton");
        if (pauseButton != null) pauseButton.clicked += OnPauseClicked;
        UpdateObjectiveText(0, 3);
        UpdateDetectionBar(0);
    }
    public void UpdateDetectionBar(float value)
    {
        if (detectionBarFill == null) return;
        detectionBarFill.style.width = Length.Percent(Mathf.Clamp(value, 0f, 100f));
    }
    public void UpdateObjectiveText(int collected, int total)
    {
        if (objectiveText == null) return;
        objectiveText.text = "Objective: " + collected + " / " + total;
    }
    public void ShowMissionComplete() { Debug.Log("ShowMissionComplete"); }
    public void ShowMissionFailed() { Debug.Log("ShowMissionFailed"); }
    private void OnPauseClicked()
    {
        if (GameManager.Instance != null) GameManager.Instance.PauseGame();
    }
}