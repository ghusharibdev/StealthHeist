using UnityEngine;

public sealed class SecurityOverride : MonoBehaviour, IInteractable
{
    [SerializeField] private SecurityCamera[] linkedCameras;
    [SerializeField] private Renderer indicator;
    [SerializeField] private Material offlineMaterial;

    public bool IsUsed { get; private set; }

    public void Interact()
    {
        if (IsUsed)
            return;

        IsUsed = true;
        foreach (var camera in linkedCameras)
        {
            if (camera == null)
                continue;
            camera.canSeePlayer = false;
            camera.enabled = false;
        }

        if (indicator != null && offlineMaterial != null)
            indicator.sharedMaterial = offlineMaterial;

        UIManager.Instance?.ShowMessage("Security room cameras offline.");
    }
}
