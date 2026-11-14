using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public TextMeshProUGUI objectiveText;
    public RectTransform detectionBarFillRect;
    public float maxBarWidth = 250f;

    private void Awake()
    {
        Instance = this;
        UpdateObjectiveText(0, 3);
        UpdateDetectionBar(0);
    }

    public void UpdateDetectionBar(float value)
    {
        if (detectionBarFillRect == null) return;
        float v = value <= 1.01f ? value : value / 100f;
        float w = maxBarWidth * Mathf.Clamp01(v);
        detectionBarFillRect.sizeDelta = new Vector2(w, detectionBarFillRect.sizeDelta.y);
    }

    public void UpdateObjectiveText(int collected, int total)
    {
        if (objectiveText == null) return;
        objectiveText.text = "Objective: " + collected + " / " + total;
    }

    public void ShowMissionComplete() { Debug.Log("ShowMissionComplete"); }
    public void ShowMissionFailed() { Debug.Log("ShowMissionFailed"); }
}