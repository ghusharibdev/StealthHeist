using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class MissionExit : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        var objectives = ObjectiveManager.Instance;
        if (!other.CompareTag("Player") || objectives == null)
            return;
        if (objectives.HasAllObjectives)
            GameManager.Instance?.OnMissionComplete();
        else
            objectives.ShowExitRequirement();
    }
}
