using UnityEngine;
using UnityEngine.Events;

public class DoorController : MonoBehaviour, IInteractable
{
    public bool isLocked = true;
    public Transform doorPivot;
    public float openAngle = 90f;
    public float openSpeed = 120f; // degrees per second

    public UnityEvent OnOpened;
    public UnityEvent OnClosed;
    public UnityEvent OnLockedAttempt;

    private bool isOpen;
    private Quaternion closedRot;
    private Quaternion openRot;

    private void Awake()
    {
        if (doorPivot == null) doorPivot = transform;
        closedRot = doorPivot.localRotation;
        openRot = closedRot * Quaternion.Euler(0f, openAngle, 0f);
    }

    public void Interact()
    {
        if (isLocked)
        {
            Debug.Log(name + " is locked");
            if (OnLockedAttempt != null) OnLockedAttempt.Invoke();
            return;
        }

        isOpen = !isOpen;
        if (isOpen) { if (OnOpened != null) OnOpened.Invoke(); }
        else { if (OnClosed != null) OnClosed.Invoke(); }
    }

    public void Unlock()
    {
        isLocked = false;
        Debug.Log(name + " unlocked");
    }

    private void Update()
    {
        Quaternion target = isOpen ? openRot : closedRot;
        if (Quaternion.Angle(doorPivot.localRotation, target) < 0.01f) return;
        doorPivot.localRotation = Quaternion.RotateTowards(doorPivot.localRotation, target, openSpeed * Time.deltaTime);
    }
}
