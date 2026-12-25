using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileControls : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform baseRing;
    [SerializeField] private RectTransform stick;
    [SerializeField] private GameObject actionButtons;
    [SerializeField] private Image crouchButton;
    [SerializeField] private float radius = 84f;
    [SerializeField, Range(0f, 0.5f)] private float deadZone = 0.1f;
    private int pointer = int.MinValue;
    private Vector2 origin;
    private bool drawnCrouch;

    private void Awake()
    {
        if (actionButtons != null)
            actionButtons.SetActive(MobileInput.UseTouch);
        if (baseRing != null)
        {
            if (baseRing.TryGetComponent<Image>(out var ringImage))
                ringImage.color = new Color(0.06f, 0.13f, 0.18f, 0.75f);
            baseRing.gameObject.SetActive(false);
        }
        if (stick != null && stick.TryGetComponent<Image>(out var stickImage))
            stickImage.color = new Color(0.35f, 0.88f, 0.74f, 0.95f);
        gameObject.SetActive(MobileInput.UseTouch);
    }

    private void OnEnable() => DrawCrouch();
    private void OnDisable() => Release();

    private void Update()
    {
        if (!MobileInput.CanUseControls)
            Release();
        if (drawnCrouch != MobileInput.CrouchHeld)
            DrawCrouch();
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused)
            Interrupt();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            Interrupt();
    }

    private void Interrupt()
    {
        Release();
        MobileInput.ReleaseHeldControls();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (pointer != int.MinValue || !MobileInput.CanUseControls || baseRing == null || stick == null)
            return;

        pointer = eventData.pointerId;
        origin = LocalPoint(eventData);
        baseRing.anchoredPosition = origin;
        baseRing.gameObject.SetActive(true);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != pointer || !MobileInput.CanUseControls)
            return;

        float movementRadius = Mathf.Max(1f, radius);
        Vector2 delta = Vector2.ClampMagnitude(LocalPoint(eventData) - origin, movementRadius);
        stick.anchoredPosition = delta;
        Vector2 input = delta / movementRadius;
        float magnitude = input.magnitude;
        input = magnitude <= deadZone ? Vector2.zero : input.normalized *
            Mathf.Clamp01((magnitude - deadZone) / (1f - deadZone));
        MobileInput.Horizontal = input.x;
        MobileInput.Vertical = input.y;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId == pointer)
            Release();
    }

    public void Release()
    {
        pointer = int.MinValue;
        MobileInput.Horizontal = MobileInput.Vertical = 0f;
        if (baseRing != null)
        {
            if (stick != null)
                stick.anchoredPosition = Vector2.zero;
            baseRing.gameObject.SetActive(false);
        }
    }

    public void ToggleCrouch()
    {
        if (!MobileInput.CanUseControls)
            return;
        MobileInput.CrouchHeld = !MobileInput.CrouchHeld;
        if (MobileInput.CrouchHeld)
            MobileInput.SprintHeld = false;
        DrawCrouch();
    }

    public void Interact()
    {
        if (MobileInput.CanUseControls)
            MobileInput.InteractPressed = true;
    }

    public void Throw()
    {
        if (MobileInput.CanUseControls)
            MobileInput.ThrowPressed = true;
    }

    private void DrawCrouch()
    {
        drawnCrouch = MobileInput.CrouchHeld;
        if (crouchButton != null)
            crouchButton.color = MobileInput.CrouchHeld ? MobileActionPanel.ActiveColor : MobileActionPanel.RestingColor;
    }

    private Vector2 LocalPoint(PointerEventData data)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform,
            data.position, data.pressEventCamera, out Vector2 position);
        return position;
    }
}
