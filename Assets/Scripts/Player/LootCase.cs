using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class LootCase : MonoBehaviour, IInteractable
{
    [Tooltip("Give every placed case a unique ID, e.g. main_vault_side_01.")]
    [SerializeField] private string caseId;
    [SerializeField, Min(0)] private int lootValue = 100;
    [SerializeField] private bool premium;
    [SerializeField] private GameObject filledVisual;
    [SerializeField] private GameObject emptyVisual;

    public string CaseId => caseId;
    public int Value => Mathf.Max(0, lootValue);
    public bool IsPremium => premium;
    public bool IsEmpty { get; private set; }
    public bool IsConfigured => !string.IsNullOrWhiteSpace(caseId);
    public bool CanInteract => isActiveAndEnabled && IsConfigured && !IsEmpty;

    private AttemptRecord displayedAttempt;

    private void Awake()
    {
        caseId = caseId?.Trim() ?? "";
        SetEmpty(false);
        if (!IsConfigured)
            Debug.LogWarning(name + ": assign a unique Case Id before testing this loot case.", this);
    }

    private void Start() => RefreshState();
    private void LateUpdate() => RefreshState();

    private void RefreshState()
    {
        AttemptRecord attempt = GameManager.Instance != null ? GameManager.Instance.CurrentAttempt : null;
        bool emptied = attempt != null && IsConfigured && attempt.HasLoot(caseId);
        if (attempt != displayedAttempt || emptied != IsEmpty)
        {
            displayedAttempt = attempt;
            SetEmpty(emptied);
        }
    }

    public void Interact()
    {
        if (!isActiveAndEnabled || !MobileInput.CanUseControls || !IsConfigured)
            return;

        GameManager manager = GameManager.Instance;
        if (manager == null || manager.CurrentAttempt == null)
            return;
        RefreshState();
        if (IsEmpty || !manager.RecordLoot(caseId, Value, premium))
            return;

        SetEmpty(true);
        UIManager.Instance?.ShowMessage($"Optional loot secured: +{Value:N0} haul");
    }

    private void SetEmpty(bool empty)
    {
        IsEmpty = empty;
        if (filledVisual != null)
            filledVisual.SetActive(!empty);
        if (emptyVisual != null)
            emptyVisual.SetActive(empty);
    }

    private void OnValidate()
    {
        caseId = caseId?.Trim() ?? "";
        lootValue = Mathf.Max(0, lootValue);
    }
}
