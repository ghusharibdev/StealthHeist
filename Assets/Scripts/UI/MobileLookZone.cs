using UnityEngine;
using UnityEngine.EventSystems;

public class MobileLookZone : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private int activePointer = int.MinValue;

    private void Awake() => gameObject.SetActive(MobileInput.UseTouch);

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (activePointer == int.MinValue && MobileInput.CanUseControls)
        {
            activePointer = eventData.pointerId;
            MobileInput.LookHeld = true;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId == activePointer && MobileInput.CanUseControls && Screen.width > 0)
        {
            MobileInput.LookHeld = true;
            MobileInput.LookYaw += eventData.delta.x * 260f / Screen.width;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.pointerId == activePointer)
        {
            Release();
        }
    }

    public void Release()
    {
        activePointer = int.MinValue;
        MobileInput.LookHeld = false;
        MobileInput.LookYaw = 0f;
    }

    private void Update()
    {
        if (!MobileInput.CanUseControls)
            Release();
    }

    private void OnDisable() => Release();
    private void OnApplicationFocus(bool focused) { if (!focused) Release(); }
    private void OnApplicationPause(bool paused) { if (paused) Release(); }
}
