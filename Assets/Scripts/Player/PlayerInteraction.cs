using UnityEngine;
using UnityEngine.Events;

public class PlayerInteraction : MonoBehaviour
{
    public float distance = 3f;
    public LayerMask interactableLayer;
    public float rayHeight = 1f;
    public UnityEvent OnInteracted;

    private void Update()
    {
        bool requested = MobileInput.ConsumeInteract();
        if (Time.timeScale == 0f || (GameManager.Instance != null && GameManager.Instance.isMissionOver))
            return;
        if (requested || Input.GetKeyDown(KeyCode.E))
            TryInteract();
    }

    public void TryInteract()
    {
        Vector3 origin = transform.position + Vector3.up * rayHeight;
        if (!Physics.Raycast(origin, transform.forward, out RaycastHit hit, distance, interactableLayer,
                QueryTriggerInteraction.Collide))
            return;

        IInteractable target = hit.collider.GetComponentInParent<IInteractable>();
        if (target != null)
        {
            target.Interact();
            OnInteracted?.Invoke();
        }
    }
}
