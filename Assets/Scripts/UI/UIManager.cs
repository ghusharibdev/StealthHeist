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

        if (detectionBarFillRect == null)
        {
            GameObject go = GameObject.Find("DetectionBar_Fill");
            if (go != null) detectionBarFillRect = go.GetComponent<RectTransform>();
        }

        if (objectiveText == null)
        {
            GameObject go = GameObject.Find("ObjectiveText");
            if (go != null) objectiveText = go.GetComponent<TextMeshProUGUI>();
        }

        UpdateObjectiveText(0, 3);
        UpdateDetectionBar(0);
    }

    // Poll every frame. No longer depends on DetectionManager OnSuspicionChanged wiring.
    private void Update()
    {
        if (DetectionManager.Instance != null)
            UpdateDetectionBar(DetectionManager.Instance.suspicion);
    }

    public void UpdateDetectionBar(float value)
    {
        if (detectionBarFillRect == null) return;
        float v = Mathf.Clamp01(value / 100f);
        float w = maxBarWidth * v;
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