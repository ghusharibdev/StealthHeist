using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ObjectiveManager : MonoBehaviour
{
    public const string KeyId = "Key1";
    public const string ArtifactId = "Artifact";
    public const string DocumentId = "Document";
    public const int TotalObjectives = 3;
    public static ObjectiveManager Instance { get; private set; }

    [SerializeField] private DoorController vaultDoor;
    [SerializeField] private DoorController exitDoor;
    public UnityEvent<string> OnCollected = new();
    public UnityEvent OnAllCollected = new();

    private readonly HashSet<string> collected = new();
    public int CollectedObjectives => collected.Count;
    public bool HasAllObjectives => CollectedObjectives == TotalObjectives;

    public bool HasCollected(string id) => collected.Contains(id);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        UIManager.Instance?.ShowMessage("Slip past Reception and find the keycard in Security.");
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void Collect(string id) => TryCollect(id);

    public bool TryCollect(string id)
    {
        if (id != KeyId && id != ArtifactId && id != DocumentId)
            return false;
        if (!collected.Add(id))
            return false;

        if (id == KeyId && vaultDoor != null)
            vaultDoor.Unlock();

        var ui = UIManager.Instance;
        if (ui != null)
        {
            ui.UpdateObjectiveText(CollectedObjectives, TotalObjectives);
            ui.ShowMessage(id == KeyId ? "Keycard acquired. The Vault is unlocked."
                : id == DocumentId ? "Archive documents acquired." : "Artifact acquired.");
        }

        if (HasAllObjectives)
        {
            if (exitDoor != null)
                exitDoor.Unlock();
            ui?.ShowMessage("Exit unlocked. Return to the entrance.");
        }

        OnCollected.Invoke(id);
        if (HasAllObjectives)
            OnAllCollected.Invoke();
        return true;
    }

    public void ShowVaultRequirement() => UIManager.Instance?.ShowMessage("Find the keycard to unlock the Vault.");

    public void ShowExitRequirement() => UIManager.Instance?.ShowMessage("Need 3 objectives to escape.");
}
