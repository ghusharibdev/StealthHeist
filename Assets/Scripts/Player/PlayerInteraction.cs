using UnityEngine;
using UnityEngine.Events;

public class PlayerInteraction : MonoBehaviour
{
    public float distance = 2f;
    public LayerMask interactableLayer;
    public float rayHeight = 1f;
    public UnityEvent OnInteracted;

    void Update()
    {
        if (ReadInteractInput())
            TryInteract();
    }

    // All input lives here, so it is easy to change later.
    bool ReadInteractInput()
    {
        return Input.GetKeyDown(KeyCode.E);
    }

    void TryInteract()
    {
        Vector3 origin = transform.position + Vector3.up * rayHeight;

        if (Physics.Raycast(origin, transform.forward, out RaycastHit hit, distance, interactableLayer))
        {
            IInteractable target = hit.collider.GetComponentInParent<IInteractable>();
            if (target != null)
            {
                target.Interact();
                OnInteracted?.Invoke();
            }
        }
    }
}