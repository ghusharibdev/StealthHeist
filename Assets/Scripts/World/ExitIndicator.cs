using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ExitIndicator : MonoBehaviour
{
    private static readonly int ColorProperty = Shader.PropertyToID("_BaseColor");
    private Renderer indicator;
    private MaterialPropertyBlock properties;

    private void Awake()
    {
        indicator = GetComponent<Renderer>();
        properties = new MaterialPropertyBlock();
        DrawColor(new Color(0.32f, 0.055f, 0.035f));
    }

    public void ShowUnlocked() => DrawColor(new Color(0.2f, 3.1f, 1.35f));

    private void DrawColor(Color color)
    {
        properties.SetColor(ColorProperty, color);
        indicator.SetPropertyBlock(properties);
    }
}
