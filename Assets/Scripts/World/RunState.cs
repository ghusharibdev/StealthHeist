using System.Collections.Generic;

public enum Difficulty { Easy, Normal, Hard }

// Live record of one attempt at a level. GameManager creates a fresh one each time
// a gameplay level loads (new run, Retry, Replay, Next Level), so totals never carry over.
public sealed class AttemptRecord
{
    public const int PointsPerObjective = 100;
    public const int ExtractionPoints = 50;

    private readonly HashSet<string> objectives = new();
    private readonly HashSet<string> loot = new();

    public AttemptRecord(string level, Difficulty difficulty)
    {
        Level = level;
        Difficulty = difficulty;
    }

    public string Level { get; }
    public Difficulty Difficulty { get; }
    public int Score { get; private set; }
    public int ObjectivesCollected => objectives.Count;
    public int LootCount => loot.Count;
    public int LootValue { get; private set; }
    public bool HasPremiumLoot { get; private set; }
    public float ActiveTime { get; private set; }
    public float PeakSuspicion { get; private set; }
    public bool AlarmTriggered { get; private set; }
    public bool BypassUsed { get; private set; }
    public bool Extracted { get; private set; }

    // Required pickups score once each.
    public bool RecordObjective(string id)
    {
        if (string.IsNullOrEmpty(id) || !objectives.Add(id))
            return false;
        Score += PointsPerObjective;
        return true;
    }

    // Optional loot adds to the haul only, never to the score. Returns false if this case already paid.
    public bool RecordLoot(string id, int value, bool premium)
    {
        if (string.IsNullOrEmpty(id) || !loot.Add(id))
            return false;
        LootValue += value;
        HasPremiumLoot |= premium;
        return true;
    }

    public bool HasLoot(string id) => loot.Contains(id);

    public bool RecordExtraction()
    {
        if (Extracted)
            return false;
        Extracted = true;
        Score += ExtractionPoints;
        return true;
    }

    // The alarm flag latches: it stays set after suspicion falls or the audio is muted.
    public void RecordSuspicion(float suspicion)
    {
        if (suspicion > PeakSuspicion)
            PeakSuspicion = suspicion;
        if (suspicion >= DetectionManager.AlarmThreshold)
            AlarmTriggered = true;
    }

    public void RecordBypass() => BypassUsed = true;

    public void AddActiveTime(float seconds) => ActiveTime += seconds;

    public RunSummary Snapshot() => new(this);
}

// Frozen copy of a finished attempt, taken just before MissionComplete loads.
// This is the single object the results screen reads.
public sealed class RunSummary
{
    public RunSummary(AttemptRecord attempt)
    {
        Level = attempt.Level;
        Difficulty = attempt.Difficulty;
        Score = attempt.Score;
        ObjectivesCollected = attempt.ObjectivesCollected;
        LootCount = attempt.LootCount;
        LootValue = attempt.LootValue;
        HasPremiumLoot = attempt.HasPremiumLoot;
        ActiveTime = attempt.ActiveTime;
        PeakSuspicion = attempt.PeakSuspicion;
        AlarmTriggered = attempt.AlarmTriggered;
        BypassUsed = attempt.BypassUsed;
        Extracted = attempt.Extracted;
    }

    public string Level { get; }
    public Difficulty Difficulty { get; }
    public int Score { get; }
    public int ObjectivesCollected { get; }
    public int TotalObjectives => ObjectiveManager.TotalObjectives;
    public int LootCount { get; }
    public int LootValue { get; }
    public bool HasPremiumLoot { get; }
    public float ActiveTime { get; }
    public float PeakSuspicion { get; }
    public bool AlarmTriggered { get; }
    public bool BypassUsed { get; }
    public bool Extracted { get; }

    // Level 1: Undetected needs zero peak suspicion. Level 2: High-Value Haul needs the premium case.
    public string BonusName => Level == "Main" ? "Undetected" : "High-Value Haul";
    public bool BonusEarned => Level == "Main" ? PeakSuspicion <= 0f : HasPremiumLoot;
}
