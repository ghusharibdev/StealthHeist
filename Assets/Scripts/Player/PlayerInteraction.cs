using UnityEngine;
using UnityEngine.Events;

public class PlayerInteraction : MonoBehaviour
{
    public float distance = 3f;
    public LayerMask interactableLayer;
    public float rayHeight = 1f;
    public UnityEvent OnInteracted;
    private int obstacles;

    private void Awake() => obstacles = LayerMask.GetMask("Default", "Environment");

    private void Update()
    {
        bool requested = MobileInput.ConsumeInteract();
        if (Time.timeScale == 0f || (GameManager.Instance != null && GameManager.Instance.isMissionOver))
        {
            UIManager.Instance?.SetInteractionHint("");
            return;
        }

        var target = FindTarget();
        UpdateHint(target);
        if (requested || GameplayInput.InteractPressed)
            Interact(target);
    }

    private void OnDisable() => UIManager.Instance?.SetInteractionHint("");

    public void TryInteract() => Interact(FindTarget());

    private IInteractable FindTarget()
    {
        Vector3 origin = transform.position + Vector3.up * rayHeight;
        if (!Physics.Raycast(origin, transform.forward, out var hit, distance, interactableLayer,
                QueryTriggerInteraction.Collide))
            return null;

        var target = hit.collider.GetComponentInParent<IInteractable>();
        if (target == null ||
            (Physics.Raycast(origin, transform.forward, out var obstacle, hit.distance, obstacles,
                 QueryTriggerInteraction.Ignore) &&
             (!(target is DoorController) || obstacle.collider.GetComponentInParent<IInteractable>() != target)))
            return null;

        return target;
    }

    private void UpdateHint(IInteractable target)
    {
        var hud = UIManager.Instance;
        if (hud == null)
            return;

        string action = target switch
        {
            null => "",
            SecurityOverride terminal => terminal.IsUsed ? "" : "Disable security cameras",
            VaultBypassTerminal bypass => bypass.IsAvailable ? "Bypass vault sensor" : "",
            DoorController door => door.isLocked ? "Check locked door" : "Use door",
            LootCase loot => loot.CanInteract ? "Open optional loot case" : "",
            _ => "Interact"
        };
        string control = MobileInput.UseTouch ? "Tap Interact" : "E";
        hud.SetInteractionHint(action.Length > 0 ? $"{control}  ·  {action}" : "");
    }

    private void Interact(IInteractable target)
    {
        if (target == null || !MobileInput.CanUseControls)
            return;

        target.Interact();
        OnInteracted?.Invoke();
    }
}
