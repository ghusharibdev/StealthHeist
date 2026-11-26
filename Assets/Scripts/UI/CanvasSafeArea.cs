using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class CanvasSafeArea : MonoBehaviour
{
    private RectTransform area;
    private Rect previous;

    private void Awake() => area = (RectTransform)transform;

    private void LateUpdate()
    {
        Rect current = Screen.safeArea;
        if (current == previous || Screen.width == 0 || Screen.height == 0)
            return;

        previous = current;
        Vector2 size = new(Screen.width, Screen.height);
        area.anchorMin = new Vector2(current.xMin / size.x, current.yMin / size.y);
        area.anchorMax = new Vector2(current.xMax / size.x, current.yMax / size.y);
        area.offsetMin = area.offsetMax = Vector2.zero;
    }
}
