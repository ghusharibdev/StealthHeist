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
    private int pointer = int.MinValue;
    private Vector2 origin;

    private void Awake()
    {
        actionButtons.SetActive(MobileInput.UseTouch);
        baseRing.gameObject.SetActive(false);
        gameObject.SetActive(MobileInput.UseTouch);
    }

    private void OnEnable() => DrawCrouch();
    private void OnDisable() => Release();

    public void OnPointerDown(PointerEventData eventData)
    {
        if (pointer != int.MinValue || Time.timeScale == 0f)
            return;

        pointer = eventData.pointerId;
        origin = LocalPoint(eventData);
        baseRing.anchoredPosition = origin;
        baseRing.gameObject.SetActive(true);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != pointer || Time.timeScale == 0f)
            return;

        Vector2 delta = Vector2.ClampMagnitude(LocalPoint(eventData) - origin, radius);
        stick.anchoredPosition = delta;
        MobileInput.Horizontal = delta.x / radius;
        MobileInput.Vertical = delta.y / radius;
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
            stick.anchoredPosition = Vector2.zero;
            baseRing.gameObject.SetActive(false);
        }
    }

    public void ToggleCrouch()
    {
        MobileInput.CrouchHeld = !MobileInput.CrouchHeld;
        DrawCrouch();
    }

    public void Interact() => MobileInput.InteractPressed = true;
    public void Throw() => MobileInput.ThrowPressed = true;

    private void DrawCrouch()
    {
        if (crouchButton != null)
            crouchButton.color = MobileInput.CrouchHeld ? new Color(0.12f, 0.32f, 0.28f, 0.95f) : Color.white;
    }

    private Vector2 LocalPoint(PointerEventData data)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform,
            data.position, data.pressEventCamera, out Vector2 position);
        return position;
    }
}
