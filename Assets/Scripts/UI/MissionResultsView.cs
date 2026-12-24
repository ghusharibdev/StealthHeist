using UnityEngine;
using UnityEngine.UIElements;

// Presentation of the frozen attempt. Never reads or changes the live score.
public sealed class MissionResultsView
{
    private readonly VisualElement safeArea;
    public Button Next { get; }
    public Button Replay { get; }
    public Button Menu { get; }

    public MissionResultsView(VisualElement root, RunSummary summary)
    {
        safeArea = root.Q("safe-area");
        Next = root.Q<Button>("next-level");
        Replay = root.Q<Button>("replay");
        Menu = root.Q<Button>("main-menu");
        Next.style.display = summary != null && summary.Level == "Main" ? DisplayStyle.Flex : DisplayStyle.None;
        Set(root, "mission", summary == null ? "PREVIEW - NO COMPLETED RUN" :
            summary.Level == "Main" ? "LEVEL 1 / MUSEUM HEIST" : "LEVEL 2 / FINAL HEIST");
        Set(root, "score", summary == null ? "--" : summary.Score.ToString("N0"));
        Set(root, "objectives", summary == null ? "--" : $"{summary.ObjectivesCollected} / {summary.TotalObjectives}");
        Set(root, "difficulty", summary == null ? "--" : summary.Difficulty.ToString());
        Set(root, "time", summary == null ? "--" : FormatTime(summary.ActiveTime));
        Set(root, "loot", summary == null ? "--" :
            $"{summary.LootCount} {(summary.LootCount == 1 ? "case" : "cases")} / {summary.LootValue:N0} value");
        Set(root, "alarm", summary == null ? "--" : summary.AlarmTriggered ? "Triggered" : "Not triggered");
        Set(root, "bonus", summary == null ? "Complete a level to see your results." :
            $"{summary.BonusName}: {(summary.BonusEarned ? "Earned" : "Not earned")}");
        root.Q<Label>("bonus").EnableInClassList("earned", summary != null && summary.BonusEarned);
    }

    private static void Set(VisualElement root, string name, string value) => root.Q<Label>(name).text = value;

    public static string FormatTime(float seconds)
    {
        int total = Mathf.FloorToInt(Mathf.Max(0f, seconds));
        return $"{total / 60:00}:{total % 60:00}";
    }

    public void ApplySafeArea(Rect safe, int width, int height)
    {
        if (width <= 0 || height <= 0) return;
        // Screen pixels start bottom-left; Toolkit coordinates start top-left.
        safeArea.style.left = Length.Percent(100f * safe.xMin / width);
        safeArea.style.right = Length.Percent(100f * (width - safe.xMax) / width);
        safeArea.style.top = Length.Percent(100f * (height - safe.yMax) / height);
        safeArea.style.bottom = Length.Percent(100f * safe.yMin / height);
        safeArea.EnableInClassList("compact", (float)width / height < 1.4f);
    }
}
