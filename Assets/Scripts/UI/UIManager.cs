using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public TextMeshProUGUI objectiveText;
    public RectTransform detectionBarFillRect;
    public float maxBarWidth = 250f;
    [SerializeField] private TMP_Text message;
    private Image detectionFill;
    private float messageUntil;

    private void Awake()
    {
        Instance = this;
        detectionFill = detectionBarFillRect != null ? detectionBarFillRect.GetComponent<Image>() : null;
        UpdateObjectiveText(0, ObjectiveManager.TotalObjectives);
        UpdateDetectionBar(0);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        if (DetectionManager.Instance != null)
            UpdateDetectionBar(DetectionManager.Instance.suspicion);
        if (message != null && message.gameObject.activeSelf && Time.unscaledTime >= messageUntil)
            message.gameObject.SetActive(false);
    }

    public void UpdateDetectionBar(float value)
    {
        if (detectionBarFillRect == null)
            return;

        float fraction = Mathf.Clamp01(value / 100f);
        detectionBarFillRect.sizeDelta = new Vector2(maxBarWidth * fraction, detectionBarFillRect.sizeDelta.y);
        if (detectionFill != null)
            detectionFill.color = value >= 50f ? Color.Lerp(new Color(1f, 0.59f, 0.16f),
                new Color(1f, 0.24f, 0.15f), fraction * 2f - 1f)
                : Color.Lerp(new Color(0.32f, 0.87f, 0.48f), new Color(0.98f, 0.83f, 0.27f), fraction * 2f);
    }

    public void UpdateObjectiveText(int collected, int total)
    {
        if (objectiveText != null)
            objectiveText.text = "Objective: " + collected + " / " + total;
    }

    public void ShowMessage(string text)
    {
        if (message == null)
            return;
        message.text = text;
        messageUntil = Time.unscaledTime + 3f;
        message.gameObject.SetActive(true);
    }

    public void ShowMissionComplete() => GameManager.Instance?.OnMissionComplete();
    public void ShowMissionFailed() => GameManager.Instance?.OnPlayerCaught();
}
