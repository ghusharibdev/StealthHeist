using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class CanvasSafeArea : MonoBehaviour
{
    private RectTransform area;
    private Rect previous;
    private Vector2 previousScreen;

    private void Awake()
    {
        area = (RectTransform)transform;
        Fit(Screen.safeArea, new Vector2(Screen.width, Screen.height));
    }

    private void LateUpdate()
    {
        Rect current = Screen.safeArea;
        Vector2 size = new(Screen.width, Screen.height);
        if ((current == previous && size == previousScreen) || size.x <= 0f || size.y <= 0f)
            return;
        Fit(current, size);
    }

    private void Fit(Rect current, Vector2 size)
    {
        if (size.x <= 0f || size.y <= 0f) return;
        previous = current;
        previousScreen = size;
        if (current.width <= 0f || current.height <= 0f)
            current = new Rect(Vector2.zero, size);
        current = Rect.MinMaxRect(Mathf.Clamp(current.xMin, 0f, size.x),
            Mathf.Clamp(current.yMin, 0f, size.y), Mathf.Clamp(current.xMax, 0f, size.x),
            Mathf.Clamp(current.yMax, 0f, size.y));
        // Keep a little breathing room inside notches, rounded corners and system bars.
        float padding = Mathf.Min(12f, Mathf.Min(current.width, current.height) * 0.05f);
        current = Rect.MinMaxRect(current.xMin + padding, current.yMin + padding,
            current.xMax - padding, current.yMax - padding);
        area.anchorMin = new Vector2(current.xMin / size.x, current.yMin / size.y);
        area.anchorMax = new Vector2(current.xMax / size.x, current.yMax / size.y);
        area.offsetMin = area.offsetMax = Vector2.zero;
    }
}
