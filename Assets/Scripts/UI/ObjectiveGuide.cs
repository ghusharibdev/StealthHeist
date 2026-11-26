using TMPro;
using UnityEngine;

[DefaultExecutionOrder(150)]
public sealed class ObjectiveGuide : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform view;
    [SerializeField] private ObjectiveManager objectives;
    [SerializeField] private Pickup[] pickupOrder;
    [SerializeField] private Transform extraction;
    // Doorways are ordered from Reception toward the Vault.
    [SerializeField] private Transform[] doorways;
    [SerializeField] private RectTransform arrow;
    [SerializeField] private TMP_Text targetLabel;
    [SerializeField] private TMP_Text distanceLabel;

    private void LateUpdate()
    {
        Transform target = extraction;
        string title = "Exit · Reception";
        foreach (var pickup in pickupOrder)
        {
            if (pickup == null || objectives.HasCollected(pickup.ObjectiveId))
                continue;
            target = pickup.transform;
            title = pickup.ObjectiveId switch
            {
                ObjectiveManager.KeyId => "Keycard · Security",
                ObjectiveManager.DocumentId => "Documents · Gallery",
                ObjectiveManager.ArtifactId => "Artifact · Vault",
                _ => "Objective"
            };
            break;
        }

        Vector3 position = player.position;
        Vector3 destination = RoutePoint(position.z, target.position);
        Vector3 offset = destination - position;
        offset.y = 0f;

        if (offset.sqrMagnitude > 0.01f)
        {
            Vector3 forward = view.forward;
            forward.y = 0f;
            forward.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            float angle = Mathf.Atan2(Vector3.Dot(offset, right), Vector3.Dot(offset, forward));
            arrow.localRotation = Quaternion.Euler(0f, 0f, -angle * Mathf.Rad2Deg);
        }
        if (targetLabel.text != title)
            targetLabel.text = title;

        int meters = Mathf.CeilToInt(offset.magnitude);
        string distance = destination == target.position ? $"{meters} m" : $"{meters} m to doorway";
        if (distanceLabel.text != distance)
            distanceLabel.text = distance;
    }

    private Vector3 RoutePoint(float playerZ, Vector3 target)
    {
        if (target.z < playerZ)
        {
            foreach (var doorway in doorways)
                if (playerZ >= doorway.position.z - 0.15f && target.z < doorway.position.z - 0.65f)
                    return doorway.position + Vector3.back * 1.25f;
        }
        else
        {
            for (int i = doorways.Length - 1; i >= 0; --i)
            {
                var doorway = doorways[i];
                if (playerZ <= doorway.position.z + 0.15f && target.z > doorway.position.z + 0.65f)
                    return doorway.position + Vector3.forward * 1.25f;
            }
        }
        return target;
    }
}
