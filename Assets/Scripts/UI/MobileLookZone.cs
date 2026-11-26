using UnityEngine;
using UnityEngine.EventSystems;

public class MobileLookZone : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private int activePointer = int.MinValue;

    private void Awake() => gameObject.SetActive(MobileInput.UseTouch);

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (activePointer == int.MinValue && Time.timeScale > 0f)
            activePointer = eventData.pointerId;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId == activePointer && Time.timeScale > 0f && Screen.width > 0)
            MobileInput.LookYaw += eventData.delta.x * 260f / Screen.width;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.pointerId == activePointer)
            activePointer = int.MinValue;
    }

    private void OnDisable() => activePointer = int.MinValue;
}
