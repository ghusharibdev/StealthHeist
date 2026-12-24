using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public sealed class MobileSprintButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    private int activePointer = int.MinValue;
    private Image feedback;
    private Color restingColor;

    private void Awake()
    {
        feedback = GetComponent<Image>();
        restingColor = feedback.color;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (activePointer != int.MinValue || !MobileInput.CanUseControls || MobileInput.CrouchHeld)
            return;
        activePointer = eventData.pointerId;
        MobileInput.SprintHeld = true;
        Draw();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId == activePointer)
            Release();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData.pointerId == activePointer)
            Release();
    }

    public void Release()
    {
        activePointer = int.MinValue;
        MobileInput.SprintHeld = false;
        Draw();
    }

    private void Draw()
    {
        if (feedback != null)
            feedback.color = MobileInput.SprintHeld ? new Color(0.12f, 0.55f, 0.38f, 0.95f) : restingColor;
    }

    private void Update()
    {
        if (!MobileInput.CanUseControls || MobileInput.CrouchHeld)
            Release();
    }

    private void OnDisable() => Release();
    private void OnApplicationFocus(bool focused) { if (!focused) Release(); }
    private void OnApplicationPause(bool paused) { if (paused) Release(); }
}
