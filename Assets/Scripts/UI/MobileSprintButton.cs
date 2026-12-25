using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public sealed class MobileSprintButton : MonoBehaviour, IPointerClickHandler
{
    private Image feedback;
    private Color restingColor;

    private void Awake()
    {
        feedback = GetComponent<Image>();
        restingColor = MobileActionPanel.RestingColor;
        Draw();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || !MobileInput.CanUseControls || MobileInput.CrouchHeld)
            return;
        MobileInput.SprintHeld = !MobileInput.SprintHeld;
        Draw();
    }

    public void Release()
    {
        MobileInput.SprintHeld = false;
        Draw();
    }

    private void Draw()
    {
        if (feedback != null)
            feedback.color = MobileInput.SprintHeld ? MobileActionPanel.ActiveColor : restingColor;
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
